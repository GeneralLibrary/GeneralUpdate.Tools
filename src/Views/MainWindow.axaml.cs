using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace GeneralUpdate.Tools.Views;

/// <summary>
/// 自绘窗体（照抄 GeneralPack）：透明窗口 + RootFrame 整块圆角面板与窗体投影。
/// 拖动/双击最大化由页头拖动热区驱动；三键为页头自绘按钮。
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>透明窗口四周的留白：给窗体投影留出绘制空间（≥ 偏移+模糊）。</summary>
    private static readonly Thickness ChromeMargin = new(24);

    /// <summary>窗框内的三区间距（窗框 Padding 6 + 内部 16 = 视觉 22，与页面外边距一致）。</summary>
    private static readonly Thickness InnerMargin = new(16);

    public MainWindow()
    {
        InitializeComponent();

        // 最大化：取消透明留白/圆角/阴影，窗体贴合工作区（留 8px 底色边维持卡片呼吸感）
        PropertyChanged += (_, e) =>
        {
            if (e.Property.Name != nameof(WindowState))
                return;

            var maximized = WindowState == WindowState.Maximized;
            RootChrome.Margin = maximized ? new Thickness(0) : ChromeMargin;
            if (maximized)
            {
                RootFrame.CornerRadius = new CornerRadius(0);
                RootFrame.BoxShadow = default;
                RootFrame.Padding = new Thickness(0);
            }
            else
            {
                RootFrame.CornerRadius = new CornerRadius(18);
                Application.Current!.TryGetResource("GuShadowWindow", ActualThemeVariant, out var shadow);
                RootFrame.BoxShadow = (BoxShadows)shadow!;
                RootFrame.Padding = new Thickness(6);
            }
            Root.Margin = maximized ? new Thickness(8) : InnerMargin;
            MaximizeIcon.IsVisible = !maximized;
            RestoreIcon.IsVisible = maximized;
        };
    }

    private void OnTitleBarPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }

    private void OnTitleBarDoubleTapped(object? sender, TappedEventArgs e)
    {
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    }

    private void OnMinimizeClick(object? sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void OnMaximizeRestoreClick(object? sender, RoutedEventArgs e) =>
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    private void OnCloseClick(object? sender, RoutedEventArgs e) => Close();
}
