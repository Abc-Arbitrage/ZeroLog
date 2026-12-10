using System;
using System.Collections.Generic;

namespace ZeroLog.Formatting;

/// <summary>
/// A list of log message metadata as key/value pairs.
/// </summary>
public sealed class KeyValueList
{
    private readonly List<InternalItem> _items;

    private readonly char[] _charBuffer;
    private readonly byte[] _byteBuffer;
    private int _charPosition;
    private int _bytePosition;

    /// <summary>
    /// The number of items contained in the list.
    /// </summary>
    public int Count => _items.Count;

    internal KeyValueList(int bufferSize)
    {
        _items = new(byte.MaxValue);
        _charBuffer = GC.AllocateUninitializedArray<char>(bufferSize);
        _byteBuffer = GC.AllocateUninitializedArray<byte>(bufferSize);
    }

    internal KeyValueList(KeyValueList other)
    {
        _charBuffer = GC.AllocateUninitializedArray<char>(other._charPosition);
        _byteBuffer = GC.AllocateUninitializedArray<byte>(other._bytePosition);

        other._charBuffer.AsSpan(0, other._charPosition).CopyTo(_charBuffer);
        other._byteBuffer.AsSpan(0, other._bytePosition).CopyTo(_byteBuffer);

        _charPosition = other._charPosition;
        _bytePosition = other._bytePosition;

        _items = new(other._items);
    }

    /// <summary>
    /// Gets the item at the specified index.
    /// </summary>
    /// <param name="index">The item index.</param>
    public LoggedKeyValue this[int index]
    {
        get
        {
            var item = _items[index];

            return new LoggedKeyValue(
                item.Key,
                item.ArgumentType,
                _charBuffer.AsSpan(item.StringValueOffset, item.StringValueLength),
                _byteBuffer.AsSpan(item.RawDataOffset, item.RawDataLength)
            );
        }
    }

    internal void Clear()
    {
        _charPosition = 0;
        _bytePosition = 0;
        _items.Clear();
    }

    internal Span<char> GetRemainingBuffer()
        => _charBuffer.AsSpan(_charPosition);

    internal bool Add(string key, string? value)
    {
        if (value is null)
        {
            _items.Add(new InternalItem(key, ArgumentType.Null, 0, 0, 0, 0));
            return true;
        }

        var outputBuffer = GetRemainingBuffer();
        var charsToCopy = Math.Min(value.Length, outputBuffer.Length);
        value.AsSpan(0, charsToCopy).CopyTo(outputBuffer);

        _items.Add(new InternalItem(key, ArgumentType.String, _charPosition, charsToCopy, 0, 0));
        _charPosition += charsToCopy;

        return charsToCopy == value.Length;
    }

    internal bool Add(string key, ArgumentType argumentType, int stringValueLength, ReadOnlySpan<byte> rawData)
    {
        if (_bytePosition + rawData.Length > _byteBuffer.Length)
            return false;

        rawData.CopyTo(_byteBuffer.AsSpan(_bytePosition));
        _items.Add(new InternalItem(key, argumentType, _charPosition, stringValueLength, _bytePosition, rawData.Length));

        _charPosition += stringValueLength;
        _bytePosition += rawData.Length;

        return true;
    }

    /// <summary>
    /// Gets an enumerator over this list.
    /// </summary>
    public Enumerator GetEnumerator()
        => new(this);

    private record struct InternalItem(
        string Key,
        ArgumentType ArgumentType,
        int StringValueOffset,
        int StringValueLength,
        int RawDataOffset,
        int RawDataLength
    );

    /// <summary>
    /// An enumerator over a <see cref="KeyValueList"/>.
    /// </summary>
    public ref struct Enumerator
    {
        private readonly KeyValueList _keyValueList;
        private int _index;

        internal Enumerator(KeyValueList keyValueList)
        {
            _keyValueList = keyValueList;
            _index = -1;
        }

        /// <summary>
        /// Gets the current item.
        /// </summary>
        public LoggedKeyValue Current => _keyValueList[_index];

        /// <summary>
        /// Moves to the next item.
        /// </summary>
        public bool MoveNext()
            => ++_index < _keyValueList.Count;
    }
}
