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
public class RegisterEnumsGenerator : SourceGeneratorBase
{
    private const string _generatorName = "RegisterEnums";

    public override void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var appendMethods = context.SyntaxProvider
                                   .CreateSyntaxProvider(AppendSyntaxPredicate, AppendSyntaxTransform)
                                   .WhereNotNull();

#if ROSLYN_5_0_OR_GREATER
        var interpolations = context.SyntaxProvider
                                    .CreateSyntaxProvider(InterpolationSyntaxPredicate, InterpolationSyntaxTransform)
                                    .SelectMany(static (i, _) => i);
#endif

        var inputData = appendMethods.Collect()
#if ROSLYN_5_0_OR_GREATER
                                     .Combine(interpolations.Collect())
                                     .Select(static (pair, _) => pair.Left.Concat(pair.Right).ToImmutableHashSet(StringComparer.Ordinal))
                                     .WithComparer(ImmutableHashSetComparer<string>.Instance)
#else
                                     .Select(static (items, _) => items.ToImmutableHashSet(StringComparer.Ordinal))
#endif
                                     .Combine(context.IsGeneratorEnabled(_generatorName))
                                     .EmptyIfFalse()
                                     .Combine(context.CompilationProvider.Select(GetCompilationInfo))
                                     .Select(ToInputData);

        context.RegisterImplementationSourceOutput(
            inputData,
            static (context, inputData) =>
            {
                var (enumNames, compilationInfo) = inputData;

                if (enumNames.Count == 0)
                    return;

                context.AddSource(
                    "RegisterEnums.g.cs",
                    new Generator().Generate(enumNames, compilationInfo.HasModuleInitializer)
                );
            }
        );
    }

    private static CompilationInfo GetCompilationInfo(Compilation compilation, CancellationToken cancellationToken)
    {
        // C# 11 is required for file-scoped types
        var isSupported = compilation is CSharpCompilation { LanguageVersion: >= (LanguageVersion)1100 }
                          && compilation.GetTypeByMetadataName(FullTypeNames.LogManager) is { } logManagerType
                          && logManagerType.GetMembers(MethodNames.RegisterEnum) is not []
                          && compilation.GetTypeByMetadataName(MetadataNames.LogManagerInternalApi) is { } internalApiType
                          && internalApiType.GetMembers(MethodNames.InternalApi.OnInitialization) is [IMethodSymbol { Parameters.Length: 1 }];

        if (!isSupported)
            return new CompilationInfo { IsGeneratorSupported = false };

        var hasModuleInitializer = compilation.GetTypeByMetadataName("System.Runtime.CompilerServices.ModuleInitializerAttribute") is not null;

        return new CompilationInfo(isSupported, hasModuleInitializer);
    }

    private static InputData ToInputData((ImmutableHashSet<string> EnumNames, CompilationInfo CompilationInfo) item, CancellationToken _)
    {
        var (enumNames, compilationInfo) = item;

        if (!compilationInfo.IsGeneratorSupported)
            return new InputData(ImmutableHashSet<string>.Empty, compilationInfo);

        return new InputData(enumNames, compilationInfo);
    }

    private static bool AppendSyntaxPredicate(SyntaxNode node, CancellationToken cancellationToken)
        => node.IsKind(SyntaxKind.InvocationExpression) && node is InvocationExpressionSyntax
        {
            InvokedMethodName: MethodNames.AppendEnum or MethodNames.AppendKeyValue
        };

    private static string? AppendSyntaxTransform(GeneratorSyntaxContext context, CancellationToken cancellationToken)
    {
        if (context.SemanticModel.GetOperation(context.Node, cancellationToken) is not IInvocationOperation invocation)
            return null;

        if (invocation.TargetMethod is not
            {
                IsStatic: false,
                IsGenericMethod: true,
                Name: MethodNames.AppendEnum or MethodNames.AppendKeyValue,
                ContainingType:
                {
                    Name: ShortTypeNames.LogMessage,
                    ContainingType: null,
                    ContainingNamespace: { Name: Namespaces.ZeroLog, ContainingNamespace.IsGlobalNamespace: true }
                },
                TypeArguments:
                [
                    INamedTypeSymbol { TypeKind: TypeKind.Enum } enumType
                ]
            })
        {
            return null;
        }

        return enumType.CanReferenceFromGeneratedCode(context.SemanticModel.Compilation)
            ? enumType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)
            : null;
    }

