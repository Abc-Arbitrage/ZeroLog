#if ROSLYN5_0_OR_GREATER

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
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

            #nullable enable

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
                    => log.Append("Hello, ").Append((string)null!);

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

                LogMessage Exceptions(LogMessage log)
                    => log.WithException(new Exception("Foo"))
                          .Append("Hello,")
                          .WithException(new Exception("Bar"))
                          .Append(" ")
                          .WithException(new Exception("Baz"))
                          .Append("World!")
                          .WithException(new Exception("Oops"));
            }
            """
        );
    }

    [Test]
    public async Task should_respect_accessibility()
    {
        var result = await Verify(
            """
            using ZeroLog;

            namespace Test.Namespace;

            #nullable enable

            class Example
            {
                void AccessibleGenericEnum(LogMessage log)
                    => log.Append("Accessible").AppendEnum(Generic<int?[,]?>.SomeEnum.Bar);

                void AccessibleGenericTupleEnum(LogMessage log)
                    => log.Append("Accessible").AppendEnum(Generic<(int Foo, string Bar)>.SomeEnum.Bar);

                void InaccessiblePrivateEnum(LogMessage log)
                    => log.Append("Inaccessible").AppendEnum(Private.SomeEnum.Foo);

                void InaccessibleGenericEnum<T>(LogMessage log)
                    => log.Append("Inaccessible").AppendEnum(Generic<T>.SomeEnum.Bar);

                void InaccessiblePrivateGenericEnum(LogMessage log)
                    => log.Append("Inaccessible").AppendEnum(Generic<Private>.SomeEnum.Bar);

                void InaccessibleGenericTupleEnum(LogMessage log)
                    => log.Append("Inaccessible").AppendEnum(Generic<(int Foo, Private Bar)>.SomeEnum.Bar);

                void InaccessibleGenericNestedEnum<T>(LogMessage log)
                    => log.Append("Inaccessible").AppendEnum(Generic<T>.Nested<int>.SomeEnum.Bar);

                void InaccessibleGenericNestedEnum2<T>(LogMessage log)
                    => log.Append("Inaccessible").AppendEnum(Generic<int>.Nested<T>.SomeEnum.Bar);

                private class Private
                {
                    public enum SomeEnum { Foo, Bar }
                }

                public class Generic<T>
                {
                    public enum SomeEnum { Foo, Bar }

                    public class Nested<U>
                    {
                        public enum SomeEnum { Foo, Bar }
                    }
                }
            }
            """
        );

        result.ShouldNotContain("Inaccessible");
    }

    [Test]
    public async Task should_intercept_closed_generic_types_with_escaped_names()
    {
        var generated = await GenerateSource(
            """
            using ZeroLog;

            namespace @namespace;

            class @class
            {
                public class @if<T>
                {
                    public enum @enum { Foo }
                }

                LogMessage Test(LogMessage log)
                    => log.Append("Hello").AppendEnum(@if<int>.@enum.Foo);
            }
            """
        );

        generated.ShouldContain("global::@namespace.@class.@if<int>.@enum value");
    }

    [Test]
    public async Task should_only_intercept_aliased_type_arguments_when_globally_visible([Values("empty", "global", "library", "both")] string aliasesValue)
    {
        var library = CSharpCompilation.Create(
            "AliasedLibrary",
            [CSharpSyntaxTree.ParseText("namespace AliasedLibrary { public class Argument { } }")],
            await Global.NetReferenceAssemblies.ResolveAsync(null, CancellationToken.None),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
        );

        using var stream = new MemoryStream();
        library.Emit(stream).Success.ShouldBeTrue();

        var reference = MetadataReference.CreateFromImage(
            stream.ToArray(),
            new MetadataReferenceProperties(aliases: aliasesValue switch
                {
                    "empty"   => [],
                    "global"  => ["global"],
                    "library" => ["library"],
                    "both"    => ["global", "library"],
                    _         => throw new ArgumentOutOfRangeException(nameof(aliasesValue))
                }
            )
        );

        var generated = await GenerateSource(
            $$"""
            {{(aliasesValue is "library" ? "extern alias library;" : "")}}

            using ZeroLog;

            class Example
            {
                public class Generic<T>
                {
                    public enum SomeEnum { Foo, Bar }
                }

                LogMessage Closed(LogMessage log)
                    => log.Append("closed").AppendEnum(Generic<int>.SomeEnum.Foo);

                LogMessage Aliased(LogMessage log)
                    => log.Append("aliased").AppendEnum(Generic<{{(aliasesValue is "library" ? "library" : "global")}}::AliasedLibrary.Argument>.SomeEnum.Foo);
            }
            """,
            reference
        );

        generated.ShouldContain("global::Example.Generic<int>.SomeEnum value");

        if (aliasesValue is "empty" or "global")
            generated.ShouldContain("global::Example.Generic<global::AliasedLibrary.Argument>.SomeEnum value");
        else
            generated.ShouldNotContain("AliasedLibrary.Argument");
    }

    private static async Task<string> Verify([StringSyntax("csharp")] string source)
    {
        var generated = await GenerateSource(source);

        generated.ShouldMatchApproved(
            cfg => cfg.WithFileExtension(".cs")
                      .LocateTestMethodUsingAttribute<TestAttribute>()
                      .WithScrubber(i => ScrubRegex.Replace(i, """InterceptsLocationAttribute(0, "...")"""))
        );

        return generated;
    }

    private static async Task<string> GenerateSource([StringSyntax("csharp")] string source,
                                                     params IEnumerable<MetadataReference> additionalReferences)
    {
        var parseOptions = CSharpParseOptions.Default
                                             .WithLanguageVersion(LanguageVersion.CSharp11)
                                             .WithFeatures([new("InterceptorsNamespaces", ZeroLogFacts.Namespaces.Generated)]);

        var compilation = CSharpCompilation.Create(
            "TestAssembly",
            [CSharpSyntaxTree.ParseText(source, parseOptions)],
            [
                .. await Global.NetReferenceAssemblies.ResolveAsync(null, CancellationToken.None),
                MetadataReference.CreateFromFile(typeof(LogManager).Assembly.Location),
                .. additionalReferences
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

        diagnostics.ShouldBeEmpty();
        outputCompilation.GetDiagnostics().ShouldBeEmpty();

        return generated;
    }

    [GeneratedRegex("""InterceptsLocationAttribute\(\d+, "[^"]+"\)""")]
    private static partial Regex ScrubRegex { get; }
}

#endif
