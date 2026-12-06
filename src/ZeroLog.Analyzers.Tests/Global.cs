using System.IO;
using System.Threading;
using System.Threading.Tasks;
using DiffEngine;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace ZeroLog.Analyzers.Tests;

[SetUpFixture]
public static class Global
{
    public static readonly ReferenceAssemblies NetReferenceAssemblies
#if ROSLYN5_0_OR_GREATER
        = new(
            "net11.0",
            new PackageIdentity("Microsoft.NETCore.App.Ref", "11.0.0"),
            Path.Combine("ref", "net11.0")
        );
#else
        = ReferenceAssemblies.Net.Net100;
#endif

    [OneTimeSetUp]
    public static async Task GlobalSetup()
    {
        DiffRunner.Disabled = true;

        await Task.WhenAll(
            ReferenceAssemblies.NetStandard.NetStandard20.ResolveAsync(null, CancellationToken.None),
            NetReferenceAssemblies.ResolveAsync(null, CancellationToken.None)
        );
    }
}
