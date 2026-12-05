using System;
using System.Linq;
using NUnit.Framework;
using Shouldly;
using static ZeroLog.LogMessage.InternalApi.Chain;

namespace ZeroLog.Tests;

partial class LogMessageTests
{
    public class ChainTests : LogMessageTests
    {
        static ChainTests()
        {
            LogManager.RegisterEnum<DayOfWeek>();
        }

        [Test]
        public void should_write_chain_with_values()
        {
            AppendChain(_logMessage, new ValuesChain());
            AppendValue(_logMessage, "answer: ");
            AppendValue(_logMessage, 42m);
            AppendValue(_logMessage, 42);
            AppendEnumValue(_logMessage, DayOfWeek.Friday);
            _logMessage.Append('.');

            _logMessage.ToString().ShouldBe("answer: 42, which is 0x2A on Friday.");
        }

        [Test]
        public void should_write_chain_with_nullable_values()
        {
            AppendChain(_logMessage, new NullableValuesChain());
            AppendValue(_logMessage, "answer: ");
            AppendValue(_logMessage, (decimal?)42m);
            AppendValue(_logMessage, (int?)42);
            AppendEnumValue(_logMessage, (DayOfWeek?)DayOfWeek.Friday);
            _logMessage.Append('.');

            _logMessage.ToString().ShouldBe("answer: 42, which is 0x2A on Friday.");
        }

        [Test]
        public void should_write_null_append_chain_values()
        {
            AppendChain(_logMessage, new NullValuesChain());
            AppendValue(_logMessage, null);
            AppendValue<int>(_logMessage, null);
            AppendEnumValue<DayOfWeek>(_logMessage, null);
            _logMessage.Append('.');

            _logMessage.ToString().ShouldBe(string.Join(string.Empty, Enumerable.Repeat("null", 3)) + ".");
        }

        private abstract class TestChain() : LogMessage.InternalApi.Chain(LatestVersion);

        private sealed class ValuesChain : TestChain
        {
            protected override void Execute(ref ChainExecutionContext context)
            {
                context.OutputString();
                context.OutputValueType<decimal>();
                context.OutputString(", which is 0x");
                context.SetFormatString("X");
                context.OutputValueType<int>();
                context.OutputString(" on ");
                context.OutputEnum();
            }
        }

        private sealed class NullableValuesChain : TestChain
        {
            protected override void Execute(ref ChainExecutionContext context)
            {
                context.OutputString();
                context.OutputNullableValueType<decimal>();
                context.OutputString(", which is 0x");
                context.SetFormatString("X");
                context.OutputNullableValueType<int>();
                context.OutputString(" on ");
                context.OutputNullableEnum();
            }
        }

        private sealed class NullValuesChain : TestChain
        {
            protected override void Execute(ref ChainExecutionContext context)
            {
                context.OutputString();
                context.OutputNullableValueType<int>();
                context.OutputNullableEnum();
            }
        }
    }
}
