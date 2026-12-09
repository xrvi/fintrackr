using System;
using System.Text.Json.Serialization;

namespace FinTrackr.Models;

/// <summary>
/// Växelkurser uttryckta som "hur många kronor kostar en enhet av valutan".
/// Standardvärdena används tills appen har lyckats hämta aktuella kurser från nätet.
/// </summary>
public class ExchangeRates
{
    /// <summary>Kronor för 1 US-dollar.</summary>
    public decimal SekPerUsd { get; set; } = 9.40m;

    /// <summary>Kronor för 1 euro.</summary>
    public decimal SekPerEur { get; set; } = 10.90m;

    /// <summary>När kurserna hämtades. null betyder att det är appens inbyggda standardkurser.</summary>
    public DateTime? UpdatedAt { get; set; }

    [JsonIgnore]
    public bool IsDefault => UpdatedAt is null;

    /// <summary>Kronor för 1 enhet av valutan. För SEK är kursen alltid 1.</summary>
    public decimal SekPer(AppCurrency currency) => currency switch
    {
        AppCurrency.USD => SekPerUsd,
        AppCurrency.EUR => SekPerEur,
        _ => 1m,
    };

    /// <summary>En kurs är bara rimlig om den är större än 0 (annars blir det division med noll).</summary>
    [JsonIgnore]
    public bool IsValid => SekPerUsd > 0 && SekPerEur > 0;
}
