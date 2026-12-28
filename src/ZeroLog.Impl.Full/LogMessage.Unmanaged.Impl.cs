using ZeroLog.Support;

namespace ZeroLog;

unsafe partial class LogMessage
{
    private partial void InternalAppendUnmanaged<T>(ref T value, string? format)
        where T : unmanaged
    {
        if (string.IsNullOrEmpty(format))
        {
            if (_dataIndex + sizeof(ArgumentType) + sizeof(UnmanagedArgHeader) + sizeof(T) <= _endIndex)
            {
                *(ArgumentType*)(_startOfBuffer + _dataIndex) = ArgumentType.Unmanaged;
                _dataIndex += sizeof(ArgumentType);

                *(UnmanagedArgHeader*)(_startOfBuffer + _dataIndex) = new UnmanagedArgHeader(TypeUtil<T>.TypeHandle, sizeof(T));
                _dataIndex += sizeof(UnmanagedArgHeader);

                *(T*)(_startOfBuffer + _dataIndex) = value;
                _dataIndex += sizeof(T);
            }
            else
            {
                TruncateMessage();
            }
        }
        else
        {
            if (_dataIndex + sizeof(ArgumentType) + sizeof(byte) + sizeof(UnmanagedArgHeader) + sizeof(T) <= _endIndex && _objectIndex < _objects.Length)
            {
                *(ArgumentType*)(_startOfBuffer + _dataIndex) = ArgumentType.Unmanaged | ArgumentType.FormatFlag;
                _dataIndex += sizeof(ArgumentType);

                _objects[_objectIndex] = format;

                *(_startOfBuffer + _dataIndex) = _objectIndex;
                ++_dataIndex;

                ++_objectIndex;

                *(UnmanagedArgHeader*)(_startOfBuffer + _dataIndex) = new UnmanagedArgHeader(TypeUtil<T>.TypeHandle, sizeof(T));
                _dataIndex += sizeof(UnmanagedArgHeader);

                *(T*)(_startOfBuffer + _dataIndex) = value;
                _dataIndex += sizeof(T);
            }
            else
            {
                TruncateMessage();
            }
        }
    }

    private partial void InternalAppendUnmanaged<T>(ref T? value, string? format)
        where T : unmanaged
    {
        if (value != null)
        {
            var notNullValue = value.GetValueOrDefault();
            InternalAppendUnmanaged(ref notNullValue, format);
        }
        else
        {
            InternalAppendNull();
        }
    }
}
