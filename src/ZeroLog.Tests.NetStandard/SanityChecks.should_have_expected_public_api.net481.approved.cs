namespace ZeroLog
{
    public sealed class Log
    {
        public bool IsDebugEnabled { get; }
        public bool IsErrorEnabled { get; }
        public bool IsFatalEnabled { get; }
        public bool IsInfoEnabled { get; }
        public bool IsTraceEnabled { get; }
        public bool IsWarnEnabled { get; }
        public ZeroLog.LogMessage Debug() { }
        public void Debug(ZeroLog.Log.DebugInterpolatedStringHandler message) { }
        public void Debug(string? message) { }
        public void Debug(ZeroLog.Log.DebugInterpolatedStringHandler message, System.Exception? ex) { }
        public void Debug(string? message, System.Exception? ex) { }
        public ZeroLog.LogMessage Error() { }
        public void Error(ZeroLog.Log.ErrorInterpolatedStringHandler message) { }
        public void Error(string? message) { }
        public void Error(ZeroLog.Log.ErrorInterpolatedStringHandler message, System.Exception? ex) { }
        public void Error(string? message, System.Exception? ex) { }
        public ZeroLog.LogMessage Fatal() { }
        public void Fatal(ZeroLog.Log.FatalInterpolatedStringHandler message) { }
        public void Fatal(string? message) { }
        public void Fatal(ZeroLog.Log.FatalInterpolatedStringHandler message, System.Exception? ex) { }
        public void Fatal(string? message, System.Exception? ex) { }
        public ZeroLog.LogMessage ForLevel(ZeroLog.LogLevel level) { }
        public ZeroLog.LogMessage Info() { }
        public void Info(ZeroLog.Log.InfoInterpolatedStringHandler message) { }
        public void Info(string? message) { }
        public void Info(ZeroLog.Log.InfoInterpolatedStringHandler message, System.Exception? ex) { }
        public void Info(string? message, System.Exception? ex) { }
        public bool IsEnabled(ZeroLog.LogLevel level) { }
        public override string ToString() { }
        public ZeroLog.LogMessage Trace() { }
        public void Trace(ZeroLog.Log.TraceInterpolatedStringHandler message) { }
        public void Trace(string? message) { }
        public void Trace(ZeroLog.Log.TraceInterpolatedStringHandler message, System.Exception? ex) { }
        public void Trace(string? message, System.Exception? ex) { }
        public ZeroLog.LogMessage Warn() { }
        public void Warn(ZeroLog.Log.WarnInterpolatedStringHandler message) { }
        public void Warn(string? message) { }
        public void Warn(ZeroLog.Log.WarnInterpolatedStringHandler message, System.Exception? ex) { }
        public void Warn(string? message, System.Exception? ex) { }
        public readonly ref struct DebugInterpolatedStringHandler
        {
            public DebugInterpolatedStringHandler(int literalLength, int formattedCount, ZeroLog.Log log, out bool isEnabled) { }
            public void AppendFormatted(System.DateTime value) { }
            public void AppendFormatted(System.DateTime? value) { }
            public void AppendFormatted(System.DateTimeOffset value) { }
            public void AppendFormatted(System.DateTimeOffset? value) { }
            public void AppendFormatted(System.Guid value) { }
            public void AppendFormatted(System.Guid? value) { }
            public void AppendFormatted(nint value) { }
            public void AppendFormatted(System.IntPtr? value) { }
            public void AppendFormatted(System.ReadOnlySpan<byte> value) { }
            public void AppendFormatted(System.ReadOnlySpan<char> value) { }
            public void AppendFormatted(System.TimeSpan value) { }
            public void AppendFormatted(System.TimeSpan? value) { }
            public void AppendFormatted(nuint value) { }
            public void AppendFormatted(System.UIntPtr? value) { }
            public void AppendFormatted(bool value) { }
            public void AppendFormatted(bool? value) { }
            public void AppendFormatted(byte value) { }
            public void AppendFormatted(byte? value) { }
            public void AppendFormatted(char value) { }
            public void AppendFormatted(char? value) { }
            public void AppendFormatted(decimal value) { }
            public void AppendFormatted(decimal? value) { }
            public void AppendFormatted(double value) { }
            public void AppendFormatted(double? value) { }
            public void AppendFormatted(float value) { }
            public void AppendFormatted(float? value) { }
            public void AppendFormatted(int value) { }
            public void AppendFormatted(int? value) { }
            public void AppendFormatted(long value) { }
            public void AppendFormatted(long? value) { }
            public void AppendFormatted(sbyte value) { }
            public void AppendFormatted(sbyte? value) { }
            public void AppendFormatted(short value) { }
            public void AppendFormatted(short? value) { }
            public void AppendFormatted(string? value) { }
            public void AppendFormatted(uint value) { }
            public void AppendFormatted(uint? value) { }
            public void AppendFormatted(ulong value) { }
            public void AppendFormatted(ulong? value) { }
            public void AppendFormatted(ushort value) { }
            public void AppendFormatted(ushort? value) { }
            public void AppendFormatted(System.DateTime value, string format) { }
            public void AppendFormatted(System.DateTime? value, string format) { }
            public void AppendFormatted(System.DateTimeOffset value, string format) { }
            public void AppendFormatted(System.DateTimeOffset? value, string format) { }
            public void AppendFormatted(System.Guid value, string format) { }
            public void AppendFormatted(System.Guid? value, string format) { }
            public void AppendFormatted(nint value, string format) { }
            public void AppendFormatted(System.IntPtr? value, string format) { }
            public void AppendFormatted(System.TimeSpan value, string format) { }
            public void AppendFormatted(System.TimeSpan? value, string format) { }
            public void AppendFormatted(nuint value, string format) { }
            public void AppendFormatted(System.UIntPtr? value, string format) { }
            public void AppendFormatted(byte value, string format) { }
            public void AppendFormatted(byte? value, string format) { }
            public void AppendFormatted(decimal value, string format) { }
            public void AppendFormatted(decimal? value, string format) { }
            public void AppendFormatted(double value, string format) { }
            public void AppendFormatted(double? value, string format) { }
            public void AppendFormatted(float value, string format) { }
            public void AppendFormatted(float? value, string format) { }
            public void AppendFormatted(int value, string format) { }
            public void AppendFormatted(int? value, string format) { }
            public void AppendFormatted(long value, string format) { }
            public void AppendFormatted(long? value, string format) { }
            public void AppendFormatted(sbyte value, string format) { }
            public void AppendFormatted(sbyte? value, string format) { }
            public void AppendFormatted(short value, string format) { }
            public void AppendFormatted(short? value, string format) { }
            public void AppendFormatted(uint value, string format) { }
            public void AppendFormatted(uint? value, string format) { }
            public void AppendFormatted(ulong value, string format) { }
            public void AppendFormatted(ulong? value, string format) { }
            public void AppendFormatted(ushort value, string format) { }
            public void AppendFormatted(ushort? value, string format) { }
            public void AppendFormatted<T>(T value)
                where T :  struct, System.Enum { }
            public void AppendFormatted<T>(T? value)
                where T :  struct, System.Enum { }
            public void AppendFormatted<T>(ZeroLog.LogMessage.AppendOperation<T> operation) { }
            public void AppendLiteral(string value) { }
        }
        public readonly ref struct ErrorInterpolatedStringHandler
        {
            public ErrorInterpolatedStringHandler(int literalLength, int formattedCount, ZeroLog.Log log, out bool isEnabled) { }
            public void AppendFormatted(System.DateTime value) { }
            public void AppendFormatted(System.DateTime? value) { }
            public void AppendFormatted(System.DateTimeOffset value) { }
            public void AppendFormatted(System.DateTimeOffset? value) { }
            public void AppendFormatted(System.Guid value) { }
            public void AppendFormatted(System.Guid? value) { }
            public void AppendFormatted(nint value) { }
            public void AppendFormatted(System.IntPtr? value) { }
            public void AppendFormatted(System.ReadOnlySpan<byte> value) { }
            public void AppendFormatted(System.ReadOnlySpan<char> value) { }
            public void AppendFormatted(System.TimeSpan value) { }
            public void AppendFormatted(System.TimeSpan? value) { }
            public void AppendFormatted(nuint value) { }
            public void AppendFormatted(System.UIntPtr? value) { }
            public void AppendFormatted(bool value) { }
            public void AppendFormatted(bool? value) { }
            public void AppendFormatted(byte value) { }
            public void AppendFormatted(byte? value) { }
            public void AppendFormatted(char value) { }
            public void AppendFormatted(char? value) { }
            public void AppendFormatted(decimal value) { }
            public void AppendFormatted(decimal? value) { }
            public void AppendFormatted(double value) { }
            public void AppendFormatted(double? value) { }
            public void AppendFormatted(float value) { }
            public void AppendFormatted(float? value) { }
            public void AppendFormatted(int value) { }
            public void AppendFormatted(int? value) { }
            public void AppendFormatted(long value) { }
            public void AppendFormatted(long? value) { }
            public void AppendFormatted(sbyte value) { }
            public void AppendFormatted(sbyte? value) { }
            public void AppendFormatted(short value) { }
            public void AppendFormatted(short? value) { }
            public void AppendFormatted(string? value) { }
            public void AppendFormatted(uint value) { }
            public void AppendFormatted(uint? value) { }
            public void AppendFormatted(ulong value) { }
            public void AppendFormatted(ulong? value) { }
            public void AppendFormatted(ushort value) { }
            public void AppendFormatted(ushort? value) { }
            public void AppendFormatted(System.DateTime value, string format) { }
            public void AppendFormatted(System.DateTime? value, string format) { }
            public void AppendFormatted(System.DateTimeOffset value, string format) { }
            public void AppendFormatted(System.DateTimeOffset? value, string format) { }
            public void AppendFormatted(System.Guid value, string format) { }
            public void AppendFormatted(System.Guid? value, string format) { }
            public void AppendFormatted(nint value, string format) { }
            public void AppendFormatted(System.IntPtr? value, string format) { }
            public void AppendFormatted(System.TimeSpan value, string format) { }
            public void AppendFormatted(System.TimeSpan? value, string format) { }
            public void AppendFormatted(nuint value, string format) { }
            public void AppendFormatted(System.UIntPtr? value, string format) { }
            public void AppendFormatted(byte value, string format) { }
            public void AppendFormatted(byte? value, string format) { }
            public void AppendFormatted(decimal value, string format) { }
            public void AppendFormatted(decimal? value, string format) { }
            public void AppendFormatted(double value, string format) { }
            public void AppendFormatted(double? value, string format) { }
            public void AppendFormatted(float value, string format) { }
            public void AppendFormatted(float? value, string format) { }
            public void AppendFormatted(int value, string format) { }
            public void AppendFormatted(int? value, string format) { }
            public void AppendFormatted(long value, string format) { }
            public void AppendFormatted(long? value, string format) { }
            public void AppendFormatted(sbyte value, string format) { }
            public void AppendFormatted(sbyte? value, string format) { }
            public void AppendFormatted(short value, string format) { }
            public void AppendFormatted(short? value, string format) { }
            public void AppendFormatted(uint value, string format) { }
            public void AppendFormatted(uint? value, string format) { }
            public void AppendFormatted(ulong value, string format) { }
            public void AppendFormatted(ulong? value, string format) { }
            public void AppendFormatted(ushort value, string format) { }
            public void AppendFormatted(ushort? value, string format) { }
            public void AppendFormatted<T>(T value)
                where T :  struct, System.Enum { }
            public void AppendFormatted<T>(T? value)
                where T :  struct, System.Enum { }
            public void AppendFormatted<T>(ZeroLog.LogMessage.AppendOperation<T> operation) { }
            public void AppendLiteral(string value) { }
        }
        public readonly ref struct FatalInterpolatedStringHandler
        {
            public FatalInterpolatedStringHandler(int literalLength, int formattedCount, ZeroLog.Log log, out bool isEnabled) { }
            public void AppendFormatted(System.DateTime value) { }
            public void AppendFormatted(System.DateTime? value) { }
            public void AppendFormatted(System.DateTimeOffset value) { }
            public void AppendFormatted(System.DateTimeOffset? value) { }
            public void AppendFormatted(System.Guid value) { }
            public void AppendFormatted(System.Guid? value) { }
            public void AppendFormatted(nint value) { }
            public void AppendFormatted(System.IntPtr? value) { }
            public void AppendFormatted(System.ReadOnlySpan<byte> value) { }
            public void AppendFormatted(System.ReadOnlySpan<char> value) { }
            public void AppendFormatted(System.TimeSpan value) { }
            public void AppendFormatted(System.TimeSpan? value) { }
            public void AppendFormatted(nuint value) { }
            public void AppendFormatted(System.UIntPtr? value) { }
            public void AppendFormatted(bool value) { }
            public void AppendFormatted(bool? value) { }
            public void AppendFormatted(byte value) { }
            public void AppendFormatted(byte? value) { }
            public void AppendFormatted(char value) { }
            public void AppendFormatted(char? value) { }
            public void AppendFormatted(decimal value) { }
            public void AppendFormatted(decimal? value) { }
            public void AppendFormatted(double value) { }
            public void AppendFormatted(double? value) { }
            public void AppendFormatted(float value) { }
            public void AppendFormatted(float? value) { }
            public void AppendFormatted(int value) { }
            public void AppendFormatted(int? value) { }
            public void AppendFormatted(long value) { }
            public void AppendFormatted(long? value) { }
            public void AppendFormatted(sbyte value) { }
            public void AppendFormatted(sbyte? value) { }
            public void AppendFormatted(short value) { }
            public void AppendFormatted(short? value) { }
            public void AppendFormatted(string? value) { }
            public void AppendFormatted(uint value) { }
            public void AppendFormatted(uint? value) { }
            public void AppendFormatted(ulong value) { }
            public void AppendFormatted(ulong? value) { }
            public void AppendFormatted(ushort value) { }
            public void AppendFormatted(ushort? value) { }
            public void AppendFormatted(System.DateTime value, string format) { }
            public void AppendFormatted(System.DateTime? value, string format) { }
            public void AppendFormatted(System.DateTimeOffset value, string format) { }
            public void AppendFormatted(System.DateTimeOffset? value, string format) { }
            public void AppendFormatted(System.Guid value, string format) { }
            public void AppendFormatted(System.Guid? value, string format) { }
            public void AppendFormatted(nint value, string format) { }
            public void AppendFormatted(System.IntPtr? value, string format) { }
            public void AppendFormatted(System.TimeSpan value, string format) { }
            public void AppendFormatted(System.TimeSpan? value, string format) { }
            public void AppendFormatted(nuint value, string format) { }
            public void AppendFormatted(System.UIntPtr? value, string format) { }
            public void AppendFormatted(byte value, string format) { }
            public void AppendFormatted(byte? value, string format) { }
            public void AppendFormatted(decimal value, string format) { }
            public void AppendFormatted(decimal? value, string format) { }
            public void AppendFormatted(double value, string format) { }
            public void AppendFormatted(double? value, string format) { }
            public void AppendFormatted(float value, string format) { }
            public void AppendFormatted(float? value, string format) { }
            public void AppendFormatted(int value, string format) { }
            public void AppendFormatted(int? value, string format) { }
            public void AppendFormatted(long value, string format) { }
            public void AppendFormatted(long? value, string format) { }
            public void AppendFormatted(sbyte value, string format) { }
            public void AppendFormatted(sbyte? value, string format) { }
            public void AppendFormatted(short value, string format) { }
            public void AppendFormatted(short? value, string format) { }
            public void AppendFormatted(uint value, string format) { }
            public void AppendFormatted(uint? value, string format) { }
            public void AppendFormatted(ulong value, string format) { }
            public void AppendFormatted(ulong? value, string format) { }
            public void AppendFormatted(ushort value, string format) { }
            public void AppendFormatted(ushort? value, string format) { }
            public void AppendFormatted<T>(T value)
                where T :  struct, System.Enum { }
            public void AppendFormatted<T>(T? value)
                where T :  struct, System.Enum { }
            public void AppendFormatted<T>(ZeroLog.LogMessage.AppendOperation<T> operation) { }
            public void AppendLiteral(string value) { }
        }
        public readonly ref struct InfoInterpolatedStringHandler
        {
            public InfoInterpolatedStringHandler(int literalLength, int formattedCount, ZeroLog.Log log, out bool isEnabled) { }
            public void AppendFormatted(System.DateTime value) { }
            public void AppendFormatted(System.DateTime? value) { }
            public void AppendFormatted(System.DateTimeOffset value) { }
            public void AppendFormatted(System.DateTimeOffset? value) { }
            public void AppendFormatted(System.Guid value) { }
            public void AppendFormatted(System.Guid? value) { }
            public void AppendFormatted(nint value) { }
            public void AppendFormatted(System.IntPtr? value) { }
            public void AppendFormatted(System.ReadOnlySpan<byte> value) { }
            public void AppendFormatted(System.ReadOnlySpan<char> value) { }
            public void AppendFormatted(System.TimeSpan value) { }
            public void AppendFormatted(System.TimeSpan? value) { }
            public void AppendFormatted(nuint value) { }
            public void AppendFormatted(System.UIntPtr? value) { }
            public void AppendFormatted(bool value) { }
            public void AppendFormatted(bool? value) { }
            public void AppendFormatted(byte value) { }
            public void AppendFormatted(byte? value) { }
            public void AppendFormatted(char value) { }
            public void AppendFormatted(char? value) { }
            public void AppendFormatted(decimal value) { }
            public void AppendFormatted(decimal? value) { }
            public void AppendFormatted(double value) { }
            public void AppendFormatted(double? value) { }
            public void AppendFormatted(float value) { }
            public void AppendFormatted(float? value) { }
            public void AppendFormatted(int value) { }
            public void AppendFormatted(int? value) { }
            public void AppendFormatted(long value) { }
            public void AppendFormatted(long? value) { }
            public void AppendFormatted(sbyte value) { }
            public void AppendFormatted(sbyte? value) { }
            public void AppendFormatted(short value) { }
            public void AppendFormatted(short? value) { }
            public void AppendFormatted(string? value) { }
            public void AppendFormatted(uint value) { }
            public void AppendFormatted(uint? value) { }
            public void AppendFormatted(ulong value) { }
            public void AppendFormatted(ulong? value) { }
            public void AppendFormatted(ushort value) { }
            public void AppendFormatted(ushort? value) { }
            public void AppendFormatted(System.DateTime value, string format) { }
            public void AppendFormatted(System.DateTime? value, string format) { }
            public void AppendFormatted(System.DateTimeOffset value, string format) { }
            public void AppendFormatted(System.DateTimeOffset? value, string format) { }
            public void AppendFormatted(System.Guid value, string format) { }
            public void AppendFormatted(System.Guid? value, string format) { }
            public void AppendFormatted(nint value, string format) { }
            public void AppendFormatted(System.IntPtr? value, string format) { }
            public void AppendFormatted(System.TimeSpan value, string format) { }
            public void AppendFormatted(System.TimeSpan? value, string format) { }
            public void AppendFormatted(nuint value, string format) { }
            public void AppendFormatted(System.UIntPtr? value, string format) { }
            public void AppendFormatted(byte value, string format) { }
            public void AppendFormatted(byte? value, string format) { }
            public void AppendFormatted(decimal value, string format) { }
            public void AppendFormatted(decimal? value, string format) { }
            public void AppendFormatted(double value, string format) { }
            public void AppendFormatted(double? value, string format) { }
            public void AppendFormatted(float value, string format) { }
            public void AppendFormatted(float? value, string format) { }
            public void AppendFormatted(int value, string format) { }
            public void AppendFormatted(int? value, string format) { }
            public void AppendFormatted(long value, string format) { }
            public void AppendFormatted(long? value, string format) { }
            public void AppendFormatted(sbyte value, string format) { }
            public void AppendFormatted(sbyte? value, string format) { }
            public void AppendFormatted(short value, string format) { }
            public void AppendFormatted(short? value, string format) { }
            public void AppendFormatted(uint value, string format) { }
            public void AppendFormatted(uint? value, string format) { }
            public void AppendFormatted(ulong value, string format) { }
            public void AppendFormatted(ulong? value, string format) { }
            public void AppendFormatted(ushort value, string format) { }
            public void AppendFormatted(ushort? value, string format) { }
            public void AppendFormatted<T>(T value)
                where T :  struct, System.Enum { }
            public void AppendFormatted<T>(T? value)
                where T :  struct, System.Enum { }
            public void AppendFormatted<T>(ZeroLog.LogMessage.AppendOperation<T> operation) { }
            public void AppendLiteral(string value) { }
        }
        public readonly ref struct TraceInterpolatedStringHandler
        {
            public TraceInterpolatedStringHandler(int literalLength, int formattedCount, ZeroLog.Log log, out bool isEnabled) { }
            public void AppendFormatted(System.DateTime value) { }
            public void AppendFormatted(System.DateTime? value) { }
            public void AppendFormatted(System.DateTimeOffset value) { }
            public void AppendFormatted(System.DateTimeOffset? value) { }
            public void AppendFormatted(System.Guid value) { }
            public void AppendFormatted(System.Guid? value) { }
            public void AppendFormatted(nint value) { }
            public void AppendFormatted(System.IntPtr? value) { }
            public void AppendFormatted(System.ReadOnlySpan<byte> value) { }
            public void AppendFormatted(System.ReadOnlySpan<char> value) { }
            public void AppendFormatted(System.TimeSpan value) { }
            public void AppendFormatted(System.TimeSpan? value) { }
            public void AppendFormatted(nuint value) { }
            public void AppendFormatted(System.UIntPtr? value) { }
            public void AppendFormatted(bool value) { }
            public void AppendFormatted(bool? value) { }
            public void AppendFormatted(byte value) { }
            public void AppendFormatted(byte? value) { }
            public void AppendFormatted(char value) { }
            public void AppendFormatted(char? value) { }
            public void AppendFormatted(decimal value) { }
            public void AppendFormatted(decimal? value) { }
            public void AppendFormatted(double value) { }
            public void AppendFormatted(double? value) { }
            public void AppendFormatted(float value) { }
            public void AppendFormatted(float? value) { }
            public void AppendFormatted(int value) { }
            public void AppendFormatted(int? value) { }
            public void AppendFormatted(long value) { }
            public void AppendFormatted(long? value) { }
            public void AppendFormatted(sbyte value) { }
            public void AppendFormatted(sbyte? value) { }
            public void AppendFormatted(short value) { }
            public void AppendFormatted(short? value) { }
            public void AppendFormatted(string? value) { }
            public void AppendFormatted(uint value) { }
            public void AppendFormatted(uint? value) { }
            public void AppendFormatted(ulong value) { }
            public void AppendFormatted(ulong? value) { }
            public void AppendFormatted(ushort value) { }
            public void AppendFormatted(ushort? value) { }
            public void AppendFormatted(System.DateTime value, string format) { }
            public void AppendFormatted(System.DateTime? value, string format) { }
            public void AppendFormatted(System.DateTimeOffset value, string format) { }
            public void AppendFormatted(System.DateTimeOffset? value, string format) { }
            public void AppendFormatted(System.Guid value, string format) { }
            public void AppendFormatted(System.Guid? value, string format) { }
            public void AppendFormatted(nint value, string format) { }
            public void AppendFormatted(System.IntPtr? value, string format) { }
            public void AppendFormatted(System.TimeSpan value, string format) { }
            public void AppendFormatted(System.TimeSpan? value, string format) { }
            public void AppendFormatted(nuint value, string format) { }
            public void AppendFormatted(System.UIntPtr? value, string format) { }
            public void AppendFormatted(byte value, string format) { }
            public void AppendFormatted(byte? value, string format) { }
            public void AppendFormatted(decimal value, string format) { }
            public void AppendFormatted(decimal? value, string format) { }
            public void AppendFormatted(double value, string format) { }
            public void AppendFormatted(double? value, string format) { }
            public void AppendFormatted(float value, string format) { }
            public void AppendFormatted(float? value, string format) { }
            public void AppendFormatted(int value, string format) { }
            public void AppendFormatted(int? value, string format) { }
            public void AppendFormatted(long value, string format) { }
            public void AppendFormatted(long? value, string format) { }
            public void AppendFormatted(sbyte value, string format) { }
            public void AppendFormatted(sbyte? value, string format) { }
            public void AppendFormatted(short value, string format) { }
            public void AppendFormatted(short? value, string format) { }
            public void AppendFormatted(uint value, string format) { }
            public void AppendFormatted(uint? value, string format) { }
            public void AppendFormatted(ulong value, string format) { }
            public void AppendFormatted(ulong? value, string format) { }
            public void AppendFormatted(ushort value, string format) { }
            public void AppendFormatted(ushort? value, string format) { }
            public void AppendFormatted<T>(T value)
                where T :  struct, System.Enum { }
            public void AppendFormatted<T>(T? value)
                where T :  struct, System.Enum { }
            public void AppendFormatted<T>(ZeroLog.LogMessage.AppendOperation<T> operation) { }
            public void AppendLiteral(string value) { }
        }
        public readonly ref struct WarnInterpolatedStringHandler
        {
            public WarnInterpolatedStringHandler(int literalLength, int formattedCount, ZeroLog.Log log, out bool isEnabled) { }
            public void AppendFormatted(System.DateTime value) { }
            public void AppendFormatted(System.DateTime? value) { }
            public void AppendFormatted(System.DateTimeOffset value) { }
            public void AppendFormatted(System.DateTimeOffset? value) { }
            public void AppendFormatted(System.Guid value) { }
            public void AppendFormatted(System.Guid? value) { }
            public void AppendFormatted(nint value) { }
            public void AppendFormatted(System.IntPtr? value) { }
            public void AppendFormatted(System.ReadOnlySpan<byte> value) { }
            public void AppendFormatted(System.ReadOnlySpan<char> value) { }
            public void AppendFormatted(System.TimeSpan value) { }
            public void AppendFormatted(System.TimeSpan? value) { }
            public void AppendFormatted(nuint value) { }
            public void AppendFormatted(System.UIntPtr? value) { }
            public void AppendFormatted(bool value) { }
            public void AppendFormatted(bool? value) { }
            public void AppendFormatted(byte value) { }
            public void AppendFormatted(byte? value) { }
            public void AppendFormatted(char value) { }
            public void AppendFormatted(char? value) { }
            public void AppendFormatted(decimal value) { }
            public void AppendFormatted(decimal? value) { }
            public void AppendFormatted(double value) { }
            public void AppendFormatted(double? value) { }
            public void AppendFormatted(float value) { }
            public void AppendFormatted(float? value) { }
            public void AppendFormatted(int value) { }
            public void AppendFormatted(int? value) { }
            public void AppendFormatted(long value) { }
            public void AppendFormatted(long? value) { }
            public void AppendFormatted(sbyte value) { }
            public void AppendFormatted(sbyte? value) { }
            public void AppendFormatted(short value) { }
            public void AppendFormatted(short? value) { }
            public void AppendFormatted(string? value) { }
            public void AppendFormatted(uint value) { }
            public void AppendFormatted(uint? value) { }
            public void AppendFormatted(ulong value) { }
            public void AppendFormatted(ulong? value) { }
            public void AppendFormatted(ushort value) { }
            public void AppendFormatted(ushort? value) { }
            public void AppendFormatted(System.DateTime value, string format) { }
            public void AppendFormatted(System.DateTime? value, string format) { }
            public void AppendFormatted(System.DateTimeOffset value, string format) { }
            public void AppendFormatted(System.DateTimeOffset? value, string format) { }
            public void AppendFormatted(System.Guid value, string format) { }
            public void AppendFormatted(System.Guid? value, string format) { }
            public void AppendFormatted(nint value, string format) { }
            public void AppendFormatted(System.IntPtr? value, string format) { }
            public void AppendFormatted(System.TimeSpan value, string format) { }
            public void AppendFormatted(System.TimeSpan? value, string format) { }
            public void AppendFormatted(nuint value, string format) { }
            public void AppendFormatted(System.UIntPtr? value, string format) { }
            public void AppendFormatted(byte value, string format) { }
            public void AppendFormatted(byte? value, string format) { }
            public void AppendFormatted(decimal value, string format) { }
            public void AppendFormatted(decimal? value, string format) { }
            public void AppendFormatted(double value, string format) { }
            public void AppendFormatted(double? value, string format) { }
            public void AppendFormatted(float value, string format) { }
            public void AppendFormatted(float? value, string format) { }
            public void AppendFormatted(int value, string format) { }
            public void AppendFormatted(int? value, string format) { }
            public void AppendFormatted(long value, string format) { }
            public void AppendFormatted(long? value, string format) { }
            public void AppendFormatted(sbyte value, string format) { }
            public void AppendFormatted(sbyte? value, string format) { }
            public void AppendFormatted(short value, string format) { }
            public void AppendFormatted(short? value, string format) { }
            public void AppendFormatted(uint value, string format) { }
            public void AppendFormatted(uint? value, string format) { }
            public void AppendFormatted(ulong value, string format) { }
            public void AppendFormatted(ulong? value, string format) { }
            public void AppendFormatted(ushort value, string format) { }
            public void AppendFormatted(ushort? value, string format) { }
            public void AppendFormatted<T>(T value)
                where T :  struct, System.Enum { }
            public void AppendFormatted<T>(T? value)
                where T :  struct, System.Enum { }
            public void AppendFormatted<T>(ZeroLog.LogMessage.AppendOperation<T> operation) { }
            public void AppendLiteral(string value) { }
        }
    }
    public enum LogLevel
    {
        Trace = 0,
        Debug = 1,
        Info = 2,
        Warn = 3,
        Error = 4,
        Fatal = 5,
        None = 6,
    }
    public sealed class LogManager
    {
        public LogManager() { }
        public static ZeroLog.Log GetLogger(System.Type type) { }
        public static ZeroLog.Log GetLogger(string name) { }
        public static ZeroLog.Log GetLogger<T>() { }
        public static void RegisterAllEnumsFrom(System.Reflection.Assembly assembly) { }
        public static void RegisterEnum(System.Type enumType) { }
        public static void RegisterEnum<T>()
            where T :  struct, System.Enum { }
        public static class InternalApi
        {
            public static void OnInitialization(System.Action<ZeroLog.LogManager.InternalApi.InitializationContext> action) { }
            public struct InitializationContext { }
        }
    }
    public sealed class LogMessage
    {
        public System.Exception? Exception { get; }
        public ZeroLog.LogLevel Level { get; }
        public System.Threading.Thread? Thread { get; }
        public System.DateTime Timestamp { get; }
        public ZeroLog.LogMessage Append(System.DateTime value) { }
        public ZeroLog.LogMessage Append(System.DateTime? value) { }
        public ZeroLog.LogMessage Append(System.DateTimeOffset value) { }
        public ZeroLog.LogMessage Append(System.DateTimeOffset? value) { }
        public ZeroLog.LogMessage Append(System.Guid value) { }
        public ZeroLog.LogMessage Append(System.Guid? value) { }
        public ZeroLog.LogMessage Append(nint value) { }
        public ZeroLog.LogMessage Append(System.IntPtr? value) { }
        public ZeroLog.LogMessage Append(System.ReadOnlySpan<byte> value) { }
        public ZeroLog.LogMessage Append(System.ReadOnlySpan<char> value) { }
        public ZeroLog.LogMessage Append(System.TimeSpan value) { }
        public ZeroLog.LogMessage Append(System.TimeSpan? value) { }
        public ZeroLog.LogMessage Append(nuint value) { }
        public ZeroLog.LogMessage Append(System.UIntPtr? value) { }
        public ZeroLog.LogMessage Append(ZeroLog.LogMessage.AppendInterpolatedStringHandler value) { }
        public ZeroLog.LogMessage Append(bool value) { }
        public ZeroLog.LogMessage Append(bool? value) { }
        public ZeroLog.LogMessage Append(byte value) { }
        public ZeroLog.LogMessage Append(byte? value) { }
        public ZeroLog.LogMessage Append(char value) { }
        public ZeroLog.LogMessage Append(char? value) { }
        public ZeroLog.LogMessage Append(decimal value) { }
        public ZeroLog.LogMessage Append(decimal? value) { }
        public ZeroLog.LogMessage Append(double value) { }
        public ZeroLog.LogMessage Append(double? value) { }
        public ZeroLog.LogMessage Append(float value) { }
        public ZeroLog.LogMessage Append(float? value) { }
        public ZeroLog.LogMessage Append(int value) { }
        public ZeroLog.LogMessage Append(int? value) { }
        public ZeroLog.LogMessage Append(long value) { }
        public ZeroLog.LogMessage Append(long? value) { }
        public ZeroLog.LogMessage Append(sbyte value) { }
        public ZeroLog.LogMessage Append(sbyte? value) { }
        public ZeroLog.LogMessage Append(short value) { }
        public ZeroLog.LogMessage Append(short? value) { }
        public ZeroLog.LogMessage Append(string? value) { }
        public ZeroLog.LogMessage Append(uint value) { }
        public ZeroLog.LogMessage Append(uint? value) { }
        public ZeroLog.LogMessage Append(ulong value) { }
        public ZeroLog.LogMessage Append(ulong? value) { }
        public ZeroLog.LogMessage Append(ushort value) { }
        public ZeroLog.LogMessage Append(ushort? value) { }
        public ZeroLog.LogMessage Append(System.DateTime value, string format) { }
        public ZeroLog.LogMessage Append(System.DateTime? value, string format) { }
        public ZeroLog.LogMessage Append(System.DateTimeOffset value, string format) { }
        public ZeroLog.LogMessage Append(System.DateTimeOffset? value, string format) { }
        public ZeroLog.LogMessage Append(System.Guid value, string format) { }
        public ZeroLog.LogMessage Append(System.Guid? value, string format) { }
        public ZeroLog.LogMessage Append(nint value, string format) { }
        public ZeroLog.LogMessage Append(System.IntPtr? value, string format) { }
        public ZeroLog.LogMessage Append(System.TimeSpan value, string format) { }
        public ZeroLog.LogMessage Append(System.TimeSpan? value, string format) { }
        public ZeroLog.LogMessage Append(nuint value, string format) { }
        public ZeroLog.LogMessage Append(System.UIntPtr? value, string format) { }
        public ZeroLog.LogMessage Append(byte value, string format) { }
        public ZeroLog.LogMessage Append(byte? value, string format) { }
        public ZeroLog.LogMessage Append(decimal value, string format) { }
        public ZeroLog.LogMessage Append(decimal? value, string format) { }
        public ZeroLog.LogMessage Append(double value, string format) { }
        public ZeroLog.LogMessage Append(double? value, string format) { }
        public ZeroLog.LogMessage Append(float value, string format) { }
        public ZeroLog.LogMessage Append(float? value, string format) { }
        public ZeroLog.LogMessage Append(int value, string format) { }
        public ZeroLog.LogMessage Append(int? value, string format) { }
        public ZeroLog.LogMessage Append(long value, string format) { }
        public ZeroLog.LogMessage Append(long? value, string format) { }
        public ZeroLog.LogMessage Append(sbyte value, string format) { }
        public ZeroLog.LogMessage Append(sbyte? value, string format) { }
        public ZeroLog.LogMessage Append(short value, string format) { }
        public ZeroLog.LogMessage Append(short? value, string format) { }
        public ZeroLog.LogMessage Append(uint value, string format) { }
        public ZeroLog.LogMessage Append(uint? value, string format) { }
        public ZeroLog.LogMessage Append(ulong value, string format) { }
        public ZeroLog.LogMessage Append(ulong? value, string format) { }
        public ZeroLog.LogMessage Append(ushort value, string format) { }
        public ZeroLog.LogMessage Append(ushort? value, string format) { }
        public ZeroLog.LogMessage AppendEnum<T>(T value)
            where T :  struct, System.Enum { }
        public ZeroLog.LogMessage AppendEnum<T>(T? value)
            where T :  struct, System.Enum { }
        public ZeroLog.LogMessage AppendKeyValue(string key, System.DateTime value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, System.DateTime? value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, System.DateTimeOffset value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, System.DateTimeOffset? value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, System.Guid value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, System.Guid? value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, nint value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, System.IntPtr? value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, System.ReadOnlySpan<byte> value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, System.ReadOnlySpan<char> value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, System.TimeSpan value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, System.TimeSpan? value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, nuint value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, System.UIntPtr? value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, bool value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, bool? value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, byte value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, byte? value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, char value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, char? value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, decimal value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, decimal? value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, double value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, double? value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, float value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, float? value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, int value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, int? value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, long value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, long? value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, sbyte value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, sbyte? value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, short value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, short? value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, string? value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, uint value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, uint? value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, ulong value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, ulong? value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, ushort value) { }
        public ZeroLog.LogMessage AppendKeyValue(string key, ushort? value) { }
        public ZeroLog.LogMessage AppendKeyValue<T>(string key, T value)
            where T :  struct, System.Enum { }
        public ZeroLog.LogMessage AppendKeyValue<T>(string key, T? value)
            where T :  struct, System.Enum { }
        public ZeroLog.LogMessage AppendUnmanaged<T>(T value, string? format = null)
            where T :  unmanaged { }
        public ZeroLog.LogMessage AppendUnmanaged<T>(ref T value, string? format = null)
            where T :  unmanaged { }
        public ZeroLog.LogMessage AppendUnmanaged<T>(T? value, string? format = null)
            where T :  unmanaged { }
        public ZeroLog.LogMessage AppendUnmanaged<T>(ref T? value, string? format = null)
            where T :  unmanaged { }
        public void Log() { }
        public override string ToString() { }
        public ZeroLog.LogMessage WithException(System.Exception? exception) { }
        public readonly ref struct AppendInterpolatedStringHandler
        {
            public AppendInterpolatedStringHandler(int literalLength, int formattedCount, ZeroLog.LogMessage message) { }
            public void AppendFormatted(System.DateTime value) { }
            public void AppendFormatted(System.DateTime? value) { }
            public void AppendFormatted(System.DateTimeOffset value) { }
            public void AppendFormatted(System.DateTimeOffset? value) { }
            public void AppendFormatted(System.Guid value) { }
            public void AppendFormatted(System.Guid? value) { }
            public void AppendFormatted(nint value) { }
            public void AppendFormatted(System.IntPtr? value) { }
            public void AppendFormatted(System.ReadOnlySpan<byte> value) { }
            public void AppendFormatted(System.ReadOnlySpan<char> value) { }
            public void AppendFormatted(System.TimeSpan value) { }
            public void AppendFormatted(System.TimeSpan? value) { }
            public void AppendFormatted(nuint value) { }
            public void AppendFormatted(System.UIntPtr? value) { }
            public void AppendFormatted(bool value) { }
            public void AppendFormatted(bool? value) { }
            public void AppendFormatted(byte value) { }
            public void AppendFormatted(byte? value) { }
            public void AppendFormatted(char value) { }
            public void AppendFormatted(char? value) { }
            public void AppendFormatted(decimal value) { }
            public void AppendFormatted(decimal? value) { }
            public void AppendFormatted(double value) { }
            public void AppendFormatted(double? value) { }
            public void AppendFormatted(float value) { }
            public void AppendFormatted(float? value) { }
            public void AppendFormatted(int value) { }
            public void AppendFormatted(int? value) { }
            public void AppendFormatted(long value) { }
            public void AppendFormatted(long? value) { }
            public void AppendFormatted(sbyte value) { }
            public void AppendFormatted(sbyte? value) { }
            public void AppendFormatted(short value) { }
            public void AppendFormatted(short? value) { }
            public void AppendFormatted(string? value) { }
            public void AppendFormatted(uint value) { }
            public void AppendFormatted(uint? value) { }
            public void AppendFormatted(ulong value) { }
            public void AppendFormatted(ulong? value) { }
            public void AppendFormatted(ushort value) { }
            public void AppendFormatted(ushort? value) { }
            public void AppendFormatted(System.DateTime value, string format) { }
            public void AppendFormatted(System.DateTime? value, string format) { }
            public void AppendFormatted(System.DateTimeOffset value, string format) { }
            public void AppendFormatted(System.DateTimeOffset? value, string format) { }
            public void AppendFormatted(System.Guid value, string format) { }
            public void AppendFormatted(System.Guid? value, string format) { }
            public void AppendFormatted(nint value, string format) { }
            public void AppendFormatted(System.IntPtr? value, string format) { }
            public void AppendFormatted(System.TimeSpan value, string format) { }
            public void AppendFormatted(System.TimeSpan? value, string format) { }
            public void AppendFormatted(nuint value, string format) { }
            public void AppendFormatted(System.UIntPtr? value, string format) { }
            public void AppendFormatted(byte value, string format) { }
            public void AppendFormatted(byte? value, string format) { }
            public void AppendFormatted(decimal value, string format) { }
            public void AppendFormatted(decimal? value, string format) { }
            public void AppendFormatted(double value, string format) { }
            public void AppendFormatted(double? value, string format) { }
            public void AppendFormatted(float value, string format) { }
            public void AppendFormatted(float? value, string format) { }
            public void AppendFormatted(int value, string format) { }
            public void AppendFormatted(int? value, string format) { }
            public void AppendFormatted(long value, string format) { }
            public void AppendFormatted(long? value, string format) { }
            public void AppendFormatted(sbyte value, string format) { }
            public void AppendFormatted(sbyte? value, string format) { }
            public void AppendFormatted(short value, string format) { }
            public void AppendFormatted(short? value, string format) { }
            public void AppendFormatted(uint value, string format) { }
            public void AppendFormatted(uint? value, string format) { }
            public void AppendFormatted(ulong value, string format) { }
            public void AppendFormatted(ulong? value, string format) { }
            public void AppendFormatted(ushort value, string format) { }
            public void AppendFormatted(ushort? value, string format) { }
            public void AppendFormatted<T>(T value)
                where T :  struct, System.Enum { }
            public void AppendFormatted<T>(T? value)
                where T :  struct, System.Enum { }
            public void AppendFormatted<T>(ZeroLog.LogMessage.AppendOperation<T> operation) { }
            public void AppendLiteral(string value) { }
        }
        public readonly struct AppendOperation<T>
        {
            public AppendOperation(T? value, System.Action<ZeroLog.LogMessage, T?> appendAction) { }
            public System.Action<ZeroLog.LogMessage, T?>? AppendAction { get; }
            public T Value { get; }
            public override string ToString() { }
        }
        public static class InternalApi
        {
            public abstract class Chain
            {
                public const int LatestVersion = 1;
                protected Chain(int version) { }
                public int Version { get; }
                protected abstract void Execute(ref ZeroLog.LogMessage.InternalApi.Chain.ChainExecutionContext context);
                public void Initialize() { }
                public static void AppendChain(ZeroLog.LogMessage message, ZeroLog.LogMessage.InternalApi.Chain chain) { }
                public static void AppendEnumValue<T>(ZeroLog.LogMessage message, T value)
                    where T :  struct, System.Enum { }
                public static void AppendEnumValue<T>(ZeroLog.LogMessage message, T? value)
                    where T :  struct, System.Enum { }
                public static void AppendValue(ZeroLog.LogMessage message, string? value) { }
                public static void AppendValue<T>(ZeroLog.LogMessage message, T value)
                    where T :  unmanaged { }
                public static void AppendValue<T>(ZeroLog.LogMessage message, T? value)
                    where T :  unmanaged { }
                public ref struct ChainExecutionContext
                {
                    public void ConsumeEnum() { }
                    public void ConsumeFormatString() { }
                    public void ConsumeKeyString() { }
                    public void ConsumeNullableEnum() { }
                    public void ConsumeNullableValueType<T>()
                        where T :  unmanaged { }
                    public void ConsumeString() { }
                    public void ConsumeValueType<T>()
                        where T :  unmanaged { }
                    public void SetFormatString(string? format) { }
                    public void SetKeyString(string? key) { }
                    public void WriteString(string? value) { }
                }
            }
        }
    }
}