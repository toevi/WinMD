using Microsoft.UI.Dispatching;
using WinMD.Services;

namespace WinMD.Platforms.Windows;

/// <summary>
/// Gets exceptions on the UI thread into <see cref="CrashLog"/> before WinUI ends the process.
/// <para>
/// An exception thrown inside a DispatcherQueue callback (an async void continuation, a TryEnqueue lambda, a
/// DispatcherQueueTimer tick) never reaches Application.UnhandledException or AppDomain.UnhandledException:
/// CoreMessagingXP fails fast with 0xC000027B (stowed exception) and Windows Error Reporting, and so Partner
/// Center, gets no managed stack ("Uncategorized"). Checked on 2026-12-14 with WINMD_TEST_CRASH. So the callbacks
/// themselves are wrapped: the exception is written to the log and then rethrown, which keeps the existing crash
/// behaviour (the app does not try to run on in an unknown state).
/// </para>
/// </summary>
internal static class CrashGuard
{
    /// <summary>Runs <paramref name="action"/>; an escaping exception is logged, then rethrown unchanged.</summary>
    public static void Run(Action action, string where)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            CrashLog.Write(where, ex, terminating: true);
            throw;
        }
    }

    /// <summary>TryEnqueue with the callback guarded by <see cref="Run"/>.</summary>
    public static bool TryEnqueueGuarded(this DispatcherQueue queue, Action action)
        => queue.TryEnqueue(() => Run(action, "DispatcherQueue.TryEnqueue"));
}

/// <summary>
/// UI-thread synchronization context that logs exceptions escaping posted callbacks. Every async continuation
/// on the UI thread, including the rethrow of an exception from an async void method, goes through Post.
/// </summary>
internal sealed class LoggingSynchronizationContext : SynchronizationContext
{
    private readonly SynchronizationContext _inner;

    public LoggingSynchronizationContext(SynchronizationContext inner) => _inner = inner;

    public override void Post(SendOrPostCallback d, object? state)
        => _inner.Post(s => CrashGuard.Run(() => d(s), "SynchronizationContext.Post"), state);

    public override void Send(SendOrPostCallback d, object? state)
        => _inner.Send(s => CrashGuard.Run(() => d(s), "SynchronizationContext.Send"), state);

    public override SynchronizationContext CreateCopy() => this;
}
