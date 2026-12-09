using System;
using System.Globalization;
using Avalonia.Data.Converters;
using FinTrackr.Models;
using FinTrackr.ViewModels;

namespace FinTrackr.Localization;

/// <summary>
/// Visar ett enum-värde (t.ex. Category.Food) som text på det valda språket ("Mat"/"Food").
/// Används i XAML: {Binding Category, Converter={StaticResource LocalizedEnum}}.
/// Ingen logik här – den slår bara upp texten i Strings.
/// </summary>
public class LocalizedEnumConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        Strings t = LocalizationService.Instance.T;

        return value switch
        {
            Category category => t.CategoryName(category),
            TransactionFilter filter => t.FilterName(filter),
            _ => value?.ToString(),
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