#if ROSLYN_5_0_OR_GREATER
    private static bool InterpolationSyntaxPredicate(SyntaxNode node, CancellationToken cancellationToken)
        => node.IsKind(SyntaxKind.InvocationExpression)
           && node is InvocationExpressionSyntax { InvokedMethodName: { } methodName }
           && (methodName is MethodNames.Append || IsLogLevelName(methodName));

    private static ImmutableArray<string> InterpolationSyntaxTransform(GeneratorSyntaxContext context, CancellationToken cancellationToken)
    {
        if (context.SemanticModel.GetOperation(context.Node, cancellationToken) is not IInvocationOperation invocation)
            return ImmutableArray<string>.Empty;

        if (invocation is not
            {
                TargetMethod:
                {
                    IsStatic: false,
                    IsGenericMethod: false,
                    Name: { } methodName,
                    ContainingType:
                    {
                        Name: ShortTypeNames.LogMessage,
                        ContainingType: null,
                        ContainingNamespace: { Name: Namespaces.ZeroLog, ContainingNamespace.IsGlobalNamespace: true }
                    },
                    Parameters.Length: 1
                },
                Arguments: [{ Value: IInterpolatedStringOperation interpolation }]
            }
           )
        {
            return ImmutableArray<string>.Empty;
        }

        if (methodName is not MethodNames.Append && !IsLogLevelName(methodName))
            return ImmutableArray<string>.Empty;

        var enumNames = ImmutableArray.CreateBuilder<string>();

        foreach (var part in interpolation.Parts)
        {
            if (part is IInterpolatedStringAppendOperation
                {
                    AppendCall: IInvocationOperation
                    {
                        TargetMethod:
                        {
                            Name: "AppendFormatted",
                            TypeArguments:
                            [
                                INamedTypeSymbol { TypeKind: TypeKind.Enum } enumType
                            ]
                        }
                    }
                }
                && enumType.CanReferenceFromGeneratedCode(context.SemanticModel.Compilation)
               )
            {
                enumNames.Add(enumType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat));
            }
        }

        return enumNames.ToImmutable();
    }
#endif

    private readonly record struct CompilationInfo(
        bool IsGeneratorSupported,
        bool HasModuleInitializer
    );

    private readonly record struct InputData(
        ImmutableHashSet<string> EnumNames,
        CompilationInfo CompilationInfo
    )
    {
        public bool Equals(InputData other)
            => EnumNames.SetEquals(other.EnumNames ?? ImmutableHashSet<string>.Empty)
               && CompilationInfo.Equals(other.CompilationInfo);

        public override int GetHashCode()
        {
            var hash = CompilationInfo.GetHashCode();

            if (EnumNames is { } enumNames)
                foreach (var i in enumNames)
                    hash ^= StringComparer.Ordinal.GetHashCode(i);

            return hash;
        }
    }

    private sealed class Generator : GeneratorBase
    {
        public string Generate(IEnumerable<string> enumNames, bool hasModuleInitializerAttribute)
        {
            _writer.Clear();

            AppendHeader(hasModuleInitializerAttribute);

            using (_writer.WriteBlock($"namespace {Namespaces.Generated}"))
            using (_writer.WriteBlock("file static class RegisterEnums"))
            {
                GenerateRegistrations(enumNames.OrderBy(static i => i, StringComparer.Ordinal));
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

        private void GenerateRegistrations(IEnumerable<string> enumNames)
        {
            AppendModuleInitializer();

            using (WriteInitializationMethodBlock())
            {
                using (_writer.WriteBlock("try"))
                {
                    foreach (var enumName in enumNames)
                        _writer.AppendLine($"global::{FullTypeNames.LogManager}.{MethodNames.RegisterEnum}<{enumName}>();");
                }

                using (_writer.WriteBlock("catch"))
                {
                    _writer.AppendLine("// Ignore exceptions during initialization, this is only an optimization.");
                }
            }
        }
    }
}
