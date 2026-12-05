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
            _logMessage.Append("> ");

            AppendChain(_logMessage, new ValuesChain());
            AppendValue(_logMessage, "answer: ");
            AppendValue(_logMessage, 42m);
            AppendValue(_logMessage, 42);
            AppendEnumValue(_logMessage, DayOfWeek.Friday);

            _logMessage.Append('.');

            _logMessage.ToString().ShouldBe("> answer: 42, which is 0x2A on Friday.");
        }

        [Test]
        public void should_write_chain_with_nullable_values()
        {
            _logMessage.Append("> ");

            AppendChain(_logMessage, new NullableValuesChain());
            AppendValue(_logMessage, "answer: ");
            AppendValue(_logMessage, (decimal?)42m);
            AppendValue(_logMessage, (int?)42);
            AppendEnumValue(_logMessage, (DayOfWeek?)DayOfWeek.Friday);

            _logMessage.Append('.');

            _logMessage.ToString().ShouldBe("> answer: 42, which is 0x2A on Friday.");
        }

        [Test]
        public void should_write_null_append_chain_values()
        {
            _logMessage.Append("> ");

            AppendChain(_logMessage, new NullValuesChain());
            AppendValue(_logMessage, null);
            AppendValue<int>(_logMessage, null);
            AppendEnumValue<DayOfWeek>(_logMessage, null);

            _logMessage.Append('.');

            _logMessage.ToString().ShouldBe("> " + string.Concat(Enumerable.Repeat("null", 3)) + ".");
        }

        private abstract class TestChain() : LogMessage.InternalApi.Chain(LatestVersion);

        private sealed class ValuesChain : TestChain
        {
            protected override void Execute(ref ChainExecutionContext context)
            {
                context.ConsumeString();
                context.ConsumeValueType<decimal>();
                context.WriteString(", which is 0x");
                context.SetFormatString("X");
                context.ConsumeValueType<int>();
                context.WriteString(" on ");
                context.ConsumeEnum();
            }
        }

        private sealed class NullableValuesChain : TestChain
        {
            protected override void Execute(ref ChainExecutionContext context)
            {
                context.ConsumeString();
                context.ConsumeNullableValueType<decimal>();
                context.WriteString(", which is 0x");
                context.SetFormatString("X");
                context.ConsumeNullableValueType<int>();
                context.WriteString(" on ");
                context.ConsumeNullableEnum();
            }
        }

        private sealed class NullValuesChain : TestChain
        {
            protected override void Execute(ref ChainExecutionContext context)
            {
                context.ConsumeString();
                context.ConsumeNullableValueType<int>();
                context.ConsumeNullableEnum();
            }
        }
    }
}
