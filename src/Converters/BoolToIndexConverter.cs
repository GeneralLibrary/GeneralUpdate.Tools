using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace GeneralUpdate.Tools.Converters;

/// <summary>
/// bool ↔ 分段控件 SelectedIndex 的双向转换（false=0，true=1），移动端打包页 File/Project 模式切换用。
/// </summary>
public sealed class BoolToIndexConverter : IValueConverter
{
    public static BoolToIndexConverter Instance { get; } = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true ? 1 : 0;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is int index && index == 1;
}
