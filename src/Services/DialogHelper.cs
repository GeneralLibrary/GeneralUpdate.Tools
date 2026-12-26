using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using GeneralUpdate.Tools.ViewModels;
using GeneralUpdate.Tools.Views;

namespace GeneralUpdate.Tools.Services;

public static class DialogHelper
{
    /// <summary>把弹窗铺满宿主客户区（遮罩 + 居中卡片样式要求遮罩覆盖宿主）。</summary>
    private static void PositionOverOwner(Window window, Window owner)
    {
        window.WindowStartupLocation = WindowStartupLocation.Manual;
        window.Position = owner.PointToScreen(new Point(0, 0));
        window.Width = owner.ClientSize.Width;
        window.Height = owner.ClientSize.Height;
    }

    private static Window? GetMainWindow()
        => Application.Current?.ApplicationLifetime as
            Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime is { } lifetime
            ? lifetime.MainWindow
            : null;

    public static async Task ShowInfoAsync(string title, string message)
    {
        var owner = GetMainWindow();
        var dialog = new InfoDialogWindow(title, message);
        if (owner != null)
        {
            PositionOverOwner(dialog, owner);
            await dialog.ShowDialog(owner);
        }
        else
        {
            dialog.Show();
        }
    }

    /// <summary>
    /// Show a result window that runs an operation and streams logs in real time.
    /// The window appears immediately; logs stream via <see cref="IProgress{String}"/>.
    /// Note: the operation is awaited on the UI thread so it should yield appropriately
    /// (e.g. await I/O, Process, or file operations); CPU-bound work should be offloaded
    /// via <c>Task.Run</c> inside the operation delegate.
    /// </summary>
    /// <param name="title">Window title.</param>
    /// <param name="operation">Work to perform. Call <c>progress.Report(line)</c> to stream log lines.</param>
    /// <param name="outputDirectory">Optional output directory for the "Open Output" button.</param>
    public static async Task ShowResultWindowAsync(
        string title,
        Func<IProgress<string>, Task> operation,
        string? outputDirectory = null)
    {
        var owner = GetMainWindow();
        if (owner == null) return;

        var vm = new BuildResultWindowViewModel
        {
            WindowTitle = title,
            OutputDirectory = outputDirectory,
        };

        var window = new BuildResultWindow(vm);
        PositionOverOwner(window, owner);

        // Kick off the background operation (don't await yet — show window first)
        var task = vm.RunAsync(operation);

        // Show the window — this blocks until the user clicks "退出"
        await window.ShowDialog(owner);

        // Ensure the background task completed (it may have finished before the user closed)
        await task;
    }
}
