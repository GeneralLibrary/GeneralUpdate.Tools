using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using GeneralUpdate.Tools.Configuration;
using GeneralUpdate.Tools.Services;

namespace GeneralUpdate.Tools.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly LocalizationService _loc = LocalizationService.Instance;
    private readonly AppConfig _config;
    private string _currentPageKey = "Patch";

    [ObservableProperty] private ViewModelBase _currentPage;
    [ObservableProperty] private NavItem? _selectedNavItem;

    public ObservableCollection<NavItem> NavItems { get; } = new();

    /// <summary>侧栏页脚展示的程序版本号（取程序集 InformationalVersion）。</summary>
    public string Version { get; } =
        Assembly.GetEntryAssembly()?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
            is { Length: > 0 } version ? version.Split('+')[0] : "0.0.1";

    public MainWindowViewModel(AppConfig config)
    {
        _config = config;

        SyncNavItems();

        // Default to Patch page（先选中首项；同键不会重复建页，见 OnSelectedNavItemChanged）
        SelectedNavItem = NavItems[0];
        CurrentPage = new PatchViewModel(config);

        _loc.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName != nameof(LocalizationService.Locale))
                return;

            SyncNavItems();
        };
    }

    partial void OnSelectedNavItemChanged(NavItem? value)
    {
        // 语言切换会按原 Key 重建列表并恢复选中，此时不应重建页面（保留页面状态）
        if (value is null || value.Key == _currentPageKey)
            return;

        _currentPageKey = value.Key;
        CurrentPage = value.Key switch
        {
            "Patch" => new PatchViewModel(_config),
            "Extension" => new ExtensionViewModel(_config),
            "OSS" => new OSSViewModel(_config),
            "Mobile" => new MobilePackagingViewModel(_config),
            "Config" => new ConfigViewModel(_config),
            "Settings" => new SettingsViewModel(_config),
            _ => new PatchViewModel(_config)
        };
    }

    private void SyncNavItems()
    {
        // 语言切换重建列表后按 Key 恢复选中项
        var selectedKey = SelectedNavItem?.Key;

        NavItems.Clear();
        NavItems.Add(new NavItem("Patch", _loc["Nav.Patch"], IconPaths.Patch));
        NavItems.Add(new NavItem("Extension", _loc["Nav.Extension"], IconPaths.Extension));
        NavItems.Add(new NavItem("OSS", _loc["Nav.OSS"], IconPaths.Oss));
        NavItems.Add(new NavItem("Mobile", _loc["Nav.Mobile"], IconPaths.Mobile));
        NavItems.Add(new NavItem("Config", _loc["Nav.Config"], IconPaths.Config));
        NavItems.Add(new NavItem("Settings", _loc["Nav.Settings"], IconPaths.Settings));

        if (selectedKey != null)
            SelectedNavItem = NavItems.FirstOrDefault(n => n.Key == selectedKey);
    }

    /// <summary>
    /// 侧栏线性图标的 SVG path data（20×20 画布、1.5 圆头描边，外观由主题库 GuNavItem 主题与
    /// Styles/Nav.axaml 提供，颜色随导航选中态切换）。
    /// </summary>
    private static class IconPaths
    {
        public const string Patch = "M10 3 L17 6.8 V13.2 L10 17 L3 13.2 V6.8 Z M3 6.8 L10 10.5 L17 6.8 M10 10.5 L10 17";
        public const string Extension = "M3.5 5.5 H16.5 V16.5 H3.5 Z M10 8 V13 M7.5 10.5 H12.5";
        public const string Oss = "M6 15 C4 15 2.8 13.6 2.8 11.9 C2.8 10.4 3.9 9.2 5.2 9 C5.5 6.6 7.4 4.8 9.8 4.8 C11.7 4.8 13.3 6 14 7.7 C14.2 7.6 14.6 7.5 15 7.5 C16.8 7.5 18.2 9 18.2 11.3 C18.2 13.4 16.8 15 15 15 Z";
        public const string Mobile = "M6.5 2.8 H13.5 A1.6 1.6 0 0 1 15.1 4.4 V15.6 A1.6 1.6 0 0 1 13.5 17.2 H6.5 A1.6 1.6 0 0 1 4.9 15.6 V4.4 A1.6 1.6 0 0 1 6.5 2.8 Z M8.3 14.2 H11.7";
        public const string Config = "M4.5 3 H11.5 L15.5 7 V17 H4.5 Z M11.5 3 V7 H15.5";
        public const string Settings = "M3 5.5 H5.3 M8.7 5.5 H17 M3 10 H11.3 M14.7 10 H17 M3 14.5 H7.3 M10.7 14.5 H17 M7 3.8 A1.7 1.7 0 1 0 7 7.2 A1.7 1.7 0 1 0 7 3.8 M13 8.3 A1.7 1.7 0 1 0 13 11.7 A1.7 1.7 0 1 0 13 8.3 M9 12.8 A1.7 1.7 0 1 0 9 16.2 A1.7 1.7 0 1 0 9 12.8";
    }
}

/// <summary>侧栏导航项：ListBox 按引用跟踪选中态，语言切换时列表整体重建。</summary>
public sealed class NavItem
{
    public string Key { get; }
    public string Title { get; }
    /// <summary>线性图标的 SVG path data。</summary>
    public string Icon { get; }

    public NavItem(string key, string title, string icon)
    {
        Key = key;
        Title = title;
        Icon = icon;
    }
}
