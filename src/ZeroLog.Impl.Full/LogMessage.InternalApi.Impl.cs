using System;
using System.Buffers;
using ZeroLog.Configuration;
using ZeroLog.Formatting;
using ZeroLog.Support;

namespace ZeroLog;

unsafe partial class LogMessage
{
    internal partial void InternalAppendChain(InternalApi.Chain? chain)
    {
        var dataPointer = _dataPointer;
        var objectIndex = _objectIndex;
        var objects = _objects;

        if (dataPointer + sizeof(ArgumentType) + sizeof(byte) <= _endOfBuffer && objectIndex < objects.Length && chain?.Version <= InternalApi.Chain.LatestVersion)
        {
            *(ArgumentType*)dataPointer = ArgumentType.Chain;
            dataPointer += sizeof(ArgumentType);

            objects[objectIndex] = chain;

            *dataPointer = objectIndex;
            ++dataPointer;

            ++objectIndex;

            _dataPointer = dataPointer;
            _objectIndex = objectIndex;
        }
        else
        {
            TruncateMessage();
        }
    }

    internal partial void InternalAppendChainValue(string? value)
    {
        var dataPointer = _dataPointer;

        if (dataPointer + sizeof(byte) <= _endOfBuffer)
        {
            if (value is not null)
            {
                var objectIndex = _objectIndex;
                var objects = _objects;

                if (objectIndex < objects.Length)
                {
                    objects[objectIndex] = value;

                    *dataPointer = objectIndex;
                    ++dataPointer;

                    ++objectIndex;

                    _dataPointer = dataPointer;
                    _objectIndex = objectIndex;
                }
                else
                {
                    TruncateMessage();
                }
            }
            else
            {
                *dataPointer = InternalApi.Chain.NullStringIndex;
                ++dataPointer;

                _dataPointer = dataPointer;
            }
        }
        else
        {
            TruncateMessage();
        }
    }

    internal partial void InternalAppendChainValue<T>(T value)
        where T : unmanaged
    {
        var dataPointer = _dataPointer;

        if (dataPointer + sizeof(T) <= _endOfBuffer)
        {
            *(T*)dataPointer = value;
            dataPointer += sizeof(T);

            _dataPointer = dataPointer;
        }
        else
        {
            TruncateMessage();
        }
    }

    internal partial void InternalAppendChainValue<T>(T? value)
        where T : unmanaged
    {
        var dataPointer = _dataPointer;

        if (dataPointer + 1 + sizeof(T) <= _endOfBuffer)
        {
            if (value is not null)
            {
                *dataPointer = 1;
                ++dataPointer;

                *(T*)dataPointer = value.GetValueOrDefault();
                dataPointer += sizeof(T);
            }
            else
            {
                *dataPointer = 0;
                ++dataPointer;
            }

            _dataPointer = dataPointer;
        }
        else
        {
            TruncateMessage();
        }
    }

    internal partial void InternalAppendChainEnumValue<T>(T value)
        where T : struct, Enum
    {
        var dataPointer = _dataPointer;

        if (dataPointer + sizeof(EnumArg) <= _endOfBuffer)
        {
            *(EnumArg*)dataPointer = new EnumArg(TypeUtil<T>.TypeHandle, EnumCache.ToUInt64(value));
            dataPointer += sizeof(EnumArg);

            _dataPointer = dataPointer;
        }
        else
        {
            TruncateMessage();
        }
    }

    internal partial void InternalAppendChainEnumValue<T>(T? value)
        where T : struct, Enum
    {
        var dataPointer = _dataPointer;

        if (dataPointer + 1 + sizeof(EnumArg) <= _endOfBuffer)
        {
            if (value is not null)
            {
                *dataPointer = 1;
                ++dataPointer;

                *(EnumArg*)dataPointer = new EnumArg(TypeUtil<T>.TypeHandle, EnumCache.ToUInt64(value.GetValueOrDefault()));
                dataPointer += sizeof(EnumArg);
            }
            else
            {
                *dataPointer = 0;
                ++dataPointer;
            }

            _dataPointer = dataPointer;
        }
        else
        {
            TruncateMessage();
        }
    }

#pragma warning disable CS1591

    partial class InternalApi
    {
        partial class Chain
        {
            public partial void Initialize()
            {
                // This makes sure the object is instantiated and the Execute method is JITted.

                lock (InitializationData.Lock) // Shouldn't be necessary, but future-proof
                {
                    using var data = InitializationData.Get();

                    var context = new ChainExecutionContext(
                        data.Message,
                        data.InputBuffer,
                        data.OutputBuffer,
                        FormatType.Unformatted,
                        ZeroLogConfiguration.Default,
                        data.KeyValueList
                    );

                    Execute(ref context);
                }
            }

            private sealed class InitializationData : IDisposable
            {
                public static readonly Lock Lock = new();
                private static readonly WeakReference<InitializationData> _weakInstance = new(null!);

                private byte[]? _inputBuffer;
                private char[]? _outputBuffer;

                public LogMessage Message { get; } = CreateTestMessage(LogLevel.Info, 1024, 32);
                public byte[] InputBuffer => _inputBuffer ??= ArrayPool<byte>.Shared.Rent(1024);
                public char[] OutputBuffer => _outputBuffer ??= ArrayPool<char>.Shared.Rent(1024);
                public KeyValueList KeyValueList { get; } = new(1024);

                private InitializationData() { }

                public static InitializationData Get()
                {
                    if (!_weakInstance.TryGetTarget(out var instance))
                    {
                        instance = new InitializationData();
                        _weakInstance.SetTarget(instance);
                    }

                    instance.Message.Initialize(null, LogLevel.Info);
                    instance.InputBuffer.AsSpan().Clear();
                    instance.KeyValueList.Clear();

                    return instance;
                }

                public void Dispose()
                {
                    if (_inputBuffer is { } inputBuffer)
                    {
                        _inputBuffer = null;
                        ArrayPool<byte>.Shared.Return(inputBuffer);
                    }

                    if (_outputBuffer is { } outputBuffer)
                    {
                        _outputBuffer = null;
                        ArrayPool<char>.Shared.Return(outputBuffer);
                    }
                }
            }
        }
    }
}
