using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using ZeroLog.Analyzers.Support;
using static ZeroLog.Analyzers.ZeroLogFacts;

namespace ZeroLog.Analyzers;

[Generator(LanguageNames.CSharp)]
public sealed class LoggerWarmupGenerator : SourceGeneratorBase
{
    private const string _generatorName = "LoggerWarmup";

    public override void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var inputData = context.SyntaxProvider
                               .CreateSyntaxProvider(SyntaxPredicate, SyntaxTransform)
                               .WhereNotNull()
                               .Collect()
                               .Combine(context.IsGeneratorEnabled(_generatorName))
                               .EmptyIfFalse()
                               .Combine(context.CompilationProvider.Select(GetCompilationInfo))
                               .Select(ToInputData);

        context.RegisterImplementationSourceOutput(
            inputData,
            static (context, inputData) =>
            {
                var (loggerNames, compilationInfo) = inputData;

                if (loggerNames.Count == 0)
                    return;

                context.AddSource(
                    "LoggerWarmup.g.cs",
                    new Generator().Generate(loggerNames, compilationInfo.HasModuleInitializer)
                );
            }
        );
    }

    private static CompilationInfo GetCompilationInfo(Compilation compilation, CancellationToken cancellationToken)
    {
        // C# 11 is required for file-scoped types
        var isSupported = compilation is CSharpCompilation { LanguageVersion: >= (LanguageVersion)1100 }
                          && compilation.GetTypeByMetadataName(MetadataNames.LogManagerInternalApi) is { } internalApiType
                          && internalApiType.GetMembers(MethodNames.InternalApi.OnInitialization) is [IMethodSymbol { Parameters.Length: 1 }];

        if (!isSupported)
            return new CompilationInfo { IsGeneratorSupported = false };

        var hasModuleInitializer = compilation.GetTypeByMetadataName("System.Runtime.CompilerServices.ModuleInitializerAttribute") is not null;

        return new CompilationInfo(isSupported, hasModuleInitializer);
    }

    private static InputData ToInputData((ImmutableArray<string> LoggerNames, CompilationInfo CompilationInfo) item, CancellationToken _)
    {
        var (loggerNames, compilationInfo) = item;

        if (!compilationInfo.IsGeneratorSupported)
            return new InputData(ImmutableHashSet<string>.Empty, compilationInfo);

        return new InputData(
            loggerNames.ToImmutableHashSet(StringComparer.Ordinal),
            compilationInfo
        );
    }

    private static bool SyntaxPredicate(SyntaxNode node, CancellationToken cancellationToken)
        => node.IsKind(SyntaxKind.InvocationExpression) && node is InvocationExpressionSyntax { InvokedMethodName: MethodNames.GetLogger };

    private static string? SyntaxTransform(GeneratorSyntaxContext context, CancellationToken cancellationToken)
    {
        if (context.SemanticModel.GetOperation(context.Node, cancellationToken) is not IInvocationOperation invocation)
            return null;

        if (invocation.TargetMethod is not
            {
                IsStatic: true,
                Name: MethodNames.GetLogger,
                ContainingType:
                {
                    Name: ShortTypeNames.LogManager,
                    ContainingType: null,
                    ContainingNamespace: { Name: Namespaces.ZeroLog, ContainingNamespace.IsGlobalNamespace: true }
                }
            } method)
        {
            return null;
        }

        switch (method.Parameters.Length)
        {
            case 0:
                if (method is { IsGenericMethod: true, TypeArguments.Length: 1 })
                    return GetFullName(method.TypeArguments[0]);

                break;

            case 1:
                var parameter = method.Parameters[0];
                var argument = invocation.Arguments.FirstOrDefault();

                if (parameter.Type.SpecialType == SpecialType.System_String)
                    return argument?.Value.ConstantValue is { HasValue: true, Value: string name } ? name : null;

                if (argument?.Value is ITypeOfOperation typeOf)
                    return GetFullName(typeOf.TypeOperand);

                break;
        }

        return null;
    }

    private static string? GetFullName(ITypeSymbol typeSymbol)
    {
        if (typeSymbol is INamedTypeSymbol type)
        {
            if (type.ContainingType is { } containingType)
            {
                return GetFullName(containingType) is { } containingTypeName
                    ? $"{containingTypeName}+{type.MetadataName}"
                    : null;
            }

            var ns = type.ContainingNamespace;

            return ns.IsGlobalNamespace
                ? type.MetadataName
                : $"{ns.ToDisplayString()}.{type.MetadataName}";
        }

        return null;
    }

    private readonly record struct CompilationInfo(
        bool IsGeneratorSupported,
        bool HasModuleInitializer
    );

    private readonly record struct InputData(
        ImmutableHashSet<string> LoggerNames,
        CompilationInfo CompilationInfo
    )
    {
        public bool Equals(InputData other)
            => LoggerNames.SetEquals(other.LoggerNames ?? ImmutableHashSet<string>.Empty)
               && CompilationInfo.Equals(other.CompilationInfo);

        public override int GetHashCode()
        {
            var hash = CompilationInfo.GetHashCode();

            if (LoggerNames is { } loggerNames)
                foreach (var i in loggerNames)
                    hash ^= StringComparer.Ordinal.GetHashCode(i);

            return hash;
        }
    }

    private sealed class Generator : GeneratorBase
    {
        public string Generate(IEnumerable<string> loggerNames, bool hasModuleInitializerAttribute)
        {
            _writer.Clear();

            AppendHeader(hasModuleInitializerAttribute);

            using (_writer.WriteBlock($"namespace {Namespaces.Generated}"))
            using (_writer.WriteBlock("file static class LoggerWarmup"))
            {
                GenerateInitialization(loggerNames.OrderBy(static i => i, StringComparer.Ordinal));
            }

            return _writer.ToString();
        }

        private void AppendHeader(bool hasModuleInitializerAttribute)
        {
            AppendCommonHeader(_generatorName);

            if (!hasModuleInitializerAttribute)
            {
                using (_writer.WriteBlock("namespace System.Runtime.CompilerServices"))
                {
                    AppendModuleInitializerAttribute();
                }

                _writer.AppendLine();
            }
        }

        private void GenerateInitialization(IEnumerable<string> loggerNames)
        {
            AppendModuleInitializer();

            using (WriteInitializationMethodBlock())
            {
                using (_writer.WriteBlock("try"))
                {
                    foreach (var loggerName in loggerNames)
                        _writer.AppendLine($"Warmup({SymbolDisplay.FormatLiteral(loggerName, true)});");
                }

                using (_writer.WriteBlock("catch"))
                {
                    _writer.AppendLine("// Ignore exceptions during initialization, this is only an optimization.");
                }

                _writer.AppendLine(
                    $"""

                    return;

                    static void Warmup(string loggerName)
                        => _ = global::{FullTypeNames.LogManager}.{MethodNames.GetLogger}(loggerName);
                    """
                );
            }
        }
    }
}
