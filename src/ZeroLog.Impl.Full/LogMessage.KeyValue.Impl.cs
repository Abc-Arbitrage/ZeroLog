using System;
using ZeroLog.Support;

namespace ZeroLog;

unsafe partial class LogMessage
{
    private partial void InternalAppendKeyValue(string key, string? value)
    {
        if (_dataIndex + sizeof(ArgumentType) + sizeof(byte) + sizeof(ArgumentType) + sizeof(byte) <= _endIndex && _objectIndex + 1 < _objects.Length)
        {
            *(ArgumentType*)(_startOfBuffer + _dataIndex) = ArgumentType.KeyString;
            _dataIndex += sizeof(ArgumentType);

            _objects[_objectIndex] = key;

            *(_startOfBuffer + _dataIndex) = _objectIndex;
            ++_dataIndex;

            ++_objectIndex;

            if (value is not null)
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
                *(ArgumentType*)(_startOfBuffer + _dataIndex) = ArgumentType.Null;
                _dataIndex += sizeof(ArgumentType);
            }
        }
        else
        {
            TruncateMessage();
        }
    }

    private partial void InternalAppendKeyValue<T>(string key, T value, ArgumentType argType)
        where T : unmanaged
    {
        if (_dataIndex + sizeof(ArgumentType) + sizeof(byte) + sizeof(ArgumentType) + sizeof(T) <= _endIndex && _objectIndex < _objects.Length)
        {
            *(ArgumentType*)(_startOfBuffer + _dataIndex) = ArgumentType.KeyString;
            _dataIndex += sizeof(ArgumentType);

            _objects[_objectIndex] = key;

            *(_startOfBuffer + _dataIndex) = _objectIndex;
            ++_dataIndex;

            ++_objectIndex;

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

    private partial void InternalAppendKeyValue<T>(string key, T? value, ArgumentType argType)
        where T : unmanaged
    {
        if (_dataIndex + sizeof(ArgumentType) + sizeof(byte) + sizeof(ArgumentType) + sizeof(T) <= _endIndex && _objectIndex < _objects.Length)
        {
            *(ArgumentType*)(_startOfBuffer + _dataIndex) = ArgumentType.KeyString;
            _dataIndex += sizeof(ArgumentType);

            _objects[_objectIndex] = key;

            *(_startOfBuffer + _dataIndex) = _objectIndex;
            ++_dataIndex;

            ++_objectIndex;

            if (value is not null)
            {
                *(ArgumentType*)(_startOfBuffer + _dataIndex) = argType;
                _dataIndex += sizeof(ArgumentType);

                *(T*)(_startOfBuffer + _dataIndex) = value.GetValueOrDefault();
                _dataIndex += sizeof(T);
            }
            else
            {
                *(ArgumentType*)(_startOfBuffer + _dataIndex) = ArgumentType.Null;
                _dataIndex += sizeof(ArgumentType);
            }
        }
        else
        {
            TruncateMessage();
        }
    }

    private partial void InternalAppendKeyValue<T>(string key, T value)
        where T : struct, Enum
    {
        if (_dataIndex + sizeof(ArgumentType) + sizeof(byte) + sizeof(ArgumentType) + sizeof(EnumArg) <= _endIndex && _objectIndex < _objects.Length)
        {
            *(ArgumentType*)(_startOfBuffer + _dataIndex) = ArgumentType.KeyString;
            _dataIndex += sizeof(ArgumentType);

            _objects[_objectIndex] = key;

            *(_startOfBuffer + _dataIndex) = _objectIndex;
            ++_dataIndex;

            ++_objectIndex;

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

    private partial void InternalAppendKeyValue<T>(string key, T? value)
        where T : struct, Enum
    {
        if (_dataIndex + sizeof(ArgumentType) + sizeof(byte) + sizeof(ArgumentType) + sizeof(EnumArg) <= _endIndex && _objectIndex < _objects.Length)
        {
            *(ArgumentType*)(_startOfBuffer + _dataIndex) = ArgumentType.KeyString;
            _dataIndex += sizeof(ArgumentType);

            _objects[_objectIndex] = key;

            *(_startOfBuffer + _dataIndex) = _objectIndex;
            ++_dataIndex;

            ++_objectIndex;

            if (value is not null)
            {
                *(ArgumentType*)(_startOfBuffer + _dataIndex) = ArgumentType.Enum;
                _dataIndex += sizeof(ArgumentType);

                *(EnumArg*)(_startOfBuffer + _dataIndex) = new EnumArg(TypeUtil<T>.TypeHandle, EnumCache.ToUInt64(value.GetValueOrDefault()));
                _dataIndex += sizeof(EnumArg);
            }
            else
            {
                *(ArgumentType*)(_startOfBuffer + _dataIndex) = ArgumentType.Null;
                _dataIndex += sizeof(ArgumentType);
            }
        }
        else
        {
            TruncateMessage();
        }
    }

    private partial void InternalAppendKeyValue(string key, ReadOnlySpan<char> value)
    {
        if (_dataIndex + sizeof(ArgumentType) + sizeof(byte) + sizeof(ArgumentType) + sizeof(int) + value.Length * sizeof(char) <= _endIndex && _objectIndex < _objects.Length)
        {
            *(ArgumentType*)(_startOfBuffer + _dataIndex) = ArgumentType.KeyString;
            _dataIndex += sizeof(ArgumentType);

            _objects[_objectIndex] = key;

            *(_startOfBuffer + _dataIndex) = _objectIndex;
            ++_dataIndex;

            ++_objectIndex;

            InternalAppendStringSpan(value);
        }
        else
        {
            TruncateMessage();
        }
    }

    private partial void InternalAppendKeyValue(string key, ReadOnlySpan<byte> value)
    {
        if (_dataIndex + sizeof(ArgumentType) + sizeof(byte) + sizeof(ArgumentType) + sizeof(int) + value.Length <= _endIndex && _objectIndex < _objects.Length)
        {
            *(ArgumentType*)(_startOfBuffer + _dataIndex) = ArgumentType.KeyString;
            _dataIndex += sizeof(ArgumentType);

            _objects[_objectIndex] = key;

            *(_startOfBuffer + _dataIndex) = _objectIndex;
            ++_dataIndex;

            ++_objectIndex;

            InternalAppendUtf8StringSpan(value);
        }
        else
        {
            TruncateMessage();
        }
    }
}
