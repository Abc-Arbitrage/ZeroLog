using System;
using System.Diagnostics.CodeAnalysis;
using ZeroLog.Appenders;
using ZeroLog.Configuration;

namespace ZeroLog.Analyzers.Tests.Integration;

public static class Program
{
    private static readonly Log _logger = LogManager.GetLogger(typeof(Program));

    private static int Answer => 42;
    private static string HexFormatString => "X";
    private static SomeEnum EnumAnswer => SomeEnum.FortyTwo;

    private static void Main()
    {
        using var logs = InitLogger();

        // Example log statements to verify that the analyzer code fixes work as expected in the IDE.

        _logger.Info("Hello, World!");

        _logger.Info(
            "Hello, World!",
            new Exception("Oops")
        );

        // -----

        _logger.Info()
               .Append("Hello,")
               .Append(' ')
               .Append("World!")
               .Log();

        _logger.Info()
               .WithException(new Exception("Oops"))
               .Append("Hello,")
               .WithException(new Exception("Oops"))
               .Append(' ')
               .WithException(new Exception("Oops"))
               .Append("World!")
               .WithException(new Exception("Oops"))
               .Log();

        // Append chains tests

        _logger.Info()
               .Append("The answer is ")
               .Append(Answer)
               .Append(", as expected.")
               .Append(" Other forms:")
               .Append(' ')
               .Append(Answer.ToString())
               .Append(", ")
               .Append((int?)Answer)
               .Append(", ")
               .Append((double)Answer)
               .Append(", ")
               .Append((double?)Answer)
               .Append(", ")
               .Append("0x")
               .Append(Answer, "X")
               .WithException(new Exception("Oops"))
               .Append(", 0x")
               .Append(Answer, HexFormatString)
               .Append(", enums: ")
               .AppendEnum(SomeEnum.FortyTwo)
               .Append(", ")
               .AppendEnum((SomeEnum?)SomeEnum.FortyTwo)
               .Append(", ")
               .AppendEnum(EnumAnswer)
               .Append(", ")
               .AppendEnum((SomeEnum?)EnumAnswer)
               .Append(". A non-answer is: ")
               .Append(default(string))
               .AppendKeyValue("Answer", Answer)
               .AppendKeyValue("NullableAnswer", (int?)Answer)
               .AppendKeyValue("ConstAnswer", 42)
               .AppendKeyValue("ConstNullableAnswer", (int?)42)
               .AppendKeyValue("StringAnswer", Answer.ToString())
               .AppendKeyValue("ConstStringAnswer", "42")
               .AppendKeyValue("EnumAnswer", EnumAnswer)
               .AppendKeyValue("NullableEnumAnswer", (SomeEnum?)EnumAnswer)
               .AppendKeyValue("ConstEnumAnswer", SomeEnum.FortyTwo)
               .AppendKeyValue("ConstNullableEnumAnswer", (SomeEnum?)SomeEnum.FortyTwo)
               .Log();

        // -----

        Trivia();
        LoggerWarmup();
        Generic<int>();

        _logger.Info("END");
    }

    private static void Trivia()
    {
        // @formatter:off

        /* 01 */ _logger.Info /* 02 */ (   /* 03 */             // 04
        /* 05 */     "Hello, World!"       /* 06 */ , /* 07 */  // 08
        /* 09 */     new Exception("Oops") /* 10 */             // 11
        /* 12 */ ) /* 13 */ ; /* 14 */                          // 15

        /* 01 */ _logger.Info /* 02 */ (   /* 03 */             // 04
        /* 05 */     "Hello, World!"       /* 06 */ , /* 07 */  // 08
        /* 09 */     new Exception("Oops") /* 10 */             // 11
        /* 12 */ ) /* 13 */ ; /* 14 */                          // 15

        // -----

        /* 01 */ _logger.Info /* 02 */ ( /* 03 */ ) /* 04 */                                // 05
        /* 06 */        .Append( /* 07 */ "Hello, World!" /* 08 */ ) /* 09 */               // 10
        /* 11 */        .WithException( /* 12 */ new Exception("Oops") /* 13 */ ) /* 14 */  // 15
        /* 16 */        .Log( /* 17 */ ) /* 18 */; /* 19 */                                 // 20

        /* 01 */ _logger.Info /* 02 */ ( /* 03 */ ) /* 04 */                                // 05
        /* 06 */        .Append( /* 07 */ "Hello, World!" /* 08 */ ) /* 09 */               // 10
        /* 11 */        .WithException( /* 12 */ new Exception("Oops") /* 13 */ ) /* 14 */  // 15
        /* 16 */        .Log( /* 17 */ ) /* 18 */; /* 19 */                                 // 20

        // @formatter:on
    }

    private static void LoggerWarmup()
    {
        _ = LogManager.GetLogger(typeof(DateTime));
        _ = LogManager.GetLogger<TimeSpan>();
        _ = LogManager.GetLogger(@"Logger""From""String");

        _ = LogManager.GetLogger(typeof(NestedType));
        _ = LogManager.GetLogger(typeof(NestedType.DeeperNestedType));
    }

    private static void Generic<T>()
    {
        _logger.Info()
               .Append("Hello")
               .AppendEnum(DayOfWeek.Friday)
               .AppendEnum(SomeEnum.FortyTwo)
               .AppendEnum(GenericClass<int>.GenericEnum.None)
               .AppendEnum(GenericClass<T>.GenericEnum.Some)
               .AppendEnum(PrivateGenericClass<string>.PrivateGenericEnum.None)
               .AppendEnum(PrivateGenericClass<T>.PrivateGenericEnum.PrivateSome)
               .Log();
    }

    private static IDisposable InitLogger()
    {
        LogManager.RegisterEnum<SomeEnum>();

        return LogManager.Initialize(new ZeroLogConfiguration
        {
            LogMessageStringCapacity = 256,
            LogMessageBufferSize = 4096,
            RootLogger = { Appenders = { new ConsoleAppender { ColorOutput = false } } }
        });
    }

    private class NestedType
    {
        public class DeeperNestedType;
    }

    internal enum SomeEnum
    {
        None,
        FortyTwo = 42
    }

    internal static class GenericClass<T>
    {
        internal enum GenericEnum
        {
            None,
            Some
        }
    }

    private static class PrivateGenericClass<T>
    {
        internal enum PrivateGenericEnum
        {
            None,
            PrivateSome
        }
    }
}
