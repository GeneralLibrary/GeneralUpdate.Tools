using Avalonia.Controls;
using Avalonia.Interactivity;

namespace GeneralUpdate.Tools.Views;

/// <summary>
/// 信息提示弹窗（遮罩 + 居中卡片）：由 DialogHelper.ShowInfoAsync 创建，确认或关闭即结束模态。
/// </summary>
internal partial class InfoDialogWindow : Window
{
    public InfoDialogWindow(string title, string message)
    {
        InitializeComponent();
        TitleText.Text = title;
        MessageText.Text = message;
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e) => Close();
}
