
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using NUnit.Framework;
using Shouldly;
using ZeroLog.Configuration;
using ZeroLog.Tests.Support;

namespace ZeroLog.Tests;

partial class LogTests
{
    [Test]
    public void should_not_log_above_level_Trace()
    {
        _log.UpdateConfiguration(_provider, ResolvedLoggerConfiguration.SingleAppender(LogLevel.Trace + 1));
        _log.Trace("Foo");
        _provider.ShouldNotBeLogged();
    }

    [Test]
    public void should_not_log_above_level_Trace_interpolated()
    {
        _log.UpdateConfiguration(_provider, ResolvedLoggerConfiguration.SingleAppender(LogLevel.Trace + 1));
        _log.Trace($"Foo {42}");
        _provider.ShouldNotBeLogged();
    }

    [Test]
    public void should_log_with_append_Trace()
    {
        _log.Trace().Append("Foo").Log();

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe("Foo");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_String_Trace()
    {
        _log.Trace("foo");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe("foo");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_Exception_Trace()
    {
        var exception = new InvalidOperationException();
        _log.Trace("Foo", exception);

        var message = _provider.GetSubmittedMessage();
        message.ToString().ShouldBe("Foo");
        message.Exception.ShouldBeSameAs(exception);
    }

    [Test]
    public void should_log_interpolated_String_Trace()
    {
        _log.Trace($"foo {NoInline("bar")} baz {NoInline("foobar")}");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe("foo bar baz foobar");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_interpolated_String_Span_Trace()
    {
        _log.Trace($"foo {"bar".AsSpan()} baz {"foobar".AsSpan()}");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe("foo bar baz foobar");
        message.Exception.ShouldBeNull();
    }

    [Test]
    [SuppressMessage("ReSharper", "StringLiteralAsInterpolationArgument")]
    public void should_log_interpolated_Utf8_String_Span_Trace()
    {
        _log.Trace($"foo {"bar"u8} baz {"foobar"u8}");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe("foo bar baz foobar");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_interpolated_Exception_Trace()
    {
        var exception = new InvalidOperationException();
        _log.Trace($"Foo {42}", exception);

        var message = _provider.GetSubmittedMessage();
        message.ToString().ShouldBe("Foo 42");
        message.Exception.ShouldBeSameAs(exception);
    }

    [Test]
    public void should_not_allocate_String_Trace()
    {
        GcTester.ShouldNotAllocate(() => _log.Trace("Foo"));
    }

    [Test]
    public void should_not_allocate_interpolated_String_Trace()
    {
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {NoInline("bar")} baz {NoInline("foobar")}"));
    }

    [Test]
    public void should_log_Boolean_Trace()
    {
        _log.Trace($"foo {GetExampleValue<bool>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<bool>()} bar"));
    }

    [Test]
    public void should_log_Boolean_Trace_nullable()
    {
        _log.Trace($"foo {(bool?)GetExampleValue<bool>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<bool>()} bar"));
    }

    [Test]
    public void should_not_allocate_Boolean_Trace()
    {
        var testValue = GetExampleValue<bool>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Byte_Trace()
    {
        _log.Trace($"foo {GetExampleValue<byte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<byte>()} bar"));
    }

    [Test]
    public void should_log_Byte_Trace_nullable()
    {
        _log.Trace($"foo {(byte?)GetExampleValue<byte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<byte>()} bar"));
    }

    [Test]
    public void should_log_Byte_Trace_formatted()
    {
        _log.Trace($"foo {GetExampleValue<byte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<byte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Byte_Trace_nullable_formatted()
    {
        _log.Trace($"foo {(byte?)GetExampleValue<byte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<byte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Byte_Trace()
    {
        var testValue = GetExampleValue<byte>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_SByte_Trace()
    {
        _log.Trace($"foo {GetExampleValue<sbyte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<sbyte>()} bar"));
    }

    [Test]
    public void should_log_SByte_Trace_nullable()
    {
        _log.Trace($"foo {(sbyte?)GetExampleValue<sbyte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<sbyte>()} bar"));
    }

    [Test]
    public void should_log_SByte_Trace_formatted()
    {
        _log.Trace($"foo {GetExampleValue<sbyte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<sbyte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_SByte_Trace_nullable_formatted()
    {
        _log.Trace($"foo {(sbyte?)GetExampleValue<sbyte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<sbyte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_SByte_Trace()
    {
        var testValue = GetExampleValue<sbyte>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Char_Trace()
    {
        _log.Trace($"foo {GetExampleValue<char>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<char>()} bar"));
    }

    [Test]
    public void should_log_Char_Trace_nullable()
    {
        _log.Trace($"foo {(char?)GetExampleValue<char>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<char>()} bar"));
    }

    [Test]
    public void should_not_allocate_Char_Trace()
    {
        var testValue = GetExampleValue<char>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Int16_Trace()
    {
        _log.Trace($"foo {GetExampleValue<short>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<short>()} bar"));
    }

    [Test]
    public void should_log_Int16_Trace_nullable()
    {
        _log.Trace($"foo {(short?)GetExampleValue<short>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<short>()} bar"));
    }

    [Test]
    public void should_log_Int16_Trace_formatted()
    {
        _log.Trace($"foo {GetExampleValue<short>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<short>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Int16_Trace_nullable_formatted()
    {
        _log.Trace($"foo {(short?)GetExampleValue<short>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<short>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Int16_Trace()
    {
        var testValue = GetExampleValue<short>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UInt16_Trace()
    {
        _log.Trace($"foo {GetExampleValue<ushort>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ushort>()} bar"));
    }

    [Test]
    public void should_log_UInt16_Trace_nullable()
    {
        _log.Trace($"foo {(ushort?)GetExampleValue<ushort>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ushort>()} bar"));
    }

    [Test]
    public void should_log_UInt16_Trace_formatted()
    {
        _log.Trace($"foo {GetExampleValue<ushort>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<ushort>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UInt16_Trace_nullable_formatted()
    {
        _log.Trace($"foo {(ushort?)GetExampleValue<ushort>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<ushort>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UInt16_Trace()
    {
        var testValue = GetExampleValue<ushort>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Int32_Trace()
    {
        _log.Trace($"foo {GetExampleValue<int>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<int>()} bar"));
    }

    [Test]
    public void should_log_Int32_Trace_nullable()
    {
        _log.Trace($"foo {(int?)GetExampleValue<int>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<int>()} bar"));
    }

    [Test]
    public void should_log_Int32_Trace_formatted()
    {
        _log.Trace($"foo {GetExampleValue<int>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<int>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Int32_Trace_nullable_formatted()
    {
        _log.Trace($"foo {(int?)GetExampleValue<int>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<int>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Int32_Trace()
    {
        var testValue = GetExampleValue<int>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UInt32_Trace()
    {
        _log.Trace($"foo {GetExampleValue<uint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<uint>()} bar"));
    }

    [Test]
    public void should_log_UInt32_Trace_nullable()
    {
        _log.Trace($"foo {(uint?)GetExampleValue<uint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<uint>()} bar"));
    }

    [Test]
    public void should_log_UInt32_Trace_formatted()
    {
        _log.Trace($"foo {GetExampleValue<uint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<uint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UInt32_Trace_nullable_formatted()
    {
        _log.Trace($"foo {(uint?)GetExampleValue<uint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<uint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UInt32_Trace()
    {
        var testValue = GetExampleValue<uint>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Int64_Trace()
    {
        _log.Trace($"foo {GetExampleValue<long>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<long>()} bar"));
    }

    [Test]
    public void should_log_Int64_Trace_nullable()
    {
        _log.Trace($"foo {(long?)GetExampleValue<long>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<long>()} bar"));
    }

    [Test]
    public void should_log_Int64_Trace_formatted()
    {
        _log.Trace($"foo {GetExampleValue<long>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<long>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Int64_Trace_nullable_formatted()
    {
        _log.Trace($"foo {(long?)GetExampleValue<long>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<long>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Int64_Trace()
    {
        var testValue = GetExampleValue<long>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UInt64_Trace()
    {
        _log.Trace($"foo {GetExampleValue<ulong>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ulong>()} bar"));
    }

    [Test]
    public void should_log_UInt64_Trace_nullable()
    {
        _log.Trace($"foo {(ulong?)GetExampleValue<ulong>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ulong>()} bar"));
    }

    [Test]
    public void should_log_UInt64_Trace_formatted()
    {
        _log.Trace($"foo {GetExampleValue<ulong>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<ulong>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UInt64_Trace_nullable_formatted()
    {
        _log.Trace($"foo {(ulong?)GetExampleValue<ulong>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<ulong>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UInt64_Trace()
    {
        var testValue = GetExampleValue<ulong>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_IntPtr_Trace()
    {
        _log.Trace($"foo {GetExampleValue<nint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nint>()} bar"));
    }

    [Test]
    public void should_log_IntPtr_Trace_nullable()
    {
        _log.Trace($"foo {(nint?)GetExampleValue<nint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nint>()} bar"));
    }

    [Test]
    public void should_log_IntPtr_Trace_formatted()
    {
        _log.Trace($"foo {GetExampleValue<nint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<nint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_IntPtr_Trace_nullable_formatted()
    {
        _log.Trace($"foo {(nint?)GetExampleValue<nint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<nint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_IntPtr_Trace()
    {
        var testValue = GetExampleValue<nint>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UIntPtr_Trace()
    {
        _log.Trace($"foo {GetExampleValue<nuint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nuint>()} bar"));
    }

    [Test]
    public void should_log_UIntPtr_Trace_nullable()
    {
        _log.Trace($"foo {(nuint?)GetExampleValue<nuint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nuint>()} bar"));
    }

    [Test]
    public void should_log_UIntPtr_Trace_formatted()
    {
        _log.Trace($"foo {GetExampleValue<nuint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<nuint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UIntPtr_Trace_nullable_formatted()
    {
        _log.Trace($"foo {(nuint?)GetExampleValue<nuint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<nuint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UIntPtr_Trace()
    {
        var testValue = GetExampleValue<nuint>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Single_Trace()
    {
        _log.Trace($"foo {GetExampleValue<float>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<float>()} bar"));
    }

    [Test]
    public void should_log_Single_Trace_nullable()
    {
        _log.Trace($"foo {(float?)GetExampleValue<float>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<float>()} bar"));
    }

    [Test]
    public void should_log_Single_Trace_formatted()
    {
        _log.Trace($"foo {GetExampleValue<float>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<float>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Single_Trace_nullable_formatted()
    {
        _log.Trace($"foo {(float?)GetExampleValue<float>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<float>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Single_Trace()
    {
        var testValue = GetExampleValue<float>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Double_Trace()
    {
        _log.Trace($"foo {GetExampleValue<double>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<double>()} bar"));
    }

    [Test]
    public void should_log_Double_Trace_nullable()
    {
        _log.Trace($"foo {(double?)GetExampleValue<double>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<double>()} bar"));
    }

    [Test]
    public void should_log_Double_Trace_formatted()
    {
        _log.Trace($"foo {GetExampleValue<double>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<double>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Double_Trace_nullable_formatted()
    {
        _log.Trace($"foo {(double?)GetExampleValue<double>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<double>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Double_Trace()
    {
        var testValue = GetExampleValue<double>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Decimal_Trace()
    {
        _log.Trace($"foo {GetExampleValue<decimal>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<decimal>()} bar"));
    }

    [Test]
    public void should_log_Decimal_Trace_nullable()
    {
        _log.Trace($"foo {(decimal?)GetExampleValue<decimal>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<decimal>()} bar"));
    }

    [Test]
    public void should_log_Decimal_Trace_formatted()
    {
        _log.Trace($"foo {GetExampleValue<decimal>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<decimal>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Decimal_Trace_nullable_formatted()
    {
        _log.Trace($"foo {(decimal?)GetExampleValue<decimal>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<decimal>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Decimal_Trace()
    {
        var testValue = GetExampleValue<decimal>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Guid_Trace()
    {
        _log.Trace($"foo {GetExampleValue<Guid>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<Guid>()} bar"));
    }

    [Test]
    public void should_log_Guid_Trace_nullable()
    {
        _log.Trace($"foo {(Guid?)GetExampleValue<Guid>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<Guid>()} bar"));
    }

    [Test]
    public void should_log_Guid_Trace_formatted()
    {
        _log.Trace($"foo {GetExampleValue<Guid>():B} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<Guid>().ToString("B", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Guid_Trace_nullable_formatted()
    {
        _log.Trace($"foo {(Guid?)GetExampleValue<Guid>():B} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<Guid>().ToString("B", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Guid_Trace()
    {
        var testValue = GetExampleValue<Guid>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_DateTime_Trace()
    {
        _log.Trace($"foo {GetExampleValue<DateTime>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTime>()} bar"));
    }

    [Test]
    public void should_log_DateTime_Trace_nullable()
    {
        _log.Trace($"foo {(DateTime?)GetExampleValue<DateTime>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTime>()} bar"));
    }

    [Test]
    public void should_log_DateTime_Trace_formatted()
    {
        _log.Trace($"foo {GetExampleValue<DateTime>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTime>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_DateTime_Trace_nullable_formatted()
    {
        _log.Trace($"foo {(DateTime?)GetExampleValue<DateTime>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTime>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_DateTime_Trace()
    {
        var testValue = GetExampleValue<DateTime>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_TimeSpan_Trace()
    {
        _log.Trace($"foo {GetExampleValue<TimeSpan>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeSpan>()} bar"));
    }

    [Test]
    public void should_log_TimeSpan_Trace_nullable()
    {
        _log.Trace($"foo {(TimeSpan?)GetExampleValue<TimeSpan>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeSpan>()} bar"));
    }

    [Test]
    public void should_log_TimeSpan_Trace_formatted()
    {
        _log.Trace($"foo {GetExampleValue<TimeSpan>():g} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeSpan>().ToString("g", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_TimeSpan_Trace_nullable_formatted()
    {
        _log.Trace($"foo {(TimeSpan?)GetExampleValue<TimeSpan>():g} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeSpan>().ToString("g", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_TimeSpan_Trace()
    {
        var testValue = GetExampleValue<TimeSpan>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_DateOnly_Trace()
    {
        _log.Trace($"foo {GetExampleValue<DateOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateOnly>()} bar"));
    }

    [Test]
    public void should_log_DateOnly_Trace_nullable()
    {
        _log.Trace($"foo {(DateOnly?)GetExampleValue<DateOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateOnly>()} bar"));
    }

    [Test]
    public void should_log_DateOnly_Trace_formatted()
    {
        _log.Trace($"foo {GetExampleValue<DateOnly>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateOnly>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_DateOnly_Trace_nullable_formatted()
    {
        _log.Trace($"foo {(DateOnly?)GetExampleValue<DateOnly>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateOnly>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_DateOnly_Trace()
    {
        var testValue = GetExampleValue<DateOnly>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_TimeOnly_Trace()
    {
        _log.Trace($"foo {GetExampleValue<TimeOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeOnly>()} bar"));
    }

    [Test]
    public void should_log_TimeOnly_Trace_nullable()
    {
        _log.Trace($"foo {(TimeOnly?)GetExampleValue<TimeOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeOnly>()} bar"));
    }

    [Test]
    public void should_log_TimeOnly_Trace_formatted()
    {
        _log.Trace($"foo {GetExampleValue<TimeOnly>():t} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeOnly>().ToString("t", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_TimeOnly_Trace_nullable_formatted()
    {
        _log.Trace($"foo {(TimeOnly?)GetExampleValue<TimeOnly>():t} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeOnly>().ToString("t", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_TimeOnly_Trace()
    {
        var testValue = GetExampleValue<TimeOnly>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_DateTimeOffset_Trace()
    {
        _log.Trace($"foo {GetExampleValue<DateTimeOffset>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTimeOffset>()} bar"));
    }

    [Test]
    public void should_log_DateTimeOffset_Trace_nullable()
    {
        _log.Trace($"foo {(DateTimeOffset?)GetExampleValue<DateTimeOffset>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTimeOffset>()} bar"));
    }

    [Test]
    public void should_log_DateTimeOffset_Trace_formatted()
    {
        _log.Trace($"foo {GetExampleValue<DateTimeOffset>():o} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTimeOffset>().ToString("o", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_DateTimeOffset_Trace_nullable_formatted()
    {
        _log.Trace($"foo {(DateTimeOffset?)GetExampleValue<DateTimeOffset>():o} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTimeOffset>().ToString("o", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_DateTimeOffset_Trace()
    {
        var testValue = GetExampleValue<DateTimeOffset>();
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Enum_Trace()
    {
        _log.Trace($"foo {DayOfWeek.Friday} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe("foo Friday bar");
    }

    [Test]
    public void should_log_Enum_Trace_nullable()
    {
        _log.Trace($"foo {(DayOfWeek?)DayOfWeek.Friday} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe("foo Friday bar");
    }

    [Test]
    public void should_not_allocate_Enum_Trace()
    {
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {DayOfWeek.Friday} bar"));
    }

    [Test]
    public void should_log_indirect_Trace()
    {
        _log.Trace($"foo {new LogMessage.AppendOperation<int>(40, static (msg, i) => msg.Append(i + 2))} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Trace);
        message.ToString().ShouldBe("foo 42 bar");
    }

    [Test]
    public void should_not_allocate_indirect_Trace()
    {
        GcTester.ShouldNotAllocate(() => _log.Trace($"foo {new LogMessage.AppendOperation<int>(40, static (msg, i) => msg.Append(i + 2))} bar"));
    }

    [Test]
    public void should_not_log_above_level_Debug()
    {
        _log.UpdateConfiguration(_provider, ResolvedLoggerConfiguration.SingleAppender(LogLevel.Debug + 1));
        _log.Debug("Foo");
        _provider.ShouldNotBeLogged();
    }

    [Test]
    public void should_not_log_above_level_Debug_interpolated()
    {
        _log.UpdateConfiguration(_provider, ResolvedLoggerConfiguration.SingleAppender(LogLevel.Debug + 1));
        _log.Debug($"Foo {42}");
        _provider.ShouldNotBeLogged();
    }

    [Test]
    public void should_log_with_append_Debug()
    {
        _log.Debug().Append("Foo").Log();

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe("Foo");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_String_Debug()
    {
        _log.Debug("foo");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe("foo");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_Exception_Debug()
    {
        var exception = new InvalidOperationException();
        _log.Debug("Foo", exception);

        var message = _provider.GetSubmittedMessage();
        message.ToString().ShouldBe("Foo");
        message.Exception.ShouldBeSameAs(exception);
    }

    [Test]
    public void should_log_interpolated_String_Debug()
    {
        _log.Debug($"foo {NoInline("bar")} baz {NoInline("foobar")}");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe("foo bar baz foobar");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_interpolated_String_Span_Debug()
    {
        _log.Debug($"foo {"bar".AsSpan()} baz {"foobar".AsSpan()}");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe("foo bar baz foobar");
        message.Exception.ShouldBeNull();
    }

    [Test]
    [SuppressMessage("ReSharper", "StringLiteralAsInterpolationArgument")]
    public void should_log_interpolated_Utf8_String_Span_Debug()
    {
        _log.Debug($"foo {"bar"u8} baz {"foobar"u8}");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe("foo bar baz foobar");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_interpolated_Exception_Debug()
    {
        var exception = new InvalidOperationException();
        _log.Debug($"Foo {42}", exception);

        var message = _provider.GetSubmittedMessage();
        message.ToString().ShouldBe("Foo 42");
        message.Exception.ShouldBeSameAs(exception);
    }

    [Test]
    public void should_not_allocate_String_Debug()
    {
        GcTester.ShouldNotAllocate(() => _log.Debug("Foo"));
    }

    [Test]
    public void should_not_allocate_interpolated_String_Debug()
    {
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {NoInline("bar")} baz {NoInline("foobar")}"));
    }

    [Test]
    public void should_log_Boolean_Debug()
    {
        _log.Debug($"foo {GetExampleValue<bool>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<bool>()} bar"));
    }

    [Test]
    public void should_log_Boolean_Debug_nullable()
    {
        _log.Debug($"foo {(bool?)GetExampleValue<bool>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<bool>()} bar"));
    }

    [Test]
    public void should_not_allocate_Boolean_Debug()
    {
        var testValue = GetExampleValue<bool>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Byte_Debug()
    {
        _log.Debug($"foo {GetExampleValue<byte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<byte>()} bar"));
    }

    [Test]
    public void should_log_Byte_Debug_nullable()
    {
        _log.Debug($"foo {(byte?)GetExampleValue<byte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<byte>()} bar"));
    }

    [Test]
    public void should_log_Byte_Debug_formatted()
    {
        _log.Debug($"foo {GetExampleValue<byte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<byte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Byte_Debug_nullable_formatted()
    {
        _log.Debug($"foo {(byte?)GetExampleValue<byte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<byte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Byte_Debug()
    {
        var testValue = GetExampleValue<byte>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_SByte_Debug()
    {
        _log.Debug($"foo {GetExampleValue<sbyte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<sbyte>()} bar"));
    }

    [Test]
    public void should_log_SByte_Debug_nullable()
    {
        _log.Debug($"foo {(sbyte?)GetExampleValue<sbyte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<sbyte>()} bar"));
    }

    [Test]
    public void should_log_SByte_Debug_formatted()
    {
        _log.Debug($"foo {GetExampleValue<sbyte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<sbyte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_SByte_Debug_nullable_formatted()
    {
        _log.Debug($"foo {(sbyte?)GetExampleValue<sbyte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<sbyte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_SByte_Debug()
    {
        var testValue = GetExampleValue<sbyte>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Char_Debug()
    {
        _log.Debug($"foo {GetExampleValue<char>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<char>()} bar"));
    }

    [Test]
    public void should_log_Char_Debug_nullable()
    {
        _log.Debug($"foo {(char?)GetExampleValue<char>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<char>()} bar"));
    }

    [Test]
    public void should_not_allocate_Char_Debug()
    {
        var testValue = GetExampleValue<char>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Int16_Debug()
    {
        _log.Debug($"foo {GetExampleValue<short>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<short>()} bar"));
    }

    [Test]
    public void should_log_Int16_Debug_nullable()
    {
        _log.Debug($"foo {(short?)GetExampleValue<short>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<short>()} bar"));
    }

    [Test]
    public void should_log_Int16_Debug_formatted()
    {
        _log.Debug($"foo {GetExampleValue<short>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<short>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Int16_Debug_nullable_formatted()
    {
        _log.Debug($"foo {(short?)GetExampleValue<short>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<short>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Int16_Debug()
    {
        var testValue = GetExampleValue<short>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UInt16_Debug()
    {
        _log.Debug($"foo {GetExampleValue<ushort>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ushort>()} bar"));
    }

    [Test]
    public void should_log_UInt16_Debug_nullable()
    {
        _log.Debug($"foo {(ushort?)GetExampleValue<ushort>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ushort>()} bar"));
    }

    [Test]
    public void should_log_UInt16_Debug_formatted()
    {
        _log.Debug($"foo {GetExampleValue<ushort>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<ushort>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UInt16_Debug_nullable_formatted()
    {
        _log.Debug($"foo {(ushort?)GetExampleValue<ushort>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<ushort>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UInt16_Debug()
    {
        var testValue = GetExampleValue<ushort>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Int32_Debug()
    {
        _log.Debug($"foo {GetExampleValue<int>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<int>()} bar"));
    }

    [Test]
    public void should_log_Int32_Debug_nullable()
    {
        _log.Debug($"foo {(int?)GetExampleValue<int>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<int>()} bar"));
    }

    [Test]
    public void should_log_Int32_Debug_formatted()
    {
        _log.Debug($"foo {GetExampleValue<int>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<int>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Int32_Debug_nullable_formatted()
    {
        _log.Debug($"foo {(int?)GetExampleValue<int>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<int>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Int32_Debug()
    {
        var testValue = GetExampleValue<int>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UInt32_Debug()
    {
        _log.Debug($"foo {GetExampleValue<uint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<uint>()} bar"));
    }

    [Test]
    public void should_log_UInt32_Debug_nullable()
    {
        _log.Debug($"foo {(uint?)GetExampleValue<uint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<uint>()} bar"));
    }

    [Test]
    public void should_log_UInt32_Debug_formatted()
    {
        _log.Debug($"foo {GetExampleValue<uint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<uint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UInt32_Debug_nullable_formatted()
    {
        _log.Debug($"foo {(uint?)GetExampleValue<uint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<uint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UInt32_Debug()
    {
        var testValue = GetExampleValue<uint>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Int64_Debug()
    {
        _log.Debug($"foo {GetExampleValue<long>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<long>()} bar"));
    }

    [Test]
    public void should_log_Int64_Debug_nullable()
    {
        _log.Debug($"foo {(long?)GetExampleValue<long>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<long>()} bar"));
    }

    [Test]
    public void should_log_Int64_Debug_formatted()
    {
        _log.Debug($"foo {GetExampleValue<long>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<long>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Int64_Debug_nullable_formatted()
    {
        _log.Debug($"foo {(long?)GetExampleValue<long>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<long>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Int64_Debug()
    {
        var testValue = GetExampleValue<long>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UInt64_Debug()
    {
        _log.Debug($"foo {GetExampleValue<ulong>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ulong>()} bar"));
    }

    [Test]
    public void should_log_UInt64_Debug_nullable()
    {
        _log.Debug($"foo {(ulong?)GetExampleValue<ulong>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ulong>()} bar"));
    }

    [Test]
    public void should_log_UInt64_Debug_formatted()
    {
        _log.Debug($"foo {GetExampleValue<ulong>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<ulong>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UInt64_Debug_nullable_formatted()
    {
        _log.Debug($"foo {(ulong?)GetExampleValue<ulong>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<ulong>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UInt64_Debug()
    {
        var testValue = GetExampleValue<ulong>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_IntPtr_Debug()
    {
        _log.Debug($"foo {GetExampleValue<nint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nint>()} bar"));
    }

    [Test]
    public void should_log_IntPtr_Debug_nullable()
    {
        _log.Debug($"foo {(nint?)GetExampleValue<nint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nint>()} bar"));
    }

    [Test]
    public void should_log_IntPtr_Debug_formatted()
    {
        _log.Debug($"foo {GetExampleValue<nint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<nint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_IntPtr_Debug_nullable_formatted()
    {
        _log.Debug($"foo {(nint?)GetExampleValue<nint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<nint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_IntPtr_Debug()
    {
        var testValue = GetExampleValue<nint>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UIntPtr_Debug()
    {
        _log.Debug($"foo {GetExampleValue<nuint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nuint>()} bar"));
    }

    [Test]
    public void should_log_UIntPtr_Debug_nullable()
    {
        _log.Debug($"foo {(nuint?)GetExampleValue<nuint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nuint>()} bar"));
    }

    [Test]
    public void should_log_UIntPtr_Debug_formatted()
    {
        _log.Debug($"foo {GetExampleValue<nuint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<nuint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UIntPtr_Debug_nullable_formatted()
    {
        _log.Debug($"foo {(nuint?)GetExampleValue<nuint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<nuint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UIntPtr_Debug()
    {
        var testValue = GetExampleValue<nuint>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Single_Debug()
    {
        _log.Debug($"foo {GetExampleValue<float>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<float>()} bar"));
    }

    [Test]
    public void should_log_Single_Debug_nullable()
    {
        _log.Debug($"foo {(float?)GetExampleValue<float>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<float>()} bar"));
    }

    [Test]
    public void should_log_Single_Debug_formatted()
    {
        _log.Debug($"foo {GetExampleValue<float>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<float>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Single_Debug_nullable_formatted()
    {
        _log.Debug($"foo {(float?)GetExampleValue<float>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<float>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Single_Debug()
    {
        var testValue = GetExampleValue<float>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Double_Debug()
    {
        _log.Debug($"foo {GetExampleValue<double>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<double>()} bar"));
    }

    [Test]
    public void should_log_Double_Debug_nullable()
    {
        _log.Debug($"foo {(double?)GetExampleValue<double>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<double>()} bar"));
    }

    [Test]
    public void should_log_Double_Debug_formatted()
    {
        _log.Debug($"foo {GetExampleValue<double>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<double>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Double_Debug_nullable_formatted()
    {
        _log.Debug($"foo {(double?)GetExampleValue<double>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<double>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Double_Debug()
    {
        var testValue = GetExampleValue<double>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Decimal_Debug()
    {
        _log.Debug($"foo {GetExampleValue<decimal>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<decimal>()} bar"));
    }

    [Test]
    public void should_log_Decimal_Debug_nullable()
    {
        _log.Debug($"foo {(decimal?)GetExampleValue<decimal>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<decimal>()} bar"));
    }

    [Test]
    public void should_log_Decimal_Debug_formatted()
    {
        _log.Debug($"foo {GetExampleValue<decimal>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<decimal>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Decimal_Debug_nullable_formatted()
    {
        _log.Debug($"foo {(decimal?)GetExampleValue<decimal>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<decimal>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Decimal_Debug()
    {
        var testValue = GetExampleValue<decimal>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Guid_Debug()
    {
        _log.Debug($"foo {GetExampleValue<Guid>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<Guid>()} bar"));
    }

    [Test]
    public void should_log_Guid_Debug_nullable()
    {
        _log.Debug($"foo {(Guid?)GetExampleValue<Guid>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<Guid>()} bar"));
    }

    [Test]
    public void should_log_Guid_Debug_formatted()
    {
        _log.Debug($"foo {GetExampleValue<Guid>():B} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<Guid>().ToString("B", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Guid_Debug_nullable_formatted()
    {
        _log.Debug($"foo {(Guid?)GetExampleValue<Guid>():B} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<Guid>().ToString("B", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Guid_Debug()
    {
        var testValue = GetExampleValue<Guid>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_DateTime_Debug()
    {
        _log.Debug($"foo {GetExampleValue<DateTime>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTime>()} bar"));
    }

    [Test]
    public void should_log_DateTime_Debug_nullable()
    {
        _log.Debug($"foo {(DateTime?)GetExampleValue<DateTime>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTime>()} bar"));
    }

    [Test]
    public void should_log_DateTime_Debug_formatted()
    {
        _log.Debug($"foo {GetExampleValue<DateTime>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTime>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_DateTime_Debug_nullable_formatted()
    {
        _log.Debug($"foo {(DateTime?)GetExampleValue<DateTime>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTime>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_DateTime_Debug()
    {
        var testValue = GetExampleValue<DateTime>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_TimeSpan_Debug()
    {
        _log.Debug($"foo {GetExampleValue<TimeSpan>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeSpan>()} bar"));
    }

    [Test]
    public void should_log_TimeSpan_Debug_nullable()
    {
        _log.Debug($"foo {(TimeSpan?)GetExampleValue<TimeSpan>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeSpan>()} bar"));
    }

    [Test]
    public void should_log_TimeSpan_Debug_formatted()
    {
        _log.Debug($"foo {GetExampleValue<TimeSpan>():g} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeSpan>().ToString("g", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_TimeSpan_Debug_nullable_formatted()
    {
        _log.Debug($"foo {(TimeSpan?)GetExampleValue<TimeSpan>():g} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeSpan>().ToString("g", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_TimeSpan_Debug()
    {
        var testValue = GetExampleValue<TimeSpan>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_DateOnly_Debug()
    {
        _log.Debug($"foo {GetExampleValue<DateOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateOnly>()} bar"));
    }

    [Test]
    public void should_log_DateOnly_Debug_nullable()
    {
        _log.Debug($"foo {(DateOnly?)GetExampleValue<DateOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateOnly>()} bar"));
    }

    [Test]
    public void should_log_DateOnly_Debug_formatted()
    {
        _log.Debug($"foo {GetExampleValue<DateOnly>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateOnly>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_DateOnly_Debug_nullable_formatted()
    {
        _log.Debug($"foo {(DateOnly?)GetExampleValue<DateOnly>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateOnly>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_DateOnly_Debug()
    {
        var testValue = GetExampleValue<DateOnly>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_TimeOnly_Debug()
    {
        _log.Debug($"foo {GetExampleValue<TimeOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeOnly>()} bar"));
    }

    [Test]
    public void should_log_TimeOnly_Debug_nullable()
    {
        _log.Debug($"foo {(TimeOnly?)GetExampleValue<TimeOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeOnly>()} bar"));
    }

    [Test]
    public void should_log_TimeOnly_Debug_formatted()
    {
        _log.Debug($"foo {GetExampleValue<TimeOnly>():t} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeOnly>().ToString("t", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_TimeOnly_Debug_nullable_formatted()
    {
        _log.Debug($"foo {(TimeOnly?)GetExampleValue<TimeOnly>():t} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeOnly>().ToString("t", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_TimeOnly_Debug()
    {
        var testValue = GetExampleValue<TimeOnly>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_DateTimeOffset_Debug()
    {
        _log.Debug($"foo {GetExampleValue<DateTimeOffset>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTimeOffset>()} bar"));
    }

    [Test]
    public void should_log_DateTimeOffset_Debug_nullable()
    {
        _log.Debug($"foo {(DateTimeOffset?)GetExampleValue<DateTimeOffset>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTimeOffset>()} bar"));
    }

    [Test]
    public void should_log_DateTimeOffset_Debug_formatted()
    {
        _log.Debug($"foo {GetExampleValue<DateTimeOffset>():o} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTimeOffset>().ToString("o", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_DateTimeOffset_Debug_nullable_formatted()
    {
        _log.Debug($"foo {(DateTimeOffset?)GetExampleValue<DateTimeOffset>():o} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTimeOffset>().ToString("o", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_DateTimeOffset_Debug()
    {
        var testValue = GetExampleValue<DateTimeOffset>();
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Enum_Debug()
    {
        _log.Debug($"foo {DayOfWeek.Friday} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe("foo Friday bar");
    }

    [Test]
    public void should_log_Enum_Debug_nullable()
    {
        _log.Debug($"foo {(DayOfWeek?)DayOfWeek.Friday} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe("foo Friday bar");
    }

    [Test]
    public void should_not_allocate_Enum_Debug()
    {
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {DayOfWeek.Friday} bar"));
    }

    [Test]
    public void should_log_indirect_Debug()
    {
        _log.Debug($"foo {new LogMessage.AppendOperation<int>(40, static (msg, i) => msg.Append(i + 2))} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Debug);
        message.ToString().ShouldBe("foo 42 bar");
    }

    [Test]
    public void should_not_allocate_indirect_Debug()
    {
        GcTester.ShouldNotAllocate(() => _log.Debug($"foo {new LogMessage.AppendOperation<int>(40, static (msg, i) => msg.Append(i + 2))} bar"));
    }

    [Test]
    public void should_not_log_above_level_Info()
    {
        _log.UpdateConfiguration(_provider, ResolvedLoggerConfiguration.SingleAppender(LogLevel.Info + 1));
        _log.Info("Foo");
        _provider.ShouldNotBeLogged();
    }

    [Test]
    public void should_not_log_above_level_Info_interpolated()
    {
        _log.UpdateConfiguration(_provider, ResolvedLoggerConfiguration.SingleAppender(LogLevel.Info + 1));
        _log.Info($"Foo {42}");
        _provider.ShouldNotBeLogged();
    }

    [Test]
    public void should_log_with_append_Info()
    {
        _log.Info().Append("Foo").Log();

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe("Foo");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_String_Info()
    {
        _log.Info("foo");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe("foo");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_Exception_Info()
    {
        var exception = new InvalidOperationException();
        _log.Info("Foo", exception);

        var message = _provider.GetSubmittedMessage();
        message.ToString().ShouldBe("Foo");
        message.Exception.ShouldBeSameAs(exception);
    }

    [Test]
    public void should_log_interpolated_String_Info()
    {
        _log.Info($"foo {NoInline("bar")} baz {NoInline("foobar")}");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe("foo bar baz foobar");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_interpolated_String_Span_Info()
    {
        _log.Info($"foo {"bar".AsSpan()} baz {"foobar".AsSpan()}");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe("foo bar baz foobar");
        message.Exception.ShouldBeNull();
    }

    [Test]
    [SuppressMessage("ReSharper", "StringLiteralAsInterpolationArgument")]
    public void should_log_interpolated_Utf8_String_Span_Info()
    {
        _log.Info($"foo {"bar"u8} baz {"foobar"u8}");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe("foo bar baz foobar");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_interpolated_Exception_Info()
    {
        var exception = new InvalidOperationException();
        _log.Info($"Foo {42}", exception);

        var message = _provider.GetSubmittedMessage();
        message.ToString().ShouldBe("Foo 42");
        message.Exception.ShouldBeSameAs(exception);
    }

    [Test]
    public void should_not_allocate_String_Info()
    {
        GcTester.ShouldNotAllocate(() => _log.Info("Foo"));
    }

    [Test]
    public void should_not_allocate_interpolated_String_Info()
    {
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {NoInline("bar")} baz {NoInline("foobar")}"));
    }

    [Test]
    public void should_log_Boolean_Info()
    {
        _log.Info($"foo {GetExampleValue<bool>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<bool>()} bar"));
    }

    [Test]
    public void should_log_Boolean_Info_nullable()
    {
        _log.Info($"foo {(bool?)GetExampleValue<bool>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<bool>()} bar"));
    }

    [Test]
    public void should_not_allocate_Boolean_Info()
    {
        var testValue = GetExampleValue<bool>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Byte_Info()
    {
        _log.Info($"foo {GetExampleValue<byte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<byte>()} bar"));
    }

    [Test]
    public void should_log_Byte_Info_nullable()
    {
        _log.Info($"foo {(byte?)GetExampleValue<byte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<byte>()} bar"));
    }

    [Test]
    public void should_log_Byte_Info_formatted()
    {
        _log.Info($"foo {GetExampleValue<byte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<byte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Byte_Info_nullable_formatted()
    {
        _log.Info($"foo {(byte?)GetExampleValue<byte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<byte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Byte_Info()
    {
        var testValue = GetExampleValue<byte>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_SByte_Info()
    {
        _log.Info($"foo {GetExampleValue<sbyte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<sbyte>()} bar"));
    }

    [Test]
    public void should_log_SByte_Info_nullable()
    {
        _log.Info($"foo {(sbyte?)GetExampleValue<sbyte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<sbyte>()} bar"));
    }

    [Test]
    public void should_log_SByte_Info_formatted()
    {
        _log.Info($"foo {GetExampleValue<sbyte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<sbyte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_SByte_Info_nullable_formatted()
    {
        _log.Info($"foo {(sbyte?)GetExampleValue<sbyte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<sbyte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_SByte_Info()
    {
        var testValue = GetExampleValue<sbyte>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Char_Info()
    {
        _log.Info($"foo {GetExampleValue<char>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<char>()} bar"));
    }

    [Test]
    public void should_log_Char_Info_nullable()
    {
        _log.Info($"foo {(char?)GetExampleValue<char>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<char>()} bar"));
    }

    [Test]
    public void should_not_allocate_Char_Info()
    {
        var testValue = GetExampleValue<char>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Int16_Info()
    {
        _log.Info($"foo {GetExampleValue<short>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<short>()} bar"));
    }

    [Test]
    public void should_log_Int16_Info_nullable()
    {
        _log.Info($"foo {(short?)GetExampleValue<short>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<short>()} bar"));
    }

    [Test]
    public void should_log_Int16_Info_formatted()
    {
        _log.Info($"foo {GetExampleValue<short>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<short>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Int16_Info_nullable_formatted()
    {
        _log.Info($"foo {(short?)GetExampleValue<short>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<short>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Int16_Info()
    {
        var testValue = GetExampleValue<short>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UInt16_Info()
    {
        _log.Info($"foo {GetExampleValue<ushort>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ushort>()} bar"));
    }

    [Test]
    public void should_log_UInt16_Info_nullable()
    {
        _log.Info($"foo {(ushort?)GetExampleValue<ushort>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ushort>()} bar"));
    }

    [Test]
    public void should_log_UInt16_Info_formatted()
    {
        _log.Info($"foo {GetExampleValue<ushort>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<ushort>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UInt16_Info_nullable_formatted()
    {
        _log.Info($"foo {(ushort?)GetExampleValue<ushort>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<ushort>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UInt16_Info()
    {
        var testValue = GetExampleValue<ushort>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Int32_Info()
    {
        _log.Info($"foo {GetExampleValue<int>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<int>()} bar"));
    }

    [Test]
    public void should_log_Int32_Info_nullable()
    {
        _log.Info($"foo {(int?)GetExampleValue<int>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<int>()} bar"));
    }

    [Test]
    public void should_log_Int32_Info_formatted()
    {
        _log.Info($"foo {GetExampleValue<int>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<int>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Int32_Info_nullable_formatted()
    {
        _log.Info($"foo {(int?)GetExampleValue<int>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<int>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Int32_Info()
    {
        var testValue = GetExampleValue<int>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UInt32_Info()
    {
        _log.Info($"foo {GetExampleValue<uint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<uint>()} bar"));
    }

    [Test]
    public void should_log_UInt32_Info_nullable()
    {
        _log.Info($"foo {(uint?)GetExampleValue<uint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<uint>()} bar"));
    }

    [Test]
    public void should_log_UInt32_Info_formatted()
    {
        _log.Info($"foo {GetExampleValue<uint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<uint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UInt32_Info_nullable_formatted()
    {
        _log.Info($"foo {(uint?)GetExampleValue<uint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<uint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UInt32_Info()
    {
        var testValue = GetExampleValue<uint>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Int64_Info()
    {
        _log.Info($"foo {GetExampleValue<long>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<long>()} bar"));
    }

    [Test]
    public void should_log_Int64_Info_nullable()
    {
        _log.Info($"foo {(long?)GetExampleValue<long>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<long>()} bar"));
    }

    [Test]
    public void should_log_Int64_Info_formatted()
    {
        _log.Info($"foo {GetExampleValue<long>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<long>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Int64_Info_nullable_formatted()
    {
        _log.Info($"foo {(long?)GetExampleValue<long>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<long>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Int64_Info()
    {
        var testValue = GetExampleValue<long>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UInt64_Info()
    {
        _log.Info($"foo {GetExampleValue<ulong>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ulong>()} bar"));
    }

    [Test]
    public void should_log_UInt64_Info_nullable()
    {
        _log.Info($"foo {(ulong?)GetExampleValue<ulong>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ulong>()} bar"));
    }

    [Test]
    public void should_log_UInt64_Info_formatted()
    {
        _log.Info($"foo {GetExampleValue<ulong>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<ulong>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UInt64_Info_nullable_formatted()
    {
        _log.Info($"foo {(ulong?)GetExampleValue<ulong>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<ulong>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UInt64_Info()
    {
        var testValue = GetExampleValue<ulong>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_IntPtr_Info()
    {
        _log.Info($"foo {GetExampleValue<nint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nint>()} bar"));
    }

    [Test]
    public void should_log_IntPtr_Info_nullable()
    {
        _log.Info($"foo {(nint?)GetExampleValue<nint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nint>()} bar"));
    }

    [Test]
    public void should_log_IntPtr_Info_formatted()
    {
        _log.Info($"foo {GetExampleValue<nint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<nint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_IntPtr_Info_nullable_formatted()
    {
        _log.Info($"foo {(nint?)GetExampleValue<nint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<nint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_IntPtr_Info()
    {
        var testValue = GetExampleValue<nint>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UIntPtr_Info()
    {
        _log.Info($"foo {GetExampleValue<nuint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nuint>()} bar"));
    }

    [Test]
    public void should_log_UIntPtr_Info_nullable()
    {
        _log.Info($"foo {(nuint?)GetExampleValue<nuint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nuint>()} bar"));
    }

    [Test]
    public void should_log_UIntPtr_Info_formatted()
    {
        _log.Info($"foo {GetExampleValue<nuint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<nuint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UIntPtr_Info_nullable_formatted()
    {
        _log.Info($"foo {(nuint?)GetExampleValue<nuint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<nuint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UIntPtr_Info()
    {
        var testValue = GetExampleValue<nuint>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Single_Info()
    {
        _log.Info($"foo {GetExampleValue<float>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<float>()} bar"));
    }

    [Test]
    public void should_log_Single_Info_nullable()
    {
        _log.Info($"foo {(float?)GetExampleValue<float>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<float>()} bar"));
    }

    [Test]
    public void should_log_Single_Info_formatted()
    {
        _log.Info($"foo {GetExampleValue<float>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<float>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Single_Info_nullable_formatted()
    {
        _log.Info($"foo {(float?)GetExampleValue<float>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<float>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Single_Info()
    {
        var testValue = GetExampleValue<float>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Double_Info()
    {
        _log.Info($"foo {GetExampleValue<double>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<double>()} bar"));
    }

    [Test]
    public void should_log_Double_Info_nullable()
    {
        _log.Info($"foo {(double?)GetExampleValue<double>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<double>()} bar"));
    }

    [Test]
    public void should_log_Double_Info_formatted()
    {
        _log.Info($"foo {GetExampleValue<double>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<double>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Double_Info_nullable_formatted()
    {
        _log.Info($"foo {(double?)GetExampleValue<double>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<double>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Double_Info()
    {
        var testValue = GetExampleValue<double>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Decimal_Info()
    {
        _log.Info($"foo {GetExampleValue<decimal>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<decimal>()} bar"));
    }

    [Test]
    public void should_log_Decimal_Info_nullable()
    {
        _log.Info($"foo {(decimal?)GetExampleValue<decimal>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<decimal>()} bar"));
    }

    [Test]
    public void should_log_Decimal_Info_formatted()
    {
        _log.Info($"foo {GetExampleValue<decimal>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<decimal>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Decimal_Info_nullable_formatted()
    {
        _log.Info($"foo {(decimal?)GetExampleValue<decimal>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<decimal>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Decimal_Info()
    {
        var testValue = GetExampleValue<decimal>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Guid_Info()
    {
        _log.Info($"foo {GetExampleValue<Guid>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<Guid>()} bar"));
    }

    [Test]
    public void should_log_Guid_Info_nullable()
    {
        _log.Info($"foo {(Guid?)GetExampleValue<Guid>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<Guid>()} bar"));
    }

    [Test]
    public void should_log_Guid_Info_formatted()
    {
        _log.Info($"foo {GetExampleValue<Guid>():B} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<Guid>().ToString("B", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Guid_Info_nullable_formatted()
    {
        _log.Info($"foo {(Guid?)GetExampleValue<Guid>():B} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<Guid>().ToString("B", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Guid_Info()
    {
        var testValue = GetExampleValue<Guid>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_DateTime_Info()
    {
        _log.Info($"foo {GetExampleValue<DateTime>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTime>()} bar"));
    }

    [Test]
    public void should_log_DateTime_Info_nullable()
    {
        _log.Info($"foo {(DateTime?)GetExampleValue<DateTime>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTime>()} bar"));
    }

    [Test]
    public void should_log_DateTime_Info_formatted()
    {
        _log.Info($"foo {GetExampleValue<DateTime>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTime>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_DateTime_Info_nullable_formatted()
    {
        _log.Info($"foo {(DateTime?)GetExampleValue<DateTime>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTime>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_DateTime_Info()
    {
        var testValue = GetExampleValue<DateTime>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_TimeSpan_Info()
    {
        _log.Info($"foo {GetExampleValue<TimeSpan>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeSpan>()} bar"));
    }

    [Test]
    public void should_log_TimeSpan_Info_nullable()
    {
        _log.Info($"foo {(TimeSpan?)GetExampleValue<TimeSpan>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeSpan>()} bar"));
    }

    [Test]
    public void should_log_TimeSpan_Info_formatted()
    {
        _log.Info($"foo {GetExampleValue<TimeSpan>():g} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeSpan>().ToString("g", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_TimeSpan_Info_nullable_formatted()
    {
        _log.Info($"foo {(TimeSpan?)GetExampleValue<TimeSpan>():g} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeSpan>().ToString("g", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_TimeSpan_Info()
    {
        var testValue = GetExampleValue<TimeSpan>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_DateOnly_Info()
    {
        _log.Info($"foo {GetExampleValue<DateOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateOnly>()} bar"));
    }

    [Test]
    public void should_log_DateOnly_Info_nullable()
    {
        _log.Info($"foo {(DateOnly?)GetExampleValue<DateOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateOnly>()} bar"));
    }

    [Test]
    public void should_log_DateOnly_Info_formatted()
    {
        _log.Info($"foo {GetExampleValue<DateOnly>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateOnly>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_DateOnly_Info_nullable_formatted()
    {
        _log.Info($"foo {(DateOnly?)GetExampleValue<DateOnly>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateOnly>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_DateOnly_Info()
    {
        var testValue = GetExampleValue<DateOnly>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_TimeOnly_Info()
    {
        _log.Info($"foo {GetExampleValue<TimeOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeOnly>()} bar"));
    }

    [Test]
    public void should_log_TimeOnly_Info_nullable()
    {
        _log.Info($"foo {(TimeOnly?)GetExampleValue<TimeOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeOnly>()} bar"));
    }

    [Test]
    public void should_log_TimeOnly_Info_formatted()
    {
        _log.Info($"foo {GetExampleValue<TimeOnly>():t} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeOnly>().ToString("t", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_TimeOnly_Info_nullable_formatted()
    {
        _log.Info($"foo {(TimeOnly?)GetExampleValue<TimeOnly>():t} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeOnly>().ToString("t", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_TimeOnly_Info()
    {
        var testValue = GetExampleValue<TimeOnly>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_DateTimeOffset_Info()
    {
        _log.Info($"foo {GetExampleValue<DateTimeOffset>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTimeOffset>()} bar"));
    }

    [Test]
    public void should_log_DateTimeOffset_Info_nullable()
    {
        _log.Info($"foo {(DateTimeOffset?)GetExampleValue<DateTimeOffset>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTimeOffset>()} bar"));
    }

    [Test]
    public void should_log_DateTimeOffset_Info_formatted()
    {
        _log.Info($"foo {GetExampleValue<DateTimeOffset>():o} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTimeOffset>().ToString("o", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_DateTimeOffset_Info_nullable_formatted()
    {
        _log.Info($"foo {(DateTimeOffset?)GetExampleValue<DateTimeOffset>():o} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTimeOffset>().ToString("o", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_DateTimeOffset_Info()
    {
        var testValue = GetExampleValue<DateTimeOffset>();
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Enum_Info()
    {
        _log.Info($"foo {DayOfWeek.Friday} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe("foo Friday bar");
    }

    [Test]
    public void should_log_Enum_Info_nullable()
    {
        _log.Info($"foo {(DayOfWeek?)DayOfWeek.Friday} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe("foo Friday bar");
    }

    [Test]
    public void should_not_allocate_Enum_Info()
    {
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {DayOfWeek.Friday} bar"));
    }

    [Test]
    public void should_log_indirect_Info()
    {
        _log.Info($"foo {new LogMessage.AppendOperation<int>(40, static (msg, i) => msg.Append(i + 2))} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Info);
        message.ToString().ShouldBe("foo 42 bar");
    }

    [Test]
    public void should_not_allocate_indirect_Info()
    {
        GcTester.ShouldNotAllocate(() => _log.Info($"foo {new LogMessage.AppendOperation<int>(40, static (msg, i) => msg.Append(i + 2))} bar"));
    }

    [Test]
    public void should_not_log_above_level_Warn()
    {
        _log.UpdateConfiguration(_provider, ResolvedLoggerConfiguration.SingleAppender(LogLevel.Warn + 1));
        _log.Warn("Foo");
        _provider.ShouldNotBeLogged();
    }

    [Test]
    public void should_not_log_above_level_Warn_interpolated()
    {
        _log.UpdateConfiguration(_provider, ResolvedLoggerConfiguration.SingleAppender(LogLevel.Warn + 1));
        _log.Warn($"Foo {42}");
        _provider.ShouldNotBeLogged();
    }

    [Test]
    public void should_log_with_append_Warn()
    {
        _log.Warn().Append("Foo").Log();

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe("Foo");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_String_Warn()
    {
        _log.Warn("foo");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe("foo");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_Exception_Warn()
    {
        var exception = new InvalidOperationException();
        _log.Warn("Foo", exception);

        var message = _provider.GetSubmittedMessage();
        message.ToString().ShouldBe("Foo");
        message.Exception.ShouldBeSameAs(exception);
    }

    [Test]
    public void should_log_interpolated_String_Warn()
    {
        _log.Warn($"foo {NoInline("bar")} baz {NoInline("foobar")}");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe("foo bar baz foobar");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_interpolated_String_Span_Warn()
    {
        _log.Warn($"foo {"bar".AsSpan()} baz {"foobar".AsSpan()}");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe("foo bar baz foobar");
        message.Exception.ShouldBeNull();
    }

    [Test]
    [SuppressMessage("ReSharper", "StringLiteralAsInterpolationArgument")]
    public void should_log_interpolated_Utf8_String_Span_Warn()
    {
        _log.Warn($"foo {"bar"u8} baz {"foobar"u8}");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe("foo bar baz foobar");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_interpolated_Exception_Warn()
    {
        var exception = new InvalidOperationException();
        _log.Warn($"Foo {42}", exception);

        var message = _provider.GetSubmittedMessage();
        message.ToString().ShouldBe("Foo 42");
        message.Exception.ShouldBeSameAs(exception);
    }

    [Test]
    public void should_not_allocate_String_Warn()
    {
        GcTester.ShouldNotAllocate(() => _log.Warn("Foo"));
    }

    [Test]
    public void should_not_allocate_interpolated_String_Warn()
    {
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {NoInline("bar")} baz {NoInline("foobar")}"));
    }

    [Test]
    public void should_log_Boolean_Warn()
    {
        _log.Warn($"foo {GetExampleValue<bool>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<bool>()} bar"));
    }

    [Test]
    public void should_log_Boolean_Warn_nullable()
    {
        _log.Warn($"foo {(bool?)GetExampleValue<bool>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<bool>()} bar"));
    }

    [Test]
    public void should_not_allocate_Boolean_Warn()
    {
        var testValue = GetExampleValue<bool>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Byte_Warn()
    {
        _log.Warn($"foo {GetExampleValue<byte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<byte>()} bar"));
    }

    [Test]
    public void should_log_Byte_Warn_nullable()
    {
        _log.Warn($"foo {(byte?)GetExampleValue<byte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<byte>()} bar"));
    }

    [Test]
    public void should_log_Byte_Warn_formatted()
    {
        _log.Warn($"foo {GetExampleValue<byte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<byte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Byte_Warn_nullable_formatted()
    {
        _log.Warn($"foo {(byte?)GetExampleValue<byte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<byte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Byte_Warn()
    {
        var testValue = GetExampleValue<byte>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_SByte_Warn()
    {
        _log.Warn($"foo {GetExampleValue<sbyte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<sbyte>()} bar"));
    }

    [Test]
    public void should_log_SByte_Warn_nullable()
    {
        _log.Warn($"foo {(sbyte?)GetExampleValue<sbyte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<sbyte>()} bar"));
    }

    [Test]
    public void should_log_SByte_Warn_formatted()
    {
        _log.Warn($"foo {GetExampleValue<sbyte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<sbyte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_SByte_Warn_nullable_formatted()
    {
        _log.Warn($"foo {(sbyte?)GetExampleValue<sbyte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<sbyte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_SByte_Warn()
    {
        var testValue = GetExampleValue<sbyte>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Char_Warn()
    {
        _log.Warn($"foo {GetExampleValue<char>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<char>()} bar"));
    }

    [Test]
    public void should_log_Char_Warn_nullable()
    {
        _log.Warn($"foo {(char?)GetExampleValue<char>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<char>()} bar"));
    }

    [Test]
    public void should_not_allocate_Char_Warn()
    {
        var testValue = GetExampleValue<char>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Int16_Warn()
    {
        _log.Warn($"foo {GetExampleValue<short>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<short>()} bar"));
    }

    [Test]
    public void should_log_Int16_Warn_nullable()
    {
        _log.Warn($"foo {(short?)GetExampleValue<short>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<short>()} bar"));
    }

    [Test]
    public void should_log_Int16_Warn_formatted()
    {
        _log.Warn($"foo {GetExampleValue<short>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<short>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Int16_Warn_nullable_formatted()
    {
        _log.Warn($"foo {(short?)GetExampleValue<short>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<short>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Int16_Warn()
    {
        var testValue = GetExampleValue<short>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UInt16_Warn()
    {
        _log.Warn($"foo {GetExampleValue<ushort>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ushort>()} bar"));
    }

    [Test]
    public void should_log_UInt16_Warn_nullable()
    {
        _log.Warn($"foo {(ushort?)GetExampleValue<ushort>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ushort>()} bar"));
    }

    [Test]
    public void should_log_UInt16_Warn_formatted()
    {
        _log.Warn($"foo {GetExampleValue<ushort>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<ushort>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UInt16_Warn_nullable_formatted()
    {
        _log.Warn($"foo {(ushort?)GetExampleValue<ushort>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<ushort>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UInt16_Warn()
    {
        var testValue = GetExampleValue<ushort>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Int32_Warn()
    {
        _log.Warn($"foo {GetExampleValue<int>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<int>()} bar"));
    }

    [Test]
    public void should_log_Int32_Warn_nullable()
    {
        _log.Warn($"foo {(int?)GetExampleValue<int>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<int>()} bar"));
    }

    [Test]
    public void should_log_Int32_Warn_formatted()
    {
        _log.Warn($"foo {GetExampleValue<int>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<int>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Int32_Warn_nullable_formatted()
    {
        _log.Warn($"foo {(int?)GetExampleValue<int>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<int>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Int32_Warn()
    {
        var testValue = GetExampleValue<int>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UInt32_Warn()
    {
        _log.Warn($"foo {GetExampleValue<uint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<uint>()} bar"));
    }

    [Test]
    public void should_log_UInt32_Warn_nullable()
    {
        _log.Warn($"foo {(uint?)GetExampleValue<uint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<uint>()} bar"));
    }

    [Test]
    public void should_log_UInt32_Warn_formatted()
    {
        _log.Warn($"foo {GetExampleValue<uint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<uint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UInt32_Warn_nullable_formatted()
    {
        _log.Warn($"foo {(uint?)GetExampleValue<uint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<uint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UInt32_Warn()
    {
        var testValue = GetExampleValue<uint>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Int64_Warn()
    {
        _log.Warn($"foo {GetExampleValue<long>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<long>()} bar"));
    }

    [Test]
    public void should_log_Int64_Warn_nullable()
    {
        _log.Warn($"foo {(long?)GetExampleValue<long>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<long>()} bar"));
    }

    [Test]
    public void should_log_Int64_Warn_formatted()
    {
        _log.Warn($"foo {GetExampleValue<long>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<long>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Int64_Warn_nullable_formatted()
    {
        _log.Warn($"foo {(long?)GetExampleValue<long>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<long>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Int64_Warn()
    {
        var testValue = GetExampleValue<long>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UInt64_Warn()
    {
        _log.Warn($"foo {GetExampleValue<ulong>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ulong>()} bar"));
    }

    [Test]
    public void should_log_UInt64_Warn_nullable()
    {
        _log.Warn($"foo {(ulong?)GetExampleValue<ulong>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ulong>()} bar"));
    }

    [Test]
    public void should_log_UInt64_Warn_formatted()
    {
        _log.Warn($"foo {GetExampleValue<ulong>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<ulong>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UInt64_Warn_nullable_formatted()
    {
        _log.Warn($"foo {(ulong?)GetExampleValue<ulong>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<ulong>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UInt64_Warn()
    {
        var testValue = GetExampleValue<ulong>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_IntPtr_Warn()
    {
        _log.Warn($"foo {GetExampleValue<nint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nint>()} bar"));
    }

    [Test]
    public void should_log_IntPtr_Warn_nullable()
    {
        _log.Warn($"foo {(nint?)GetExampleValue<nint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nint>()} bar"));
    }

    [Test]
    public void should_log_IntPtr_Warn_formatted()
    {
        _log.Warn($"foo {GetExampleValue<nint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<nint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_IntPtr_Warn_nullable_formatted()
    {
        _log.Warn($"foo {(nint?)GetExampleValue<nint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<nint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_IntPtr_Warn()
    {
        var testValue = GetExampleValue<nint>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UIntPtr_Warn()
    {
        _log.Warn($"foo {GetExampleValue<nuint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nuint>()} bar"));
    }

    [Test]
    public void should_log_UIntPtr_Warn_nullable()
    {
        _log.Warn($"foo {(nuint?)GetExampleValue<nuint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nuint>()} bar"));
    }

    [Test]
    public void should_log_UIntPtr_Warn_formatted()
    {
        _log.Warn($"foo {GetExampleValue<nuint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<nuint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UIntPtr_Warn_nullable_formatted()
    {
        _log.Warn($"foo {(nuint?)GetExampleValue<nuint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<nuint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UIntPtr_Warn()
    {
        var testValue = GetExampleValue<nuint>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Single_Warn()
    {
        _log.Warn($"foo {GetExampleValue<float>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<float>()} bar"));
    }

    [Test]
    public void should_log_Single_Warn_nullable()
    {
        _log.Warn($"foo {(float?)GetExampleValue<float>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<float>()} bar"));
    }

    [Test]
    public void should_log_Single_Warn_formatted()
    {
        _log.Warn($"foo {GetExampleValue<float>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<float>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Single_Warn_nullable_formatted()
    {
        _log.Warn($"foo {(float?)GetExampleValue<float>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<float>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Single_Warn()
    {
        var testValue = GetExampleValue<float>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Double_Warn()
    {
        _log.Warn($"foo {GetExampleValue<double>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<double>()} bar"));
    }

    [Test]
    public void should_log_Double_Warn_nullable()
    {
        _log.Warn($"foo {(double?)GetExampleValue<double>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<double>()} bar"));
    }

    [Test]
    public void should_log_Double_Warn_formatted()
    {
        _log.Warn($"foo {GetExampleValue<double>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<double>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Double_Warn_nullable_formatted()
    {
        _log.Warn($"foo {(double?)GetExampleValue<double>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<double>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Double_Warn()
    {
        var testValue = GetExampleValue<double>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Decimal_Warn()
    {
        _log.Warn($"foo {GetExampleValue<decimal>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<decimal>()} bar"));
    }

    [Test]
    public void should_log_Decimal_Warn_nullable()
    {
        _log.Warn($"foo {(decimal?)GetExampleValue<decimal>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<decimal>()} bar"));
    }

    [Test]
    public void should_log_Decimal_Warn_formatted()
    {
        _log.Warn($"foo {GetExampleValue<decimal>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<decimal>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Decimal_Warn_nullable_formatted()
    {
        _log.Warn($"foo {(decimal?)GetExampleValue<decimal>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<decimal>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Decimal_Warn()
    {
        var testValue = GetExampleValue<decimal>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Guid_Warn()
    {
        _log.Warn($"foo {GetExampleValue<Guid>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<Guid>()} bar"));
    }

    [Test]
    public void should_log_Guid_Warn_nullable()
    {
        _log.Warn($"foo {(Guid?)GetExampleValue<Guid>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<Guid>()} bar"));
    }

    [Test]
    public void should_log_Guid_Warn_formatted()
    {
        _log.Warn($"foo {GetExampleValue<Guid>():B} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<Guid>().ToString("B", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Guid_Warn_nullable_formatted()
    {
        _log.Warn($"foo {(Guid?)GetExampleValue<Guid>():B} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<Guid>().ToString("B", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Guid_Warn()
    {
        var testValue = GetExampleValue<Guid>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_DateTime_Warn()
    {
        _log.Warn($"foo {GetExampleValue<DateTime>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTime>()} bar"));
    }

    [Test]
    public void should_log_DateTime_Warn_nullable()
    {
        _log.Warn($"foo {(DateTime?)GetExampleValue<DateTime>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTime>()} bar"));
    }

    [Test]
    public void should_log_DateTime_Warn_formatted()
    {
        _log.Warn($"foo {GetExampleValue<DateTime>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTime>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_DateTime_Warn_nullable_formatted()
    {
        _log.Warn($"foo {(DateTime?)GetExampleValue<DateTime>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTime>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_DateTime_Warn()
    {
        var testValue = GetExampleValue<DateTime>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_TimeSpan_Warn()
    {
        _log.Warn($"foo {GetExampleValue<TimeSpan>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeSpan>()} bar"));
    }

    [Test]
    public void should_log_TimeSpan_Warn_nullable()
    {
        _log.Warn($"foo {(TimeSpan?)GetExampleValue<TimeSpan>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeSpan>()} bar"));
    }

    [Test]
    public void should_log_TimeSpan_Warn_formatted()
    {
        _log.Warn($"foo {GetExampleValue<TimeSpan>():g} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeSpan>().ToString("g", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_TimeSpan_Warn_nullable_formatted()
    {
        _log.Warn($"foo {(TimeSpan?)GetExampleValue<TimeSpan>():g} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeSpan>().ToString("g", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_TimeSpan_Warn()
    {
        var testValue = GetExampleValue<TimeSpan>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_DateOnly_Warn()
    {
        _log.Warn($"foo {GetExampleValue<DateOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateOnly>()} bar"));
    }

    [Test]
    public void should_log_DateOnly_Warn_nullable()
    {
        _log.Warn($"foo {(DateOnly?)GetExampleValue<DateOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateOnly>()} bar"));
    }

    [Test]
    public void should_log_DateOnly_Warn_formatted()
    {
        _log.Warn($"foo {GetExampleValue<DateOnly>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateOnly>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_DateOnly_Warn_nullable_formatted()
    {
        _log.Warn($"foo {(DateOnly?)GetExampleValue<DateOnly>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateOnly>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_DateOnly_Warn()
    {
        var testValue = GetExampleValue<DateOnly>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_TimeOnly_Warn()
    {
        _log.Warn($"foo {GetExampleValue<TimeOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeOnly>()} bar"));
    }

    [Test]
    public void should_log_TimeOnly_Warn_nullable()
    {
        _log.Warn($"foo {(TimeOnly?)GetExampleValue<TimeOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeOnly>()} bar"));
    }

    [Test]
    public void should_log_TimeOnly_Warn_formatted()
    {
        _log.Warn($"foo {GetExampleValue<TimeOnly>():t} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeOnly>().ToString("t", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_TimeOnly_Warn_nullable_formatted()
    {
        _log.Warn($"foo {(TimeOnly?)GetExampleValue<TimeOnly>():t} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeOnly>().ToString("t", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_TimeOnly_Warn()
    {
        var testValue = GetExampleValue<TimeOnly>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_DateTimeOffset_Warn()
    {
        _log.Warn($"foo {GetExampleValue<DateTimeOffset>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTimeOffset>()} bar"));
    }

    [Test]
    public void should_log_DateTimeOffset_Warn_nullable()
    {
        _log.Warn($"foo {(DateTimeOffset?)GetExampleValue<DateTimeOffset>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTimeOffset>()} bar"));
    }

    [Test]
    public void should_log_DateTimeOffset_Warn_formatted()
    {
        _log.Warn($"foo {GetExampleValue<DateTimeOffset>():o} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTimeOffset>().ToString("o", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_DateTimeOffset_Warn_nullable_formatted()
    {
        _log.Warn($"foo {(DateTimeOffset?)GetExampleValue<DateTimeOffset>():o} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTimeOffset>().ToString("o", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_DateTimeOffset_Warn()
    {
        var testValue = GetExampleValue<DateTimeOffset>();
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Enum_Warn()
    {
        _log.Warn($"foo {DayOfWeek.Friday} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe("foo Friday bar");
    }

    [Test]
    public void should_log_Enum_Warn_nullable()
    {
        _log.Warn($"foo {(DayOfWeek?)DayOfWeek.Friday} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe("foo Friday bar");
    }

    [Test]
    public void should_not_allocate_Enum_Warn()
    {
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {DayOfWeek.Friday} bar"));
    }

    [Test]
    public void should_log_indirect_Warn()
    {
        _log.Warn($"foo {new LogMessage.AppendOperation<int>(40, static (msg, i) => msg.Append(i + 2))} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Warn);
        message.ToString().ShouldBe("foo 42 bar");
    }

    [Test]
    public void should_not_allocate_indirect_Warn()
    {
        GcTester.ShouldNotAllocate(() => _log.Warn($"foo {new LogMessage.AppendOperation<int>(40, static (msg, i) => msg.Append(i + 2))} bar"));
    }

    [Test]
    public void should_not_log_above_level_Error()
    {
        _log.UpdateConfiguration(_provider, ResolvedLoggerConfiguration.SingleAppender(LogLevel.Error + 1));
        _log.Error("Foo");
        _provider.ShouldNotBeLogged();
    }

    [Test]
    public void should_not_log_above_level_Error_interpolated()
    {
        _log.UpdateConfiguration(_provider, ResolvedLoggerConfiguration.SingleAppender(LogLevel.Error + 1));
        _log.Error($"Foo {42}");
        _provider.ShouldNotBeLogged();
    }

    [Test]
    public void should_log_with_append_Error()
    {
        _log.Error().Append("Foo").Log();

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe("Foo");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_String_Error()
    {
        _log.Error("foo");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe("foo");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_Exception_Error()
    {
        var exception = new InvalidOperationException();
        _log.Error("Foo", exception);

        var message = _provider.GetSubmittedMessage();
        message.ToString().ShouldBe("Foo");
        message.Exception.ShouldBeSameAs(exception);
    }

    [Test]
    public void should_log_interpolated_String_Error()
    {
        _log.Error($"foo {NoInline("bar")} baz {NoInline("foobar")}");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe("foo bar baz foobar");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_interpolated_String_Span_Error()
    {
        _log.Error($"foo {"bar".AsSpan()} baz {"foobar".AsSpan()}");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe("foo bar baz foobar");
        message.Exception.ShouldBeNull();
    }

    [Test]
    [SuppressMessage("ReSharper", "StringLiteralAsInterpolationArgument")]
    public void should_log_interpolated_Utf8_String_Span_Error()
    {
        _log.Error($"foo {"bar"u8} baz {"foobar"u8}");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe("foo bar baz foobar");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_interpolated_Exception_Error()
    {
        var exception = new InvalidOperationException();
        _log.Error($"Foo {42}", exception);

        var message = _provider.GetSubmittedMessage();
        message.ToString().ShouldBe("Foo 42");
        message.Exception.ShouldBeSameAs(exception);
    }

    [Test]
    public void should_not_allocate_String_Error()
    {
        GcTester.ShouldNotAllocate(() => _log.Error("Foo"));
    }

    [Test]
    public void should_not_allocate_interpolated_String_Error()
    {
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {NoInline("bar")} baz {NoInline("foobar")}"));
    }

    [Test]
    public void should_log_Boolean_Error()
    {
        _log.Error($"foo {GetExampleValue<bool>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<bool>()} bar"));
    }

    [Test]
    public void should_log_Boolean_Error_nullable()
    {
        _log.Error($"foo {(bool?)GetExampleValue<bool>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<bool>()} bar"));
    }

    [Test]
    public void should_not_allocate_Boolean_Error()
    {
        var testValue = GetExampleValue<bool>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Byte_Error()
    {
        _log.Error($"foo {GetExampleValue<byte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<byte>()} bar"));
    }

    [Test]
    public void should_log_Byte_Error_nullable()
    {
        _log.Error($"foo {(byte?)GetExampleValue<byte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<byte>()} bar"));
    }

    [Test]
    public void should_log_Byte_Error_formatted()
    {
        _log.Error($"foo {GetExampleValue<byte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<byte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Byte_Error_nullable_formatted()
    {
        _log.Error($"foo {(byte?)GetExampleValue<byte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<byte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Byte_Error()
    {
        var testValue = GetExampleValue<byte>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_SByte_Error()
    {
        _log.Error($"foo {GetExampleValue<sbyte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<sbyte>()} bar"));
    }

    [Test]
    public void should_log_SByte_Error_nullable()
    {
        _log.Error($"foo {(sbyte?)GetExampleValue<sbyte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<sbyte>()} bar"));
    }

    [Test]
    public void should_log_SByte_Error_formatted()
    {
        _log.Error($"foo {GetExampleValue<sbyte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<sbyte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_SByte_Error_nullable_formatted()
    {
        _log.Error($"foo {(sbyte?)GetExampleValue<sbyte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<sbyte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_SByte_Error()
    {
        var testValue = GetExampleValue<sbyte>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Char_Error()
    {
        _log.Error($"foo {GetExampleValue<char>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<char>()} bar"));
    }

    [Test]
    public void should_log_Char_Error_nullable()
    {
        _log.Error($"foo {(char?)GetExampleValue<char>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<char>()} bar"));
    }

    [Test]
    public void should_not_allocate_Char_Error()
    {
        var testValue = GetExampleValue<char>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Int16_Error()
    {
        _log.Error($"foo {GetExampleValue<short>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<short>()} bar"));
    }

    [Test]
    public void should_log_Int16_Error_nullable()
    {
        _log.Error($"foo {(short?)GetExampleValue<short>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<short>()} bar"));
    }

    [Test]
    public void should_log_Int16_Error_formatted()
    {
        _log.Error($"foo {GetExampleValue<short>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<short>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Int16_Error_nullable_formatted()
    {
        _log.Error($"foo {(short?)GetExampleValue<short>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<short>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Int16_Error()
    {
        var testValue = GetExampleValue<short>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UInt16_Error()
    {
        _log.Error($"foo {GetExampleValue<ushort>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ushort>()} bar"));
    }

    [Test]
    public void should_log_UInt16_Error_nullable()
    {
        _log.Error($"foo {(ushort?)GetExampleValue<ushort>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ushort>()} bar"));
    }

    [Test]
    public void should_log_UInt16_Error_formatted()
    {
        _log.Error($"foo {GetExampleValue<ushort>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<ushort>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UInt16_Error_nullable_formatted()
    {
        _log.Error($"foo {(ushort?)GetExampleValue<ushort>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<ushort>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UInt16_Error()
    {
        var testValue = GetExampleValue<ushort>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Int32_Error()
    {
        _log.Error($"foo {GetExampleValue<int>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<int>()} bar"));
    }

    [Test]
    public void should_log_Int32_Error_nullable()
    {
        _log.Error($"foo {(int?)GetExampleValue<int>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<int>()} bar"));
    }

    [Test]
    public void should_log_Int32_Error_formatted()
    {
        _log.Error($"foo {GetExampleValue<int>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<int>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Int32_Error_nullable_formatted()
    {
        _log.Error($"foo {(int?)GetExampleValue<int>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<int>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Int32_Error()
    {
        var testValue = GetExampleValue<int>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UInt32_Error()
    {
        _log.Error($"foo {GetExampleValue<uint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<uint>()} bar"));
    }

    [Test]
    public void should_log_UInt32_Error_nullable()
    {
        _log.Error($"foo {(uint?)GetExampleValue<uint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<uint>()} bar"));
    }

    [Test]
    public void should_log_UInt32_Error_formatted()
    {
        _log.Error($"foo {GetExampleValue<uint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<uint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UInt32_Error_nullable_formatted()
    {
        _log.Error($"foo {(uint?)GetExampleValue<uint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<uint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UInt32_Error()
    {
        var testValue = GetExampleValue<uint>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Int64_Error()
    {
        _log.Error($"foo {GetExampleValue<long>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<long>()} bar"));
    }

    [Test]
    public void should_log_Int64_Error_nullable()
    {
        _log.Error($"foo {(long?)GetExampleValue<long>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<long>()} bar"));
    }

    [Test]
    public void should_log_Int64_Error_formatted()
    {
        _log.Error($"foo {GetExampleValue<long>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<long>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Int64_Error_nullable_formatted()
    {
        _log.Error($"foo {(long?)GetExampleValue<long>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<long>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Int64_Error()
    {
        var testValue = GetExampleValue<long>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UInt64_Error()
    {
        _log.Error($"foo {GetExampleValue<ulong>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ulong>()} bar"));
    }

    [Test]
    public void should_log_UInt64_Error_nullable()
    {
        _log.Error($"foo {(ulong?)GetExampleValue<ulong>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ulong>()} bar"));
    }

    [Test]
    public void should_log_UInt64_Error_formatted()
    {
        _log.Error($"foo {GetExampleValue<ulong>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<ulong>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UInt64_Error_nullable_formatted()
    {
        _log.Error($"foo {(ulong?)GetExampleValue<ulong>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<ulong>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UInt64_Error()
    {
        var testValue = GetExampleValue<ulong>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_IntPtr_Error()
    {
        _log.Error($"foo {GetExampleValue<nint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nint>()} bar"));
    }

    [Test]
    public void should_log_IntPtr_Error_nullable()
    {
        _log.Error($"foo {(nint?)GetExampleValue<nint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nint>()} bar"));
    }

    [Test]
    public void should_log_IntPtr_Error_formatted()
    {
        _log.Error($"foo {GetExampleValue<nint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<nint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_IntPtr_Error_nullable_formatted()
    {
        _log.Error($"foo {(nint?)GetExampleValue<nint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<nint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_IntPtr_Error()
    {
        var testValue = GetExampleValue<nint>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UIntPtr_Error()
    {
        _log.Error($"foo {GetExampleValue<nuint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nuint>()} bar"));
    }

    [Test]
    public void should_log_UIntPtr_Error_nullable()
    {
        _log.Error($"foo {(nuint?)GetExampleValue<nuint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nuint>()} bar"));
    }

    [Test]
    public void should_log_UIntPtr_Error_formatted()
    {
        _log.Error($"foo {GetExampleValue<nuint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<nuint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UIntPtr_Error_nullable_formatted()
    {
        _log.Error($"foo {(nuint?)GetExampleValue<nuint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<nuint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UIntPtr_Error()
    {
        var testValue = GetExampleValue<nuint>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Single_Error()
    {
        _log.Error($"foo {GetExampleValue<float>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<float>()} bar"));
    }

    [Test]
    public void should_log_Single_Error_nullable()
    {
        _log.Error($"foo {(float?)GetExampleValue<float>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<float>()} bar"));
    }

    [Test]
    public void should_log_Single_Error_formatted()
    {
        _log.Error($"foo {GetExampleValue<float>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<float>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Single_Error_nullable_formatted()
    {
        _log.Error($"foo {(float?)GetExampleValue<float>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<float>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Single_Error()
    {
        var testValue = GetExampleValue<float>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Double_Error()
    {
        _log.Error($"foo {GetExampleValue<double>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<double>()} bar"));
    }

    [Test]
    public void should_log_Double_Error_nullable()
    {
        _log.Error($"foo {(double?)GetExampleValue<double>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<double>()} bar"));
    }

    [Test]
    public void should_log_Double_Error_formatted()
    {
        _log.Error($"foo {GetExampleValue<double>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<double>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Double_Error_nullable_formatted()
    {
        _log.Error($"foo {(double?)GetExampleValue<double>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<double>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Double_Error()
    {
        var testValue = GetExampleValue<double>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Decimal_Error()
    {
        _log.Error($"foo {GetExampleValue<decimal>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<decimal>()} bar"));
    }

    [Test]
    public void should_log_Decimal_Error_nullable()
    {
        _log.Error($"foo {(decimal?)GetExampleValue<decimal>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<decimal>()} bar"));
    }

    [Test]
    public void should_log_Decimal_Error_formatted()
    {
        _log.Error($"foo {GetExampleValue<decimal>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<decimal>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Decimal_Error_nullable_formatted()
    {
        _log.Error($"foo {(decimal?)GetExampleValue<decimal>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<decimal>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Decimal_Error()
    {
        var testValue = GetExampleValue<decimal>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Guid_Error()
    {
        _log.Error($"foo {GetExampleValue<Guid>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<Guid>()} bar"));
    }

    [Test]
    public void should_log_Guid_Error_nullable()
    {
        _log.Error($"foo {(Guid?)GetExampleValue<Guid>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<Guid>()} bar"));
    }

    [Test]
    public void should_log_Guid_Error_formatted()
    {
        _log.Error($"foo {GetExampleValue<Guid>():B} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<Guid>().ToString("B", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Guid_Error_nullable_formatted()
    {
        _log.Error($"foo {(Guid?)GetExampleValue<Guid>():B} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<Guid>().ToString("B", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Guid_Error()
    {
        var testValue = GetExampleValue<Guid>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_DateTime_Error()
    {
        _log.Error($"foo {GetExampleValue<DateTime>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTime>()} bar"));
    }

    [Test]
    public void should_log_DateTime_Error_nullable()
    {
        _log.Error($"foo {(DateTime?)GetExampleValue<DateTime>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTime>()} bar"));
    }

    [Test]
    public void should_log_DateTime_Error_formatted()
    {
        _log.Error($"foo {GetExampleValue<DateTime>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTime>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_DateTime_Error_nullable_formatted()
    {
        _log.Error($"foo {(DateTime?)GetExampleValue<DateTime>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTime>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_DateTime_Error()
    {
        var testValue = GetExampleValue<DateTime>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_TimeSpan_Error()
    {
        _log.Error($"foo {GetExampleValue<TimeSpan>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeSpan>()} bar"));
    }

    [Test]
    public void should_log_TimeSpan_Error_nullable()
    {
        _log.Error($"foo {(TimeSpan?)GetExampleValue<TimeSpan>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeSpan>()} bar"));
    }

    [Test]
    public void should_log_TimeSpan_Error_formatted()
    {
        _log.Error($"foo {GetExampleValue<TimeSpan>():g} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeSpan>().ToString("g", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_TimeSpan_Error_nullable_formatted()
    {
        _log.Error($"foo {(TimeSpan?)GetExampleValue<TimeSpan>():g} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeSpan>().ToString("g", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_TimeSpan_Error()
    {
        var testValue = GetExampleValue<TimeSpan>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_DateOnly_Error()
    {
        _log.Error($"foo {GetExampleValue<DateOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateOnly>()} bar"));
    }

    [Test]
    public void should_log_DateOnly_Error_nullable()
    {
        _log.Error($"foo {(DateOnly?)GetExampleValue<DateOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateOnly>()} bar"));
    }

    [Test]
    public void should_log_DateOnly_Error_formatted()
    {
        _log.Error($"foo {GetExampleValue<DateOnly>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateOnly>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_DateOnly_Error_nullable_formatted()
    {
        _log.Error($"foo {(DateOnly?)GetExampleValue<DateOnly>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateOnly>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_DateOnly_Error()
    {
        var testValue = GetExampleValue<DateOnly>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_TimeOnly_Error()
    {
        _log.Error($"foo {GetExampleValue<TimeOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeOnly>()} bar"));
    }

    [Test]
    public void should_log_TimeOnly_Error_nullable()
    {
        _log.Error($"foo {(TimeOnly?)GetExampleValue<TimeOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeOnly>()} bar"));
    }

    [Test]
    public void should_log_TimeOnly_Error_formatted()
    {
        _log.Error($"foo {GetExampleValue<TimeOnly>():t} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeOnly>().ToString("t", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_TimeOnly_Error_nullable_formatted()
    {
        _log.Error($"foo {(TimeOnly?)GetExampleValue<TimeOnly>():t} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeOnly>().ToString("t", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_TimeOnly_Error()
    {
        var testValue = GetExampleValue<TimeOnly>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_DateTimeOffset_Error()
    {
        _log.Error($"foo {GetExampleValue<DateTimeOffset>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTimeOffset>()} bar"));
    }

    [Test]
    public void should_log_DateTimeOffset_Error_nullable()
    {
        _log.Error($"foo {(DateTimeOffset?)GetExampleValue<DateTimeOffset>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTimeOffset>()} bar"));
    }

    [Test]
    public void should_log_DateTimeOffset_Error_formatted()
    {
        _log.Error($"foo {GetExampleValue<DateTimeOffset>():o} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTimeOffset>().ToString("o", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_DateTimeOffset_Error_nullable_formatted()
    {
        _log.Error($"foo {(DateTimeOffset?)GetExampleValue<DateTimeOffset>():o} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTimeOffset>().ToString("o", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_DateTimeOffset_Error()
    {
        var testValue = GetExampleValue<DateTimeOffset>();
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Enum_Error()
    {
        _log.Error($"foo {DayOfWeek.Friday} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe("foo Friday bar");
    }

    [Test]
    public void should_log_Enum_Error_nullable()
    {
        _log.Error($"foo {(DayOfWeek?)DayOfWeek.Friday} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe("foo Friday bar");
    }

    [Test]
    public void should_not_allocate_Enum_Error()
    {
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {DayOfWeek.Friday} bar"));
    }

    [Test]
    public void should_log_indirect_Error()
    {
        _log.Error($"foo {new LogMessage.AppendOperation<int>(40, static (msg, i) => msg.Append(i + 2))} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Error);
        message.ToString().ShouldBe("foo 42 bar");
    }

    [Test]
    public void should_not_allocate_indirect_Error()
    {
        GcTester.ShouldNotAllocate(() => _log.Error($"foo {new LogMessage.AppendOperation<int>(40, static (msg, i) => msg.Append(i + 2))} bar"));
    }

    [Test]
    public void should_not_log_above_level_Fatal()
    {
        _log.UpdateConfiguration(_provider, ResolvedLoggerConfiguration.SingleAppender(LogLevel.Fatal + 1));
        _log.Fatal("Foo");
        _provider.ShouldNotBeLogged();
    }

    [Test]
    public void should_not_log_above_level_Fatal_interpolated()
    {
        _log.UpdateConfiguration(_provider, ResolvedLoggerConfiguration.SingleAppender(LogLevel.Fatal + 1));
        _log.Fatal($"Foo {42}");
        _provider.ShouldNotBeLogged();
    }

    [Test]
    public void should_log_with_append_Fatal()
    {
        _log.Fatal().Append("Foo").Log();

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe("Foo");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_String_Fatal()
    {
        _log.Fatal("foo");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe("foo");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_Exception_Fatal()
    {
        var exception = new InvalidOperationException();
        _log.Fatal("Foo", exception);

        var message = _provider.GetSubmittedMessage();
        message.ToString().ShouldBe("Foo");
        message.Exception.ShouldBeSameAs(exception);
    }

    [Test]
    public void should_log_interpolated_String_Fatal()
    {
        _log.Fatal($"foo {NoInline("bar")} baz {NoInline("foobar")}");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe("foo bar baz foobar");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_interpolated_String_Span_Fatal()
    {
        _log.Fatal($"foo {"bar".AsSpan()} baz {"foobar".AsSpan()}");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe("foo bar baz foobar");
        message.Exception.ShouldBeNull();
    }

    [Test]
    [SuppressMessage("ReSharper", "StringLiteralAsInterpolationArgument")]
    public void should_log_interpolated_Utf8_String_Span_Fatal()
    {
        _log.Fatal($"foo {"bar"u8} baz {"foobar"u8}");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe("foo bar baz foobar");
        message.Exception.ShouldBeNull();
    }

    [Test]
    public void should_log_interpolated_Exception_Fatal()
    {
        var exception = new InvalidOperationException();
        _log.Fatal($"Foo {42}", exception);

        var message = _provider.GetSubmittedMessage();
        message.ToString().ShouldBe("Foo 42");
        message.Exception.ShouldBeSameAs(exception);
    }

    [Test]
    public void should_not_allocate_String_Fatal()
    {
        GcTester.ShouldNotAllocate(() => _log.Fatal("Foo"));
    }

    [Test]
    public void should_not_allocate_interpolated_String_Fatal()
    {
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {NoInline("bar")} baz {NoInline("foobar")}"));
    }

    [Test]
    public void should_log_Boolean_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<bool>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<bool>()} bar"));
    }

    [Test]
    public void should_log_Boolean_Fatal_nullable()
    {
        _log.Fatal($"foo {(bool?)GetExampleValue<bool>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<bool>()} bar"));
    }

    [Test]
    public void should_not_allocate_Boolean_Fatal()
    {
        var testValue = GetExampleValue<bool>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Byte_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<byte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<byte>()} bar"));
    }

    [Test]
    public void should_log_Byte_Fatal_nullable()
    {
        _log.Fatal($"foo {(byte?)GetExampleValue<byte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<byte>()} bar"));
    }

    [Test]
    public void should_log_Byte_Fatal_formatted()
    {
        _log.Fatal($"foo {GetExampleValue<byte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<byte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Byte_Fatal_nullable_formatted()
    {
        _log.Fatal($"foo {(byte?)GetExampleValue<byte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<byte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Byte_Fatal()
    {
        var testValue = GetExampleValue<byte>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_SByte_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<sbyte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<sbyte>()} bar"));
    }

    [Test]
    public void should_log_SByte_Fatal_nullable()
    {
        _log.Fatal($"foo {(sbyte?)GetExampleValue<sbyte>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<sbyte>()} bar"));
    }

    [Test]
    public void should_log_SByte_Fatal_formatted()
    {
        _log.Fatal($"foo {GetExampleValue<sbyte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<sbyte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_SByte_Fatal_nullable_formatted()
    {
        _log.Fatal($"foo {(sbyte?)GetExampleValue<sbyte>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<sbyte>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_SByte_Fatal()
    {
        var testValue = GetExampleValue<sbyte>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Char_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<char>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<char>()} bar"));
    }

    [Test]
    public void should_log_Char_Fatal_nullable()
    {
        _log.Fatal($"foo {(char?)GetExampleValue<char>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<char>()} bar"));
    }

    [Test]
    public void should_not_allocate_Char_Fatal()
    {
        var testValue = GetExampleValue<char>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Int16_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<short>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<short>()} bar"));
    }

    [Test]
    public void should_log_Int16_Fatal_nullable()
    {
        _log.Fatal($"foo {(short?)GetExampleValue<short>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<short>()} bar"));
    }

    [Test]
    public void should_log_Int16_Fatal_formatted()
    {
        _log.Fatal($"foo {GetExampleValue<short>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<short>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Int16_Fatal_nullable_formatted()
    {
        _log.Fatal($"foo {(short?)GetExampleValue<short>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<short>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Int16_Fatal()
    {
        var testValue = GetExampleValue<short>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UInt16_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<ushort>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ushort>()} bar"));
    }

    [Test]
    public void should_log_UInt16_Fatal_nullable()
    {
        _log.Fatal($"foo {(ushort?)GetExampleValue<ushort>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ushort>()} bar"));
    }

    [Test]
    public void should_log_UInt16_Fatal_formatted()
    {
        _log.Fatal($"foo {GetExampleValue<ushort>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<ushort>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UInt16_Fatal_nullable_formatted()
    {
        _log.Fatal($"foo {(ushort?)GetExampleValue<ushort>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<ushort>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UInt16_Fatal()
    {
        var testValue = GetExampleValue<ushort>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Int32_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<int>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<int>()} bar"));
    }

    [Test]
    public void should_log_Int32_Fatal_nullable()
    {
        _log.Fatal($"foo {(int?)GetExampleValue<int>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<int>()} bar"));
    }

    [Test]
    public void should_log_Int32_Fatal_formatted()
    {
        _log.Fatal($"foo {GetExampleValue<int>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<int>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Int32_Fatal_nullable_formatted()
    {
        _log.Fatal($"foo {(int?)GetExampleValue<int>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<int>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Int32_Fatal()
    {
        var testValue = GetExampleValue<int>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UInt32_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<uint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<uint>()} bar"));
    }

    [Test]
    public void should_log_UInt32_Fatal_nullable()
    {
        _log.Fatal($"foo {(uint?)GetExampleValue<uint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<uint>()} bar"));
    }

    [Test]
    public void should_log_UInt32_Fatal_formatted()
    {
        _log.Fatal($"foo {GetExampleValue<uint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<uint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UInt32_Fatal_nullable_formatted()
    {
        _log.Fatal($"foo {(uint?)GetExampleValue<uint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<uint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UInt32_Fatal()
    {
        var testValue = GetExampleValue<uint>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Int64_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<long>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<long>()} bar"));
    }

    [Test]
    public void should_log_Int64_Fatal_nullable()
    {
        _log.Fatal($"foo {(long?)GetExampleValue<long>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<long>()} bar"));
    }

    [Test]
    public void should_log_Int64_Fatal_formatted()
    {
        _log.Fatal($"foo {GetExampleValue<long>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<long>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Int64_Fatal_nullable_formatted()
    {
        _log.Fatal($"foo {(long?)GetExampleValue<long>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<long>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Int64_Fatal()
    {
        var testValue = GetExampleValue<long>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UInt64_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<ulong>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ulong>()} bar"));
    }

    [Test]
    public void should_log_UInt64_Fatal_nullable()
    {
        _log.Fatal($"foo {(ulong?)GetExampleValue<ulong>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<ulong>()} bar"));
    }

    [Test]
    public void should_log_UInt64_Fatal_formatted()
    {
        _log.Fatal($"foo {GetExampleValue<ulong>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<ulong>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UInt64_Fatal_nullable_formatted()
    {
        _log.Fatal($"foo {(ulong?)GetExampleValue<ulong>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<ulong>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UInt64_Fatal()
    {
        var testValue = GetExampleValue<ulong>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_IntPtr_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<nint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nint>()} bar"));
    }

    [Test]
    public void should_log_IntPtr_Fatal_nullable()
    {
        _log.Fatal($"foo {(nint?)GetExampleValue<nint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nint>()} bar"));
    }

    [Test]
    public void should_log_IntPtr_Fatal_formatted()
    {
        _log.Fatal($"foo {GetExampleValue<nint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<nint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_IntPtr_Fatal_nullable_formatted()
    {
        _log.Fatal($"foo {(nint?)GetExampleValue<nint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<nint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_IntPtr_Fatal()
    {
        var testValue = GetExampleValue<nint>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_UIntPtr_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<nuint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nuint>()} bar"));
    }

    [Test]
    public void should_log_UIntPtr_Fatal_nullable()
    {
        _log.Fatal($"foo {(nuint?)GetExampleValue<nuint>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<nuint>()} bar"));
    }

    [Test]
    public void should_log_UIntPtr_Fatal_formatted()
    {
        _log.Fatal($"foo {GetExampleValue<nuint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<nuint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_UIntPtr_Fatal_nullable_formatted()
    {
        _log.Fatal($"foo {(nuint?)GetExampleValue<nuint>():X} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<nuint>().ToString("X", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_UIntPtr_Fatal()
    {
        var testValue = GetExampleValue<nuint>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Single_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<float>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<float>()} bar"));
    }

    [Test]
    public void should_log_Single_Fatal_nullable()
    {
        _log.Fatal($"foo {(float?)GetExampleValue<float>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<float>()} bar"));
    }

    [Test]
    public void should_log_Single_Fatal_formatted()
    {
        _log.Fatal($"foo {GetExampleValue<float>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<float>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Single_Fatal_nullable_formatted()
    {
        _log.Fatal($"foo {(float?)GetExampleValue<float>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<float>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Single_Fatal()
    {
        var testValue = GetExampleValue<float>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Double_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<double>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<double>()} bar"));
    }

    [Test]
    public void should_log_Double_Fatal_nullable()
    {
        _log.Fatal($"foo {(double?)GetExampleValue<double>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<double>()} bar"));
    }

    [Test]
    public void should_log_Double_Fatal_formatted()
    {
        _log.Fatal($"foo {GetExampleValue<double>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<double>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Double_Fatal_nullable_formatted()
    {
        _log.Fatal($"foo {(double?)GetExampleValue<double>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<double>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Double_Fatal()
    {
        var testValue = GetExampleValue<double>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Decimal_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<decimal>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<decimal>()} bar"));
    }

    [Test]
    public void should_log_Decimal_Fatal_nullable()
    {
        _log.Fatal($"foo {(decimal?)GetExampleValue<decimal>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<decimal>()} bar"));
    }

    [Test]
    public void should_log_Decimal_Fatal_formatted()
    {
        _log.Fatal($"foo {GetExampleValue<decimal>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<decimal>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Decimal_Fatal_nullable_formatted()
    {
        _log.Fatal($"foo {(decimal?)GetExampleValue<decimal>():F4} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<decimal>().ToString("F4", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Decimal_Fatal()
    {
        var testValue = GetExampleValue<decimal>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Guid_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<Guid>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<Guid>()} bar"));
    }

    [Test]
    public void should_log_Guid_Fatal_nullable()
    {
        _log.Fatal($"foo {(Guid?)GetExampleValue<Guid>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<Guid>()} bar"));
    }

    [Test]
    public void should_log_Guid_Fatal_formatted()
    {
        _log.Fatal($"foo {GetExampleValue<Guid>():B} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<Guid>().ToString("B", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_Guid_Fatal_nullable_formatted()
    {
        _log.Fatal($"foo {(Guid?)GetExampleValue<Guid>():B} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<Guid>().ToString("B", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_Guid_Fatal()
    {
        var testValue = GetExampleValue<Guid>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_DateTime_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<DateTime>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTime>()} bar"));
    }

    [Test]
    public void should_log_DateTime_Fatal_nullable()
    {
        _log.Fatal($"foo {(DateTime?)GetExampleValue<DateTime>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTime>()} bar"));
    }

    [Test]
    public void should_log_DateTime_Fatal_formatted()
    {
        _log.Fatal($"foo {GetExampleValue<DateTime>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTime>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_DateTime_Fatal_nullable_formatted()
    {
        _log.Fatal($"foo {(DateTime?)GetExampleValue<DateTime>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTime>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_DateTime_Fatal()
    {
        var testValue = GetExampleValue<DateTime>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_TimeSpan_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<TimeSpan>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeSpan>()} bar"));
    }

    [Test]
    public void should_log_TimeSpan_Fatal_nullable()
    {
        _log.Fatal($"foo {(TimeSpan?)GetExampleValue<TimeSpan>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeSpan>()} bar"));
    }

    [Test]
    public void should_log_TimeSpan_Fatal_formatted()
    {
        _log.Fatal($"foo {GetExampleValue<TimeSpan>():g} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeSpan>().ToString("g", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_TimeSpan_Fatal_nullable_formatted()
    {
        _log.Fatal($"foo {(TimeSpan?)GetExampleValue<TimeSpan>():g} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeSpan>().ToString("g", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_TimeSpan_Fatal()
    {
        var testValue = GetExampleValue<TimeSpan>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_DateOnly_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<DateOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateOnly>()} bar"));
    }

    [Test]
    public void should_log_DateOnly_Fatal_nullable()
    {
        _log.Fatal($"foo {(DateOnly?)GetExampleValue<DateOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateOnly>()} bar"));
    }

    [Test]
    public void should_log_DateOnly_Fatal_formatted()
    {
        _log.Fatal($"foo {GetExampleValue<DateOnly>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateOnly>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_DateOnly_Fatal_nullable_formatted()
    {
        _log.Fatal($"foo {(DateOnly?)GetExampleValue<DateOnly>():yyyy-MM-dd} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateOnly>().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_DateOnly_Fatal()
    {
        var testValue = GetExampleValue<DateOnly>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_TimeOnly_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<TimeOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeOnly>()} bar"));
    }

    [Test]
    public void should_log_TimeOnly_Fatal_nullable()
    {
        _log.Fatal($"foo {(TimeOnly?)GetExampleValue<TimeOnly>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<TimeOnly>()} bar"));
    }

    [Test]
    public void should_log_TimeOnly_Fatal_formatted()
    {
        _log.Fatal($"foo {GetExampleValue<TimeOnly>():t} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeOnly>().ToString("t", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_TimeOnly_Fatal_nullable_formatted()
    {
        _log.Fatal($"foo {(TimeOnly?)GetExampleValue<TimeOnly>():t} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<TimeOnly>().ToString("t", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_TimeOnly_Fatal()
    {
        var testValue = GetExampleValue<TimeOnly>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_DateTimeOffset_Fatal()
    {
        _log.Fatal($"foo {GetExampleValue<DateTimeOffset>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTimeOffset>()} bar"));
    }

    [Test]
    public void should_log_DateTimeOffset_Fatal_nullable()
    {
        _log.Fatal($"foo {(DateTimeOffset?)GetExampleValue<DateTimeOffset>()} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe(FormattableString.Invariant($"foo {GetExampleValue<DateTimeOffset>()} bar"));
    }

    [Test]
    public void should_log_DateTimeOffset_Fatal_formatted()
    {
        _log.Fatal($"foo {GetExampleValue<DateTimeOffset>():o} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTimeOffset>().ToString("o", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_log_DateTimeOffset_Fatal_nullable_formatted()
    {
        _log.Fatal($"foo {(DateTimeOffset?)GetExampleValue<DateTimeOffset>():o} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe($"foo {GetExampleValue<DateTimeOffset>().ToString("o", CultureInfo.InvariantCulture)} bar");
    }

    [Test]
    public void should_not_allocate_DateTimeOffset_Fatal()
    {
        var testValue = GetExampleValue<DateTimeOffset>();
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {testValue} bar"));
    }

    [Test]
    public void should_log_Enum_Fatal()
    {
        _log.Fatal($"foo {DayOfWeek.Friday} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe("foo Friday bar");
    }

    [Test]
    public void should_log_Enum_Fatal_nullable()
    {
        _log.Fatal($"foo {(DayOfWeek?)DayOfWeek.Friday} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe("foo Friday bar");
    }

    [Test]
    public void should_not_allocate_Enum_Fatal()
    {
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {DayOfWeek.Friday} bar"));
    }

    [Test]
    public void should_log_indirect_Fatal()
    {
        _log.Fatal($"foo {new LogMessage.AppendOperation<int>(40, static (msg, i) => msg.Append(i + 2))} bar");

        var message = _provider.GetSubmittedMessage();
        message.Level.ShouldBe(LogLevel.Fatal);
        message.ToString().ShouldBe("foo 42 bar");
    }

    [Test]
    public void should_not_allocate_indirect_Fatal()
    {
        GcTester.ShouldNotAllocate(() => _log.Fatal($"foo {new LogMessage.AppendOperation<int>(40, static (msg, i) => msg.Append(i + 2))} bar"));
    }

}
