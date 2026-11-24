using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using Spotlight.Core;
namespace Spotlight;
public partial class MainWindow : Window
{
    private const int HotkeyId = 1, WmHotkey = 0x0312;
    private HwndSource? source;
    private bool registered;
    private readonly SearchViewModel vm = new();
    [DllImport("user32.dll", SetLastError = true)] private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint modifiers, uint key);
    [DllImport("user32.dll", SetLastError = true)] private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    public MainWindow()
    {
        InitializeComponent(); DataContext = vm;
        vm.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(vm.Results)) ResultsBox.SelectedIndex = vm.Results.Count > 0 ? 0 : -1; };
        Loaded += async (_, _) => { QueryBox.Focus(); try { vm.SetEntries(await Task.Run(Catalog.Load)); } catch (Exception ex) { vm.Status = $"Indexing failed: {ex.Message}"; } };
    }
    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        source = (HwndSource)PresentationSource.FromVisual(this);
        source.AddHook(Hook);
        registered = RegisterHotKey(source.Handle, HotkeyId, 0x4002, 0x20);
        if (!registered) { ShowInTaskbar = true; MessageBox.Show("Ctrl+Space is unavailable. The window will remain accessible from the taskbar.", Title); }
    }
    private IntPtr Hook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WmHotkey && wParam.ToInt32() == HotkeyId) { handled = true; if (IsVisible && IsActive) Hide(); else { Show(); Activate(); QueryBox.Focus(); QueryBox.SelectAll(); } }
        return IntPtr.Zero;
    }
    private void OnKey(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape) { if (registered) Hide(); else WindowState = WindowState.Minimized; e.Handled = true; }
        else if (ExitButton.IsKeyboardFocusWithin)
        {
            if (e.Key == Key.Enter) { Close(); e.Handled = true; }
        }
        else if (e.Key is Key.Down or Key.Up) { if (ResultsBox.Items.Count > 0) { ResultsBox.SelectedIndex = Math.Clamp(ResultsBox.SelectedIndex + (e.Key == Key.Down ? 1 : -1), 0, ResultsBox.Items.Count - 1); ResultsBox.ScrollIntoView(ResultsBox.SelectedItem); } e.Handled = true; }
        else if (e.Key == Key.Enter) { Launch(); e.Handled = true; }
    }
    private void OnDoubleClick(object sender, MouseButtonEventArgs e) { if (System.Windows.Controls.ItemsControl.ContainerFromElement(ResultsBox, e.OriginalSource as DependencyObject) is System.Windows.Controls.ListBoxItem) Launch(); }
    private void Launch()
    {
        if (ResultsBox.SelectedItem is not AppEntry entry) return;
        try { Process.Start(new ProcessStartInfo(entry.Path) { UseShellExecute = true }); if (registered) Hide(); }
        catch (Exception ex) { vm.Status = $"Launch failed: {ex.Message}"; }
    }
    private void OnDeactivated(object? sender, EventArgs e) { if (registered && IsLoaded) Hide(); }
    private void OnExit(object sender, RoutedEventArgs e) => Close();
    protected override void OnClosed(EventArgs e) { if (source != null) { if (registered) UnregisterHotKey(source.Handle, HotkeyId); source.RemoveHook(Hook); } base.OnClosed(e); }
}
