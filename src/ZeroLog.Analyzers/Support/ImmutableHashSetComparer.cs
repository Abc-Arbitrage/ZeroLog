using System.Collections.Generic;
using System.Collections.Immutable;

namespace ZeroLog.Analyzers.Support;

internal class ImmutableHashSetComparer<T> : IEqualityComparer<ImmutableHashSet<T>>
{
    public static ImmutableHashSetComparer<T> Instance { get; } = new();

    private ImmutableHashSetComparer()
    { }

    public bool Equals(ImmutableHashSet<T>? x, ImmutableHashSet<T>? y)
    {
        if (ReferenceEquals(x, y))
            return true;

        if (x is null || y is null)
            return false;

        return x.SetEquals(y);
    }

    public int GetHashCode(ImmutableHashSet<T>? obj)
    {
        if (obj is null)
            return 0;

        var hash = 0;

        foreach (var item in obj)
            hash ^= obj.KeyComparer.GetHashCode(item);

        return hash;
    }
}
