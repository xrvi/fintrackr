using System;
using System.Globalization;
using Avalonia.Data.Converters;
using FinTrackr.Services;

namespace FinTrackr.Localization;

/// <summary>
/// Visar ett belopp (sparat i SEK) i den valuta som är vald i inställningarna,
/// t.ex. "1 234,50 kr", "$123.45" eller "€110.20".
/// Används i XAML: {Binding Balance, Converter={StaticResource Money}}.
/// Med ConverterParameter=+ får positiva belopp ett plustecken framför.
/// All logik ligger i CurrencyService – konvertern anropar den bara.
/// </summary>
public class MoneyConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not decimal sek)
            return value?.ToString();

        bool showPlusSign = parameter as string == "+";
        return CurrencyService.Instance.Format(sek, showPlusSign);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
