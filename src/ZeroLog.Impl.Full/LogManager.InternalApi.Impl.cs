using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace ZeroLog;

#pragma warning disable CS1591

partial class LogManager
{
    private static readonly List<Action<InternalApi.InitializationContext>> _initializationActions = new();

    partial class InternalApi
    {
        public static partial void OnInitialization(Action<InitializationContext> action)
        {
            lock (_initializationActions)
            {
                _initializationActions.Add(action);
            }

            // Execute the action immediately if the LogManager has already been initialized
            _staticLogManager?.InvokeInitializationActions();
        }
    }

    [SuppressMessage("Performance", "CA1822")]
    internal void InvokeInitializationActions()
    {
        lock (_initializationActions)
        {
            if (_initializationActions.Count == 0)
                return;

            var context = new InternalApi.InitializationContext();

            // Handle cases where running actions adds new actions
            while (_initializationActions.Count > 0)
            {
                var actions = _initializationActions.ToArray();
                _initializationActions.Clear();

                foreach (var action in actions)
                {
                    try
                    {
                        action.Invoke(context);
                    }
                    catch (Exception ex)
                    {
                        ReportInternalError("ZeroLog initialization action failed:", ex);
                    }
                }
            }
        }
    }
}
