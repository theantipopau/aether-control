using System.Runtime.InteropServices;

namespace AetherControl.App.Services;

/// <summary>
/// Brings up the already-running instance's main window when a second launch is refused by
/// <c>SingleInstanceGuard</c>, so opening the shortcut while Aether Control sits in the tray
/// reveals it instead of silently exiting. Signals an event the running copy listens to, like
/// <see cref="ExitSignal"/>: looking the window up through <c>Process.MainWindowHandle</c> never
/// worked for the tray case, because that is zero while the window is hidden (seen 2026-12-21).
/// </summary>
internal static partial class SingleInstanceFocus
{
    private const string EventName = "Local\\AetherControl.Show.v1";
    private const int AnyProcess = -1;

    private static EventWaitHandle? _event;
    private static RegisteredWaitHandle? _registration;

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool AllowSetForegroundWindow(int processId);

    /// <summary>Primary instance: runs <paramref name="onShow"/> (on a pool thread) on each signal.</summary>
    public static void Listen(Action onShow)
    {
        _event = new EventWaitHandle(false, EventResetMode.AutoReset, EventName);
        _registration = ThreadPool.RegisterWaitForSingleObject(_event, (_, _) => onShow(), null, Timeout.Infinite, executeOnlyOnce: false);
    }

    /// <summary>Second instance: asks the primary to show itself.</summary>
    public static void FocusExisting()
    {
        try
        {
            if (EventWaitHandle.TryOpenExisting(EventName, out var handle))
            {
                using (handle)
                {
                    // The user just launched this process, so it holds the right to take the
                    // foreground; pass that on before the other copy tries to use it.
                    AllowSetForegroundWindow(AnyProcess);
                    handle.Set();
                }
            }
        }
        catch
        {
            // Best-effort: the second instance still exits either way.
        }
    }
}
