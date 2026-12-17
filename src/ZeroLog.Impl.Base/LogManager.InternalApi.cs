using System;
using System.ComponentModel;

namespace ZeroLog;

#pragma warning disable CS1591

partial class LogManager
{
    /// <summary>
    /// This class is for internal use only and should not be used directly by users.
    /// It may cause breaking changes or be removed in future versions without notice.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static partial class InternalApi
    {
        public static partial void OnInitialization(Action<InitializationContext> action);

        public struct InitializationContext;

#if NETSTANDARD
        public static partial void OnInitialization(Action<InitializationContext> action) { }
#endif
    }
}
