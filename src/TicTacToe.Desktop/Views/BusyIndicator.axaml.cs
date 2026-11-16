using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;

namespace TicTacToe.Desktop.Views;

public sealed partial class BusyIndicator : UserControl
{
    private const uint GetClientAreaAnimation = 0x1042;

    public BusyIndicator() => InitializeComponent();

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs eventArgs)
    {
        base.OnAttachedToVisualTree(eventArgs);
        // Read the Windows animation preference without making the view model platform-dependent.
        bool animate = !OperatingSystem.IsWindows() || !SystemParametersInfo(GetClientAreaAnimation, 0, out bool enabled, 0) || enabled;
        Classes.Set("motion", animate);
    }

    [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SystemParametersInfo(uint action, uint parameter, [MarshalAs(UnmanagedType.Bool)] out bool value, uint flags);
}
