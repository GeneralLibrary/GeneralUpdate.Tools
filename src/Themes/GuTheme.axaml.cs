using Avalonia.Styling;

namespace GeneralUpdate.Tools.Themes;

/// <summary>
/// GeneralUpdate.Tools 应用主题入口：组合根级的唯一样式来源。内嵌 Semi.Avalonia 与 Ursa（Semi 皮肤）作为基座主题，
/// 并叠加本库的三部分内容——设计 token（Tokens/）、对基座 token 的换肤桥接（Bridges/）与控件主题（Controls/）。
/// 资源查找顺序为"本库 Resources → Ursa → Semi"，因此桥接层对基座 token 的覆盖对全部 Semi/Ursa 控件生效。
/// 外壳只需在 Application.Styles 中放置一行 <c><themes:GuTheme /></c>，不要再并列放入 Semi/Ursa 主题。
/// 设计照抄 maxsoleg（仅浅色方案），token 不区分主题变体，外壳须固定 RequestedThemeVariant="Light"。
/// </summary>
public class GuTheme : Styles
{
}
