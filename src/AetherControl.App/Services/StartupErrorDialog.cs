using System.Runtime.InteropServices;

namespace AetherControl.App.Services;

/// <summary>
/// A startup failure can happen before the first WinUI window exists, so a ContentDialog has no
/// XamlRoot to attach to. The Win32 message box is always available, works in an elevated process
/// and cannot itself throw a XAML exception. Best-effort: the process is about to exit either way.
/// </summary>
internal static class StartupErrorDialog
{
    private const uint MbOk = 0x00000000;
    private const uint MbIconError = 0x00000010;

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = false)]
    private static extern int MessageBoxW(IntPtr hWnd, string text, string caption, uint type);

    public static void Show(string message, string caption)
    {
        try
        {
            MessageBoxW(IntPtr.Zero, message, caption, MbOk | MbIconError);
        }
        catch
        {
            // A failed message box must not mask the original startup exception.
        }
    }
}
