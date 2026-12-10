using ZeroLog.Support;

namespace ZeroLog;

unsafe partial class LogMessage
{
    private partial void InternalAppendUnmanaged<T>(ref T value, string? format)
        where T : unmanaged
    {
        var dataPointer = _dataPointer;

        if (string.IsNullOrEmpty(format))
        {
            if (dataPointer + sizeof(ArgumentType) + sizeof(UnmanagedArgHeader) + sizeof(T) <= _endOfBuffer)
            {
                *(ArgumentType*)dataPointer = ArgumentType.Unmanaged;
                dataPointer += sizeof(ArgumentType);

                *(UnmanagedArgHeader*)dataPointer = new UnmanagedArgHeader(TypeUtil<T>.TypeHandle, sizeof(T));
                dataPointer += sizeof(UnmanagedArgHeader);

                *(T*)dataPointer = value;
                dataPointer += sizeof(T);

                _dataPointer = dataPointer;
            }
            else
            {
                TruncateMessage();
            }
        }
        else
        {
            var objectIndex = _objectIndex;
            var objects = _objects;

            if (dataPointer + sizeof(ArgumentType) + sizeof(byte) + sizeof(UnmanagedArgHeader) + sizeof(T) <= _endOfBuffer && objectIndex < objects.Length)
            {
                *(ArgumentType*)dataPointer = ArgumentType.Unmanaged | ArgumentType.FormatFlag;
                dataPointer += sizeof(ArgumentType);

                objects[objectIndex] = format;

                *dataPointer = objectIndex;
                ++dataPointer;

                ++objectIndex;

                *(UnmanagedArgHeader*)dataPointer = new UnmanagedArgHeader(TypeUtil<T>.TypeHandle, sizeof(T));
                dataPointer += sizeof(UnmanagedArgHeader);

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
