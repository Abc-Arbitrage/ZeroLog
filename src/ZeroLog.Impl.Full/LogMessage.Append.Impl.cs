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
            if (_dataIndex + sizeof(ArgumentType) + sizeof(byte) <= _endIndex && _objectIndex < _objects.Length)
            {
                *(ArgumentType*)(_startOfBuffer + _dataIndex) = ArgumentType.String;
                _dataIndex += sizeof(ArgumentType);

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
            InternalAppendNull();
        }
    }

    private void InternalAppendNull()
    {
        if (_dataIndex + sizeof(ArgumentType) <= _endIndex)
        {
            *(ArgumentType*)(_startOfBuffer + _dataIndex) = ArgumentType.Null;
            _dataIndex += sizeof(ArgumentType);
        }
        else
        {
            TruncateMessage();
        }
    }

    internal partial void InternalAppendValueType<T>(T value, ArgumentType argType)
        where T : unmanaged
    {
        if (_dataIndex + sizeof(ArgumentType) + sizeof(T) <= _endIndex)
        {
            *(ArgumentType*)(_startOfBuffer + _dataIndex) = argType;
            _dataIndex += sizeof(ArgumentType);

            *(T*)(_startOfBuffer + _dataIndex) = value;
            _dataIndex += sizeof(T);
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
        if (_dataIndex + sizeof(ArgumentType) + sizeof(byte) + sizeof(T) <= _endIndex && _objectIndex < _objects.Length)
        {
            *(ArgumentType*)(_startOfBuffer + _dataIndex) = argType | ArgumentType.FormatFlag;
            _dataIndex += sizeof(ArgumentType);

            _objects[_objectIndex] = format;

            *(_startOfBuffer + _dataIndex) = _objectIndex;
            ++_dataIndex;

            ++_objectIndex;

            *(T*)(_startOfBuffer + _dataIndex) = value;
            _dataIndex += sizeof(T);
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
        if (_dataIndex + sizeof(ArgumentType) + sizeof(EnumArg) <= _endIndex)
        {
            *(ArgumentType*)(_startOfBuffer + _dataIndex) = ArgumentType.Enum;
            _dataIndex += sizeof(ArgumentType);

            *(EnumArg*)(_startOfBuffer + _dataIndex) = new EnumArg(TypeUtil<T>.TypeHandle, EnumCache.ToUInt64(value));
            _dataIndex += sizeof(EnumArg);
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
            var remainingBytes = (int)(_endIndex - _dataIndex) - sizeof(ArgumentType) - sizeof(int);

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

                *(ArgumentType*)(_startOfBuffer + _dataIndex) = ArgumentType.StringSpan;
                _dataIndex += sizeof(ArgumentType);

                *(int*)(_startOfBuffer + _dataIndex) = lengthInChars;
                _dataIndex += sizeof(int);

                value.Slice(0, lengthInChars).CopyTo(new Span<char>(_startOfBuffer + _dataIndex, lengthInChars));
                _dataIndex += lengthInChars * sizeof(char);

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
            var remainingBytes = (int)(_endIndex - _dataIndex) - sizeof(ArgumentType) - sizeof(int);

            if (remainingBytes > 0)
            {
                var lengthInBytes = Math.Min(value.Length, remainingBytes);

                *(ArgumentType*)(_startOfBuffer + _dataIndex) = ArgumentType.Utf8StringSpan;
                _dataIndex += sizeof(ArgumentType);

                *(int*)(_startOfBuffer + _dataIndex) = lengthInBytes;
                _dataIndex += sizeof(int);

                value.Slice(0, lengthInBytes).CopyTo(new Span<byte>(_startOfBuffer + _dataIndex, lengthInBytes));
                _dataIndex += lengthInBytes;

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
        IsTruncated = true;
        _endIndex = _dataIndex;
    }
}
