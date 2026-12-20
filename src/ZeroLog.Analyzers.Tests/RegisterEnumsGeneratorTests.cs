using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;
using Shouldly;
using ZeroLog.Analyzers.Tests.Support;

namespace ZeroLog.Analyzers.Tests;

[TestFixture]
public class RegisterEnumsGeneratorTests
{
    [Test]
    public async Task should_generate_registrations_for_enum_overloads()
    {
        var result = await Verify(
            """
            using ZeroLog;

            namespace Test.Namespace;

            enum First { Value }
            enum Second { Value }

            class Container<T>
            {
                public enum Nested { Value }
            }

            class Example
            {
                private enum Private { Value }

                LogMessage Test(LogMessage log)
                    => log.AppendEnum(First.Value)
                          .AppendKeyValue("second", Second.Value)
                          .AppendEnum(Container<int>.Nested.Value)
                          .AppendEnum(Private.Value);

                void IgnoreUnrelated()
                    => Other.AppendEnum(System.DayOfWeek.Friday);
            }

            static class Other
            {
                public static void AppendEnum<T>(T value) { }
            }
            """
        );

        result.ShouldContain("global::ZeroLog.LogManager.RegisterEnum<global::Test.Namespace.Container<int>.Nested>();");
        result.ShouldContain("global::ZeroLog.LogManager.RegisterEnum<global::Test.Namespace.First>();");
        result.ShouldContain("global::ZeroLog.LogManager.RegisterEnum<global::Test.Namespace.Second>();");

        result.ShouldNotContain(nameof(DayOfWeek));
    }

    [Test]
    public async Task should_generate_module_initializer()
    {
        var result = await Verify(
            """
            using System;
            using ZeroLog;

            class Example
            {
                LogMessage Append(LogMessage log)
                    => log.AppendEnum(DayOfWeek.Friday);
            }
            """,
            referenceAssemblies: ReferenceAssemblies.NetStandard.NetStandard20
        );

        result.ShouldContain(nameof(DayOfWeek));
    }

    private static async Task<string> Verify([StringSyntax("csharp")] string source,
                                             ReferenceAssemblies? referenceAssemblies = null)
    {
        var parseOptions = new CSharpParseOptions(LanguageVersion.CSharp11);

        var compilation = CSharpCompilation.Create(
            "TestAssembly",
            [CSharpSyntaxTree.ParseText(source, parseOptions)],
            [
                .. await (referenceAssemblies ?? Global.NetReferenceAssemblies).ResolveAsync(null, CancellationToken.None),
                MetadataReference.CreateFromFile(typeof(LogManager).Assembly.Location)
            ],
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
        );

        compilation.GetDiagnostics().ShouldBeEmpty();

        var driver = CSharpGeneratorDriver.Create(
            [new RegisterEnumsGenerator().AsSourceGenerator()],
            parseOptions: parseOptions,
            optionsProvider: new AnalyzerConfigOptionsProviderMock
            {
                { "build_property.ZeroLogEnabledGenerators", "RegisterEnums" }
            }
        );

        var result = driver.RunGeneratorsAndUpdateCompilation(compilation, out var outputCompilation, out var diagnostics)
                           .GetRunResult();

        var syntaxTree = result.GeneratedTrees.ShouldHaveSingleItem();
        var generated = (await syntaxTree.GetTextAsync()).ToString();

        generated.ShouldMatchApproved(
            cfg => cfg.WithFileExtension(".cs")
                      .LocateTestMethodUsingAttribute<TestAttribute>()
        );

        diagnostics.ShouldBeEmpty();
        outputCompilation.GetDiagnostics().ShouldBeEmpty();

        return generated;
    }
}
