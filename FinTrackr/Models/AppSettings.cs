namespace FinTrackr.Models;

public enum AppLanguage
{
    Swedish,
    English,
}

public enum AppTheme
{
    System,
    Light,
    Dark,
}

/// <summary>
/// Valutan som belopp visas i. Alla belopp sparas alltid i SEK i kontofilerna,
/// valet påverkar bara hur de visas och vilken valuta man skriver in nya belopp i.
/// </summary>
public enum AppCurrency
{
    SEK,
    USD,
    EUR,
}


/// <summary>Inställningar för hela appen (gäller alla konton). Sparas i settings.json.</summary>
public class AppSettings
{
    public AppLanguage Language { get; set; } = AppLanguage.Swedish;
    
    public AppTheme Theme { get; set; } = AppTheme.System;

    public AppCurrency Currency { get; set; } = AppCurrency.SEK;

    /// <summary>Senast hämtade växelkurser. Används om nätet saknas nästa gång appen startar.</summary>
    public ExchangeRates ExchangeRates { get; set; } = new();
}
