using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using ZeroLog.Configuration;

namespace ZeroLog;

/*

Type layout for 'LogMessage'
Size: 96 bytes. Paddings: 5 bytes (%5 of empty space)
|===========================================|
| Object Header (8 bytes)                   |
|-------------------------------------------|
| Method Table Ptr (8 bytes)                |
|===========================================|
|   0-7: Thread Thread (8 bytes)            |
|-------------------------------------------|
|  8-15: Exception Exception (8 bytes)      |
|-------------------------------------------|
| 16-23: Byte[] _underlyingBuffer (8 bytes) |
|-------------------------------------------|
| 24-31: Object[] _objects (8 bytes)        |
|-------------------------------------------|
| 32-39: Log Logger (8 bytes)               |
|-------------------------------------------|
| 40-47: String ConstantMessage (8 bytes)   |
|-------------------------------------------|
| 48-55: Byte* _startOfBuffer (8 bytes)     |
|-------------------------------------------|
| 56-63: Byte* _dataPointer (8 bytes)       |
|-------------------------------------------|
| 64-71: Byte* _endOfBuffer (8 bytes)       |
|-------------------------------------------|
| 72-75: LogLevel Level (4 bytes)           |
|-------------------------------------------|
| 76-79: Int32 _bufferLength (4 bytes)      |
|-------------------------------------------|
|    80: Byte _objectIndex (1 byte)         |
|-------------------------------------------|
|    81: Boolean IsTruncated (1 byte)       |
|-------------------------------------------|
|    82: Boolean ReturnToPool (1 byte)      |
|-------------------------------------------|
| 83-87: padding (5 bytes)                  |
|-------------------------------------------|
| 88-95: DateTime Timestamp (8 bytes)       |
|===========================================|


Type layout for 'LogMessage'
Size: 88 bytes. Paddings: 5 bytes (%5 of empty space)
|===========================================|
| Object Header (8 bytes)                   |
|-------------------------------------------|
| Method Table Ptr (8 bytes)                |
|===========================================|
|   0-7: Thread Thread (8 bytes)            |
|-------------------------------------------|
|  8-15: Exception Exception (8 bytes)      |
|-------------------------------------------|
| 16-23: Byte[] _underlyingBuffer (8 bytes) |
|-------------------------------------------|
| 24-31: Object[] _objects (8 bytes)        |
|-------------------------------------------|
| 32-39: Log Logger (8 bytes)               |
|-------------------------------------------|
| 40-47: String ConstantMessage (8 bytes)   |
|-------------------------------------------|
| 48-55: Byte* _startOfBuffer (8 bytes)     |
|-------------------------------------------|
| 56-59: LogLevel Level (4 bytes)           |
|-------------------------------------------|
| 60-63: Int32 _bufferLength (4 bytes)      |
|-------------------------------------------|
| 64-67: Int32 _dataIndex (4 bytes)         |
|-------------------------------------------|
| 68-71: Int32 _endIndex (4 bytes)          |
|-------------------------------------------|
|    72: Byte _objectIndex (1 byte)         |
|-------------------------------------------|
|    73: Boolean IsTruncated (1 byte)       |
|-------------------------------------------|
|    74: Boolean ReturnToPool (1 byte)      |
|-------------------------------------------|
| 75-79: padding (5 bytes)                  |
|-------------------------------------------|
| 80-87: DateTime Timestamp (8 bytes)       |
|===========================================|


Type layout for 'LogMessage'
Size: 80 bytes. Paddings: 1 bytes (%1 of empty space)
|===========================================|
| Object Header (8 bytes)                   |
|-------------------------------------------|
| Method Table Ptr (8 bytes)                |
|===========================================|
|   0-7: Thread Thread (8 bytes)            |
|-------------------------------------------|
|  8-15: Exception Exception (8 bytes)      |
|-------------------------------------------|
| 16-23: Byte[] _underlyingBuffer (8 bytes) |
|-------------------------------------------|
| 24-31: Object[] _objects (8 bytes)        |
|-------------------------------------------|
| 32-39: Log Logger (8 bytes)               |
|-------------------------------------------|
| 40-47: String ConstantMessage (8 bytes)   |
|-------------------------------------------|
| 48-51: LogLevel Level (4 bytes)           |
|-------------------------------------------|
| 52-55: Int32 _startBufferIndex (4 bytes)  |
|-------------------------------------------|
| 56-59: Int32 _bufferLength (4 bytes)      |
|-------------------------------------------|
| 60-63: Int32 _dataIndex (4 bytes)         |
|-------------------------------------------|
| 64-67: Int32 _endIndex (4 bytes)          |
|-------------------------------------------|
|    68: Byte _objectIndex (1 byte)         |
|-------------------------------------------|
|    69: Boolean IsTruncated (1 byte)       |
|-------------------------------------------|
|    70: Boolean ReturnToPool (1 byte)      |
|-------------------------------------------|
|    71: padding (1 byte)                   |
|-------------------------------------------|
| 72-79: DateTime Timestamp (8 bytes)       |
|===========================================|


Type layout for 'LogMessage'
Size: 72 bytes. Paddings: 1 bytes (%1 of empty space)
|===========================================|
| Object Header (8 bytes)                   |
|-------------------------------------------|
| Method Table Ptr (8 bytes)                |
|===========================================|
|   0-7: Thread Thread (8 bytes)            |
|-------------------------------------------|
|  8-15: Exception Exception (8 bytes)      |
|-------------------------------------------|
| 16-23: Byte[] _underlyingBuffer (8 bytes) |
|-------------------------------------------|
| 24-31: Object _theObject (8 bytes)        |
|-------------------------------------------|
| 32-39: Log Logger (8 bytes)               |
|-------------------------------------------|
| 40-43: LogLevel Level (4 bytes)           |
|-------------------------------------------|
| 44-47: Int32 _startBufferIndex (4 bytes)  |
|-------------------------------------------|
| 48-51: Int32 _bufferLength (4 bytes)      |
|-------------------------------------------|
| 52-55: Int32 _dataIndex (4 bytes)         |
|-------------------------------------------|
| 56-59: Int32 _endIndex (4 bytes)          |
|-------------------------------------------|
|    60: Byte _objectIndex (1 byte)         |
|-------------------------------------------|
|    61: Boolean IsTruncated (1 byte)       |
|-------------------------------------------|
|    62: Boolean ReturnToPool (1 byte)      |
|-------------------------------------------|
|    63: padding (1 byte)                   |
|-------------------------------------------|
| 64-71: DateTime Timestamp (8 bytes)       |
|===========================================|

*/

