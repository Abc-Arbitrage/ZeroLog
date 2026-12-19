#if ROSLYN5_0_OR_GREATER

using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using NUnit.Framework;
using Shouldly;
using ZeroLog.Analyzers.Tests.Support;

namespace ZeroLog.Analyzers.Tests;

[TestFixture]
public partial class AppendChainsInterceptorGeneratorTests
{
    [Test]
    public async Task should_generate_append_chains_interceptor()
    {
        await Verify(
            """
            using System;
            using ZeroLog;

            namespace Test.Namespace;

            class Example
            {
                LogMessage ChainWithInt(LogMessage log)
                    => log.Append("The answer is ").Append(42).Append(", as expected.");

                LogMessage ChainWithString(LogMessage log, string value)
                    => log.Append("The answer is ").Append(value).Append(", as expected.");

                LogMessage SingleAppend(LogMessage log)
                    => log.Append("Hello!");

                LogMessage Mergeable(LogMessage log)
                    => log.Append("Hello, ").Append("World!");

                LogMessage Null(LogMessage log)
                    => log.Append("Hello, ").Append((string)null);

                LogMessage Nullables(LogMessage log, int a, int? b)
                    => log.Append("Hello, ").Append(a).Append(", ").Append(b);

                LogMessage Enums(LogMessage log, DayOfWeek a, DayOfWeek? b)
                    => log.Append("Hello, ").AppendEnum(a).Append(", ").AppendEnum(b);

                LogMessage StartsWithInt(LogMessage log, int a, int? b)
                    => log.Append(a).Append("Hello, ").Append(a).Append(", ").Append(b);

                LogMessage Format(LogMessage log, int a, string format)
                    => log.Append("Hello, ").Append(a, "X").Append(a, format);

                LogMessage KeyValue(LogMessage log, int a, string key)
                    => log.Append("Hello")
                          .AppendKeyValue("Foo", "World")
                          .AppendKeyValue("Answer", 42)
                          .AppendKeyValue(key, 42);

                void InaccessiblePrivateEnum(LogMessage log)
                    => log.Append("Hello, ").AppendEnum(Private.SomeEnum.Foo);

                void InaccessibleGenericEnum(LogMessage log)
                    => log.Append("Hello, ").AppendEnum(Generic<int>.SomeEnum.Bar);

                private class Private
                {
                    public enum SomeEnum { Foo, Bar }
                }

                public class Generic<T>
                {
                    public enum SomeEnum { Foo, Bar }
                }
            }
            """
        );
    }

    private static async Task Verify([StringSyntax("csharp")] string source)
    {
        var parseOptions = CSharpParseOptions.Default
                                             .WithLanguageVersion(LanguageVersion.CSharp11)
                                             .WithFeatures([new("InterceptorsNamespaces", ZeroLogFacts.Namespaces.Generated)]);

        var compilation = CSharpCompilation.Create(
            "TestAssembly",
            [CSharpSyntaxTree.ParseText(source, parseOptions)],
            [
                .. await Global.NetReferenceAssemblies.ResolveAsync(null, CancellationToken.None),
                MetadataReference.CreateFromFile(typeof(LogManager).Assembly.Location)
            ],
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
        );

        compilation.GetDiagnostics().ShouldBeEmpty();

        var driver = CSharpGeneratorDriver.Create(
            [new AppendChainsInterceptorGenerator().AsSourceGenerator()],
            parseOptions: parseOptions,
            optionsProvider: new AnalyzerConfigOptionsProviderMock
            {
                { "build_property.ZeroLogEnabledGenerators", "AppendChains" }
            }
        );

        var result = driver.RunGeneratorsAndUpdateCompilation(compilation, out var outputCompilation, out var diagnostics)
                           .GetRunResult();

        var syntaxTree = result.GeneratedTrees.ShouldHaveSingleItem();
        var generated = (await syntaxTree.GetTextAsync()).ToString();

        generated.ShouldMatchApproved(
            cfg => cfg.WithFileExtension(".cs")
                      .LocateTestMethodUsingAttribute<TestAttribute>()
                      .WithScrubber(i => ScrubRegex.Replace(i, """InterceptsLocationAttribute(0, "...")"""))
        );

        diagnostics.ShouldBeEmpty();
        outputCompilation.GetDiagnostics().ShouldBeEmpty();
    }

    [GeneratedRegex("""InterceptsLocationAttribute\(\d+, "[^"]+"\)""")]
    private static partial Regex ScrubRegex { get; }
}

#endif
