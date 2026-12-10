using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using NUnit.Framework;
using Shouldly;
using ZeroLog.Configuration;
using ZeroLog.Tests.Support;

namespace ZeroLog.Tests;

[TestFixture]
public partial class LogTests
{
    private Log _log;
    private TestLogMessageProvider _provider;

    static LogTests()
    {
        LogManager.RegisterEnum<DayOfWeek>();
    }

    [SetUp]
    public void SetUp()
    {
        _provider = new TestLogMessageProvider();

        _log = new Log("TestLog");
        _log.UpdateConfiguration(_provider, ResolvedLoggerConfiguration.SingleAppender(LogLevel.Trace));
    }

    [Test]
    public void should_be_disabled_at_construction()
    {
        _log = new Log("TestLog");

        _log.IsFatalEnabled.ShouldBeFalse();
        _log.IsEnabled(LogLevel.Fatal).ShouldBeFalse();

        _log.Fatal().ShouldBeSameAs(LogMessage.Empty);
    }

    [Test]
    public void should_disable_logging()
    {
        _log.IsFatalEnabled.ShouldBeTrue();

        _log.DisableLogging();

        _log.IsFatalEnabled.ShouldBeFalse();
        _log.Fatal().ShouldBeSameAs(LogMessage.Empty);
    }

    [TestCase(LogLevel.Trace, true, true, true, true, true, true)]
    [TestCase(LogLevel.Debug, false, true, true, true, true, true)]
    [TestCase(LogLevel.Info, false, false, true, true, true, true)]
    [TestCase(LogLevel.Warn, false, false, false, true, true, true)]
    [TestCase(LogLevel.Error, false, false, false, false, true, true)]
    [TestCase(LogLevel.Fatal, false, false, false, false, false, true)]
    public void should_tell_if_log_level_is_enabled(LogLevel logLevel, bool isTrace, bool isDebug, bool isInfo, bool isWarn, bool isError, bool isFatal)
    {
        _log.UpdateConfiguration(_provider, ResolvedLoggerConfiguration.SingleAppender(logLevel));

        _log.IsTraceEnabled.ShouldBe(isTrace);
        _log.IsDebugEnabled.ShouldBe(isDebug);
        _log.IsInfoEnabled.ShouldBe(isInfo);
        _log.IsWarnEnabled.ShouldBe(isWarn);
        _log.IsErrorEnabled.ShouldBe(isError);
        _log.IsFatalEnabled.ShouldBe(isFatal);

        _log.IsEnabled(logLevel).ShouldBeTrue();
        _log.IsEnabled(logLevel - 1).ShouldBeFalse();
        _log.IsEnabled(logLevel + 1).ShouldBeTrue();
    }

    [Test]
    [TestCase(null, ExpectedResult = "")]
    [TestCase("", ExpectedResult = "")]
    [TestCase(".", ExpectedResult = "")]
    [TestCase("...", ExpectedResult = "")]
    [TestCase("Foo", ExpectedResult = "Foo")]
    [TestCase("Foo.Bar", ExpectedResult = "F.Bar")]
    [TestCase("Foo.Bar.Hello", ExpectedResult = "FB.Hello")]
    [TestCase("Foo.Bar.Hello.World", ExpectedResult = "FBH.World")]
    [TestCase(".Foo.Bar", ExpectedResult = "F.Bar")]
    [TestCase("..Foo.Bar", ExpectedResult = "F.Bar")]
    [TestCase("Foo..Bar", ExpectedResult = "F.Bar")]
    [TestCase("Foo...Bar", ExpectedResult = "F.Bar")]
    [TestCase("Foo.Bar.", ExpectedResult = "F.Bar")]
    [TestCase("Foo.Bar..", ExpectedResult = "F.Bar")]
    [TestCase("..Foo..", ExpectedResult = "Foo")]
    public string should_compact_name(string value)
        => Log.GetCompactName(value);

#if NET8_0_OR_GREATER
    [Test]
    public void should_use_custom_time_provider()
    {
        var timeProvider = new TestTimeProvider { Timestamp = TestTimeProvider.ExampleTimestamp };
        _log.UpdateConfiguration(_provider, ResolvedLoggerConfiguration.SingleAppender(LogLevel.Trace, timeProvider: timeProvider));

        _log.Config.TimeProvider.ShouldBeSameAs(timeProvider);
        _log.Info().Timestamp.ShouldBe(TestTimeProvider.ExampleTimestamp);
    }
#endif

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static string NoInline(string value)
        => value;

    public static T GetExampleValue<T>()
        => _exampleValues.OfType<T>().Single();

    [SuppressMessage("ReSharper", "RedundantCast")]
    private static readonly object[] _exampleValues =
    [
        // Try to provide an example for each ArgumentType
        "Foo",

        'x',
        true,

        (byte)42,
        (sbyte)-42,
        (short)-4242,
        (ushort)4242,
        (int)-42,
        (uint)42,
        (long)-424242,
        (ulong)42424242,
        (nint)(-42),
        (nuint)42,

        (float)1.23f,
        (double)1.23d,
        (decimal)1.23m,

        new Guid("97CFC1CD-D88E-4D41-B8F4-749A26AC5941"),
        new DateTime(2026, 12, 06, 20, 21, 42),
        new TimeSpan(0, 2, 45, 21, 250),
        new DateOnly(1985, 10, 31),
        new TimeOnly(20, 21, 42, 500),
        new DateTimeOffset(2026, 10, 31, 20, 21, 42, 500, TimeSpan.FromHours(2)),

        DayOfWeek.Friday
    ];
}
