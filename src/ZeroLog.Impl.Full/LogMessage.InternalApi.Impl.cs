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
        if (_dataIndex + sizeof(ArgumentType) + sizeof(byte) <= _endIndex && _objectIndex < _objects.Length && chain?.Version <= InternalApi.Chain.LatestVersion)
        {
            *(ArgumentType*)(_startOfBuffer + _dataIndex) = ArgumentType.Chain;
            _dataIndex += sizeof(ArgumentType);

            _objects[_objectIndex] = chain;

            *(_startOfBuffer + _dataIndex) = _objectIndex;
            ++_dataIndex;

            ++_objectIndex;
        }
        else
        {
            TruncateMessage();
        }
    }

    internal partial void InternalAppendChainValue(string? value)
    {
        if (_dataIndex + sizeof(byte) <= _endIndex)
        {
            if (value is not null)
            {
                if (_objectIndex < _objects.Length)
                {
                    _objects[_objectIndex] = value;

                    *(_startOfBuffer + _dataIndex) = _objectIndex;
                    ++_dataIndex;

                    ++_objectIndex;
                }
                else
                {
                    TruncateMessage();
                }
            }
            else
            {
                *(_startOfBuffer + _dataIndex) = InternalApi.Chain.NullStringIndex;
                ++_dataIndex;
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
        if (_dataIndex + sizeof(T) <= _endIndex)
        {
            *(T*)(_startOfBuffer + _dataIndex) = value;
            _dataIndex += sizeof(T);
        }
        else
        {
            TruncateMessage();
        }
    }

    internal partial void InternalAppendChainValue<T>(T? value)
        where T : unmanaged
    {
        if (_dataIndex + 1 + sizeof(T) <= _endIndex)
        {
            if (value is not null)
            {
                *(_startOfBuffer + _dataIndex) = 1;
                ++_dataIndex;

                *(T*)(_startOfBuffer + _dataIndex) = value.GetValueOrDefault();
                _dataIndex += sizeof(T);
            }
            else
            {
                *(_startOfBuffer + _dataIndex) = 0;
                ++_dataIndex;
            }
        }
        else
        {
            TruncateMessage();
        }
    }

    internal partial void InternalAppendChainEnumValue<T>(T value)
        where T : struct, Enum
    {
        if (_dataIndex + sizeof(EnumArg) <= _endIndex)
        {
            *(EnumArg*)(_startOfBuffer + _dataIndex) = new EnumArg(TypeUtil<T>.TypeHandle, EnumCache.ToUInt64(value));
            _dataIndex += sizeof(EnumArg);
        }
        else
        {
            TruncateMessage();
        }
    }

    internal partial void InternalAppendChainEnumValue<T>(T? value)
        where T : struct, Enum
    {
        if (_dataIndex + 1 + sizeof(EnumArg) <= _endIndex)
        {
            if (value is not null)
            {
                *(_startOfBuffer + _dataIndex) = 1;
                ++_dataIndex;

                *(EnumArg*)(_startOfBuffer + _dataIndex) = new EnumArg(TypeUtil<T>.TypeHandle, EnumCache.ToUInt64(value.GetValueOrDefault()));
                _dataIndex += sizeof(EnumArg);
            }
            else
            {
                *(_startOfBuffer + _dataIndex) = 0;
                ++_dataIndex;
            }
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
