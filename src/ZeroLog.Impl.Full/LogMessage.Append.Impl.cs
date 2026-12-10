using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using ZeroLog.Support;

namespace ZeroLog;

unsafe partial class LogMessage
{
    internal partial void InternalAppendString(string? value)
    {
        if (value is not null)
        {
            var dataPointer = _dataPointer;
            var objectIndex = _objectIndex;
            var objects = _objects;

            if (dataPointer + sizeof(ArgumentType) + sizeof(byte) <= _endOfBuffer && objectIndex < objects.Length)
            {
                *(ArgumentType*)dataPointer = ArgumentType.String;
                dataPointer += sizeof(ArgumentType);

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
            InternalAppendNull();
        }
    }

    private void InternalAppendNull()
    {
        var dataPointer = _dataPointer;

        if (dataPointer + sizeof(ArgumentType) <= _endOfBuffer)
        {
            *(ArgumentType*)dataPointer = ArgumentType.Null;
            dataPointer += sizeof(ArgumentType);

            _dataPointer = dataPointer;
        }
        else
        {
            TruncateMessage();
        }
    }

    internal partial void InternalAppendValueType<T>(T value, ArgumentType argType)
        where T : unmanaged
    {
        var dataPointer = _dataPointer;

        if (dataPointer + sizeof(ArgumentType) + sizeof(T) <= _endOfBuffer)
        {
            *(ArgumentType*)dataPointer = argType;
            dataPointer += sizeof(ArgumentType);

            *(T*)dataPointer = value;
            dataPointer += sizeof(T);

            _dataPointer = dataPointer;
        }
        else
        {
            TruncateMessage();
        }
    }

    internal partial void InternalAppendValueType<T>(T? value, ArgumentType argType)
        where T : unmanaged
    {
        if (value is not null)
            InternalAppendValueType(value.GetValueOrDefault(), argType);
        else
            InternalAppendNull();
    }

    internal partial void InternalAppendValueType<T>(T value, string format, ArgumentType argType)
        where T : unmanaged
    {
        var dataPointer = _dataPointer;
        var objectIndex = _objectIndex;
        var objects = _objects;

        if (dataPointer + sizeof(ArgumentType) + sizeof(byte) + sizeof(T) <= _endOfBuffer && objectIndex < objects.Length)
        {
            *(ArgumentType*)dataPointer = argType | ArgumentType.FormatFlag;
            dataPointer += sizeof(ArgumentType);

            objects[objectIndex] = format;

            *dataPointer = objectIndex;
            ++dataPointer;

            ++objectIndex;

            *(T*)dataPointer = value;
            dataPointer += sizeof(T);

            _dataPointer = dataPointer;
            _objectIndex = objectIndex;
        }
        else
        {
            TruncateMessage();
        }
    }

    internal partial void InternalAppendValueType<T>(T? value, string format, ArgumentType argType)
        where T : unmanaged
    {
        if (value is not null)
            InternalAppendValueType(value.GetValueOrDefault(), format, argType);
        else
            InternalAppendNull();
    }

    internal partial void InternalAppendEnum<T>(T value)
        where T : struct, Enum
    {
        var dataPointer = _dataPointer;

        if (dataPointer + sizeof(ArgumentType) + sizeof(EnumArg) <= _endOfBuffer)
        {
            *(ArgumentType*)dataPointer = ArgumentType.Enum;
            dataPointer += sizeof(ArgumentType);

            *(EnumArg*)dataPointer = new EnumArg(TypeUtil<T>.TypeHandle, EnumCache.ToUInt64(value));
            dataPointer += sizeof(EnumArg);

            _dataPointer = dataPointer;
        }
        else
        {
            TruncateMessage();
        }
    }

    internal partial void InternalAppendEnum<T>(T? value)
        where T : struct, Enum
    {
        if (value is not null)
            InternalAppendEnum(value.GetValueOrDefault());
        else
            InternalAppendNull();
    }

    [SuppressMessage("ReSharper", "ReplaceSliceWithRangeIndexer")]
    internal partial void InternalAppendStringSpan(ReadOnlySpan<char> value)
    {
        if (value.Length > 0)
        {
            var dataPointer = _dataPointer;
            var remainingBytes = (int)(_endOfBuffer - dataPointer) - sizeof(ArgumentType) - sizeof(int);

            if (remainingBytes > 0)
            {
                var lengthInChars = value.Length;

                if (lengthInChars * sizeof(char) > remainingBytes)
                {
                    lengthInChars = remainingBytes / sizeof(char);

                    if (lengthInChars == 0)
                    {
                        TruncateMessage();
                        return;
                    }
                }

                *(ArgumentType*)dataPointer = ArgumentType.StringSpan;
                dataPointer += sizeof(ArgumentType);

                *(int*)dataPointer = lengthInChars;
                dataPointer += sizeof(int);

                value.Slice(0, lengthInChars).CopyTo(new Span<char>(dataPointer, lengthInChars));
                dataPointer += lengthInChars * sizeof(char);

                _dataPointer = dataPointer;

                if (value.Length * sizeof(char) > remainingBytes)
                    TruncateMessage();
            }
            else
            {
                TruncateMessage();
            }
        }
    }

    [SuppressMessage("ReSharper", "ReplaceSliceWithRangeIndexer")]
    internal partial void InternalAppendUtf8StringSpan(ReadOnlySpan<byte> value)
    {
        if (value.Length > 0)
        {
            var dataPointer = _dataPointer;
            var remainingBytes = (int)(_endOfBuffer - dataPointer) - sizeof(ArgumentType) - sizeof(int);

            if (remainingBytes > 0)
            {
                var lengthInBytes = Math.Min(value.Length, remainingBytes);

                *(ArgumentType*)dataPointer = ArgumentType.Utf8StringSpan;
                dataPointer += sizeof(ArgumentType);

                *(int*)dataPointer = lengthInBytes;
                dataPointer += sizeof(int);

                value.Slice(0, lengthInBytes).CopyTo(new Span<byte>(dataPointer, lengthInBytes));
                dataPointer += lengthInBytes;

                _dataPointer = dataPointer;

                if (value.Length > remainingBytes)
                    TruncateMessage();
            }
            else
            {
                TruncateMessage();
            }
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void TruncateMessage()
    {
        // Avoid writes to the Empty message memory.
        if (ReferenceEquals(this, Empty))
            return;

        IsTruncated = true;
        _endOfBuffer = _dataPointer;
    }
}
