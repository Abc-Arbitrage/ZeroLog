using System;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace ZeroLog;

/// <summary>
/// The entry point of ZeroLog.
/// </summary>
[SuppressMessage("ReSharper", "PartialTypeWithSinglePart")]
public sealed partial class LogManager
{
    private static readonly ConcurrentDictionary<string, Log> _loggers = new();

    /// <summary>
    /// Returns a logger for the given type.
    /// </summary>
    /// <remarks>
    /// The logger name will be the full name of the type.
    /// </remarks>
    /// <typeparam name="T">The type.</typeparam>
    public static Log GetLogger<T>()
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
        => GetLogger(typeof(T));

    /// <summary>
    /// Returns a logger for the given type.
    /// </summary>
    /// <remarks>
    /// The logger name will be the full name of the type.
    /// </remarks>
    /// <param name="type">The type.</param>
    public static Log GetLogger(Type type)
        => GetLogger(type.FullName!);

    /// <summary>
    /// Returns a logger for the given name.
    /// </summary>
    /// <param name="name">The logger name.</param>
    public static partial Log GetLogger(string name);

    /// <summary>
    /// Registers an enum type.
    /// Member names will be used when formatting the message (instead of numeric values).
    /// </summary>
    /// <param name="enumType">The enum type.</param>
    public static partial void RegisterEnum([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] Type enumType);

    /// <summary>
    /// Registers an enum type.
    /// Member names will be used when formatting the message (instead of numeric values).
    /// </summary>
    /// <typeparam name="T">The enum type.</typeparam>
    public static partial void RegisterEnum<T>()
        where T : struct, Enum;

    /// <summary>
    /// Registers all enum types from the given assembly.
    /// Member names will be used when formatting the message (instead of numeric values).
    /// </summary>
    /// <param name="assembly">The assembly.</param>
    /// <exception cref="ArgumentNullException"><paramref name="assembly"/> was null.</exception>
    [UnconditionalSuppressMessage("AssemblyLoadTrimming", "IL2072", Justification = "Native values can be printed instead of strings.")]
    public static partial void RegisterAllEnumsFrom(Assembly assembly);

#if NETSTANDARD

    public static partial Log GetLogger(string name)
        => _loggers.GetOrAdd(name, static n => new Log(n));

    public static partial void RegisterEnum(Type enumType) { }
    public static partial void RegisterEnum<T>() where T : struct, Enum { }
    public static partial void RegisterAllEnumsFrom(Assembly assembly) { }

#endif

    internal static bool IsLoggerRegistered(string name)
        => _loggers.ContainsKey(name);
}
