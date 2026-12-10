using System;
using ZeroLog.Support;

namespace ZeroLog;

unsafe partial class LogMessage
{
    private partial void InternalAppendKeyValue(string key, string? value)
    {
        var dataPointer = _dataPointer;
        var objectIndex = _objectIndex;
        var objects = _objects;

        if (dataPointer + sizeof(ArgumentType) + sizeof(byte) + sizeof(ArgumentType) + sizeof(byte) <= _endOfBuffer && objectIndex + 1 < objects.Length)
        {
            *(ArgumentType*)dataPointer = ArgumentType.KeyString;
            dataPointer += sizeof(ArgumentType);

            objects[objectIndex] = key;

            *dataPointer = objectIndex;
            ++dataPointer;

            ++objectIndex;

            if (value is not null)
            {
                *(ArgumentType*)dataPointer = ArgumentType.String;
                dataPointer += sizeof(ArgumentType);

                objects[objectIndex] = value;

                *dataPointer = objectIndex;
                ++dataPointer;

                ++objectIndex;
            }
            else
            {
                *(ArgumentType*)dataPointer = ArgumentType.Null;
                dataPointer += sizeof(ArgumentType);
            }

            _dataPointer = dataPointer;
            _objectIndex = objectIndex;
        }
        else
        {
            TruncateMessage();
        }
    }

    private partial void InternalAppendKeyValue<T>(string key, T value, ArgumentType argType)
        where T : unmanaged
    {
        var dataPointer = _dataPointer;
        var objectIndex = _objectIndex;
        var objects = _objects;

        if (dataPointer + sizeof(ArgumentType) + sizeof(byte) + sizeof(ArgumentType) + sizeof(T) <= _endOfBuffer && objectIndex < objects.Length)
        {
            *(ArgumentType*)dataPointer = ArgumentType.KeyString;
            dataPointer += sizeof(ArgumentType);

            objects[objectIndex] = key;

            *dataPointer = objectIndex;
            ++dataPointer;

            ++objectIndex;

            *(ArgumentType*)dataPointer = argType;
            dataPointer += sizeof(ArgumentType);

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

    private partial void InternalAppendKeyValue<T>(string key, T? value, ArgumentType argType)
        where T : unmanaged
    {
        var dataPointer = _dataPointer;
        var objectIndex = _objectIndex;
        var objects = _objects;

        if (dataPointer + sizeof(ArgumentType) + sizeof(byte) + sizeof(ArgumentType) + sizeof(T) <= _endOfBuffer && objectIndex < objects.Length)
        {
            *(ArgumentType*)dataPointer = ArgumentType.KeyString;
            dataPointer += sizeof(ArgumentType);

            objects[objectIndex] = key;

            *dataPointer = objectIndex;
            ++dataPointer;

            ++objectIndex;

            if (value is not null)
            {
                *(ArgumentType*)dataPointer = argType;
                dataPointer += sizeof(ArgumentType);

                *(T*)dataPointer = value.GetValueOrDefault();
                dataPointer += sizeof(T);
            }
            else
            {
                *(ArgumentType*)dataPointer = ArgumentType.Null;
                dataPointer += sizeof(ArgumentType);
            }

            _dataPointer = dataPointer;
            _objectIndex = objectIndex;
        }
        else
        {
            TruncateMessage();
        }
    }

    private partial void InternalAppendKeyValue<T>(string key, T value)
        where T : struct, Enum
    {
        var dataPointer = _dataPointer;
        var objectIndex = _objectIndex;
        var objects = _objects;

        if (dataPointer + sizeof(ArgumentType) + sizeof(byte) + sizeof(ArgumentType) + sizeof(EnumArg) <= _endOfBuffer && objectIndex < objects.Length)
        {
            *(ArgumentType*)dataPointer = ArgumentType.KeyString;
            dataPointer += sizeof(ArgumentType);

            objects[objectIndex] = key;

            *dataPointer = objectIndex;
            ++dataPointer;

            ++objectIndex;

            *(ArgumentType*)dataPointer = ArgumentType.Enum;
            dataPointer += sizeof(ArgumentType);

            *(EnumArg*)dataPointer = new EnumArg(TypeUtil<T>.TypeHandle, EnumCache.ToUInt64(value));
            dataPointer += sizeof(EnumArg);

            _dataPointer = dataPointer;
            _objectIndex = objectIndex;
        }
        else
        {
            TruncateMessage();
        }
    }

    private partial void InternalAppendKeyValue<T>(string key, T? value)
        where T : struct, Enum
    {
        var dataPointer = _dataPointer;
        var objectIndex = _objectIndex;
        var objects = _objects;

        if (dataPointer + sizeof(ArgumentType) + sizeof(byte) + sizeof(ArgumentType) + sizeof(EnumArg) <= _endOfBuffer && objectIndex < objects.Length)
        {
            *(ArgumentType*)dataPointer = ArgumentType.KeyString;
            dataPointer += sizeof(ArgumentType);

            objects[objectIndex] = key;

            *dataPointer = objectIndex;
            ++dataPointer;

            ++objectIndex;

            if (value is not null)
            {
                *(ArgumentType*)dataPointer = ArgumentType.Enum;
                dataPointer += sizeof(ArgumentType);

                *(EnumArg*)dataPointer = new EnumArg(TypeUtil<T>.TypeHandle, EnumCache.ToUInt64(value.GetValueOrDefault()));
                dataPointer += sizeof(EnumArg);
            }
            else
            {
                *(ArgumentType*)dataPointer = ArgumentType.Null;
                dataPointer += sizeof(ArgumentType);
            }

            _dataPointer = dataPointer;
            _objectIndex = objectIndex;
        }
        else
        {
            TruncateMessage();
        }
    }

    private partial void InternalAppendKeyValue(string key, ReadOnlySpan<char> value)
    {
        var dataPointer = _dataPointer;
        var objectIndex = _objectIndex;
        var objects = _objects;

        if (dataPointer + sizeof(ArgumentType) + sizeof(byte) + sizeof(ArgumentType) + sizeof(int) + value.Length * sizeof(char) <= _endOfBuffer && objectIndex < objects.Length)
        {
            *(ArgumentType*)dataPointer = ArgumentType.KeyString;
            dataPointer += sizeof(ArgumentType);

            objects[objectIndex] = key;

            *dataPointer = objectIndex;
            ++dataPointer;

            ++objectIndex;

            _dataPointer = dataPointer;
            _objectIndex = objectIndex;

            InternalAppendStringSpan(value);
        }
        else
        {
            TruncateMessage();
        }
    }

    private partial void InternalAppendKeyValue(string key, ReadOnlySpan<byte> value)
    {
        var dataPointer = _dataPointer;
        var objectIndex = _objectIndex;
        var objects = _objects;

        if (dataPointer + sizeof(ArgumentType) + sizeof(byte) + sizeof(ArgumentType) + sizeof(int) + value.Length <= _endOfBuffer && objectIndex < objects.Length)
        {
            *(ArgumentType*)dataPointer = ArgumentType.KeyString;
            dataPointer += sizeof(ArgumentType);

            objects[objectIndex] = key;

            *dataPointer = objectIndex;
            ++dataPointer;

            ++objectIndex;

            _dataPointer = dataPointer;
            _objectIndex = objectIndex;

            InternalAppendUtf8StringSpan(value);
        }
        else
        {
            TruncateMessage();
        }
    }
}