unsafe partial class LogMessage
{
    internal static readonly LogMessage Empty = new(string.Empty) { Level = LogLevel.None };

    [SuppressMessage("ReSharper", "NotAccessedField.Local", Justification = "This field is a GC root for the underlying buffer")]
    private readonly byte[]? _underlyingBuffer;

    private readonly int _startBufferIndex;
    private readonly int _bufferLength;
    private readonly object? _theObject;


    private int _dataIndex;
    private int _endIndex;
    private byte _objectIndex;

    internal Log? Logger { get; private set; }
    internal bool IsTruncated { get; private set; }


    internal bool ReturnToPool { get; set; }

    internal string? ConstantMessage => _theObject as string;
    private  object?[] _objects => _theObject as object?[] ?? [];
    private byte* _startOfBuffer => (byte*)Unsafe.AsPointer(ref MemoryMarshal.GetArrayDataReference(_underlyingBuffer!)) + _startBufferIndex;

    internal LogMessage(string message)
    {
        _theObject = message ?? string.Empty;
    }

    internal LogMessage(BufferSegment bufferSegment, int objectCapacity)
    {
        objectCapacity = Math.Min(objectCapacity, byte.MaxValue);
        _theObject = objectCapacity > 0 ? new object[objectCapacity] : [];

        _startBufferIndex = (int)(bufferSegment.Data - (byte*)Unsafe.AsPointer(ref MemoryMarshal.GetArrayDataReference(bufferSegment.UnderlyingBuffer!)));
        _bufferLength = bufferSegment.Length;
        _underlyingBuffer = bufferSegment.UnderlyingBuffer;

        _dataIndex = 0;
        _endIndex = bufferSegment.Length;
    }

    internal void Initialize(Log? log, LogLevel level)
    {
        if (ReferenceEquals(this, Empty)) // Avoid overhead for ignored messages
            return;

#if NET8_0_OR_GREATER
        Timestamp = log?.Config.TimeProvider.GetUtcNow().DateTime ?? DateTime.UtcNow;
#else
        Timestamp = DateTime.UtcNow;
#endif

        Level = level;
        Thread = Thread.CurrentThread;
        Exception = null;
        Logger = log;

        _dataIndex = 0;
        _endIndex = _bufferLength;
        _objectIndex = 0;
        IsTruncated = false;

#if DEBUG
        //new Span<byte>(_startOfBuffer, _bufferLength).Fill(0xCC);
        _objects.AsSpan().Fill(null);
#endif
    }

    public partial void Log()
    {
        if (!ReferenceEquals(this, Empty))
            Logger?.Submit(this);
    }

    /// <summary>
    /// Creates a <see cref="LogMessage"/> for unit testing purposes.
    /// </summary>
    /// <param name="level">The message log level.</param>
    /// <param name="bufferSize">The message buffer size. See <see cref="ZeroLogConfiguration.LogMessageBufferSize"/>.</param>
    /// <param name="stringCapacity">The string argument capacity. See <see cref="ZeroLogConfiguration.LogMessageStringCapacity"/>.</param>
    /// <returns>A standalone log message.</returns>
    /// <seealso cref="Formatting.LoggedMessage.CreateTestMessage"/>
    public static LogMessage CreateTestMessage(LogLevel level, int bufferSize, int stringCapacity)
        => CreateTestMessage(null, level, bufferSize, stringCapacity);

    /// <summary>
    /// Creates a <see cref="LogMessage"/> for unit testing purposes.
    /// </summary>
    /// <param name="log">The message logger.</param>
    /// <param name="level">The message log level.</param>
    /// <param name="bufferSize">The message buffer size. See <see cref="ZeroLogConfiguration.LogMessageBufferSize"/>.</param>
    /// <param name="stringCapacity">The string argument capacity. See <see cref="ZeroLogConfiguration.LogMessageStringCapacity"/>.</param>
    /// <returns>A standalone log message.</returns>
    /// <seealso cref="Formatting.LoggedMessage.CreateTestMessage"/>
    public static LogMessage CreateTestMessage(Log? log, LogLevel level, int bufferSize, int stringCapacity)
    {
        var message = new LogMessage(BufferSegmentProvider.CreateStandaloneSegment(bufferSize), stringCapacity);
        message.Initialize(log, level);
        return message;
    }

    internal LogMessage CloneMetadata()
    {
        return new LogMessage(string.Empty)
        {
            Level = Level,
            Timestamp = Timestamp,
            Thread = Thread,
            Exception = Exception,
            Logger = Logger,
            IsTruncated = IsTruncated
        };
    }
}
