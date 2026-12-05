using System;
using System.Linq;
using NUnit.Framework;
using Shouldly;
using ZeroLog.Configuration;
using ZeroLog.Formatting;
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

        [Test]
        public void should_handle_variable_keys_and_formats()
        {
            _logMessage.Append("> ");

            AppendChain(_logMessage, new VariableFormatsAndKeysChain());
            AppendValue(_logMessage, 10);
            AppendValue(_logMessage, "X");
            AppendValue(_logMessage, 42);
            AppendValue(_logMessage, 20);
            AppendValue(_logMessage, "Key");
            AppendValue(_logMessage, 30);
            AppendValue(_logMessage, 40);

            _logMessage.Append('.');

            var loggedMessage = new LoggedMessage(256, ZeroLogConfiguration.Default);
            loggedMessage.SetMessage(_logMessage);

            loggedMessage.ToString().ShouldBe("> 102A2040.");

            loggedMessage.KeyValues[0].TryGetValue(out int value).ShouldBeTrue();
            value.ShouldBe(30);
        }

        [Test]
        [TestCaseSource(nameof(GetSupportedValueTypes))]
        public void should_handle_value_type<T>()
            where T : unmanaged
        {
            _logMessage.Append("> ");
            AppendChain(_logMessage, new ValueTypeChain<T>());

            AppendValue(_logMessage, default(T));
            AppendValue(_logMessage, (T?)default(T));
            AppendValue(_logMessage, (T?)null);

            AppendValue(_logMessage, default(T));
            AppendValue(_logMessage, (T?)default(T));
            AppendValue(_logMessage, (T?)null);
            _logMessage.Append('.');

            var str = default(T).ToString();

            var loggedMessage = new LoggedMessage(256, ZeroLogConfiguration.Default);
            loggedMessage.SetMessage(_logMessage);

            loggedMessage.ToString().ShouldBe($"> -{str}-{str}-null-.");

            loggedMessage.KeyValues[0].Key.ShouldBe("Key");
            loggedMessage.KeyValues[0].ValueType.ShouldBe(typeof(T));
            loggedMessage.KeyValues[0].IsNull.ShouldBeFalse();
            loggedMessage.KeyValues[0].TryGetValue(out T value).ShouldBeTrue();
            value.ShouldBe(default);

            loggedMessage.KeyValues[1].Key.ShouldBe("NullableKey");
            loggedMessage.KeyValues[1].ValueType.ShouldBe(typeof(T));
            loggedMessage.KeyValues[1].IsNull.ShouldBeFalse();
            loggedMessage.KeyValues[1].TryGetValue(out T value2).ShouldBeTrue();
            value2.ShouldBe(default);

            loggedMessage.KeyValues[2].Key.ShouldBe("NullKey");
            loggedMessage.KeyValues[2].ValueType.ShouldBeNull();
            loggedMessage.KeyValues[2].IsNull.ShouldBeTrue();
        }

        public static TestCaseData[] GetSupportedValueTypes()
            => LogMetadata.ValueTypes.Select(i => new TestCaseData { TypeArgs = [Type.GetType($"System.{i.ArgumentType}")] }).ToArray();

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

        private sealed class VariableFormatsAndKeysChain : TestChain
        {
            protected override void Execute(ref ChainExecutionContext context)
            {
                context.ConsumeValueType<int>();
                context.ConsumeFormatString();
                context.ConsumeValueType<int>();
                context.ConsumeValueType<int>();
                context.ConsumeKeyString();
                context.ConsumeValueType<int>();
                context.ConsumeValueType<int>();
            }
        }

        private sealed class ValueTypeChain<T> : TestChain
            where T : unmanaged
        {
            protected override void Execute(ref ChainExecutionContext context)
            {
                context.WriteString("-");
                context.ConsumeValueType<T>();
                context.WriteString("-");
                context.ConsumeNullableValueType<T>();
                context.WriteString("-");
                context.ConsumeNullableValueType<T>();
                context.WriteString("-");

                context.SetKeyString("Key");
                context.ConsumeValueType<T>();
                context.SetKeyString("NullableKey");
                context.ConsumeNullableValueType<T>();
                context.SetKeyString("NullKey");
                context.ConsumeNullableValueType<T>();
            }
        }
    }
}
