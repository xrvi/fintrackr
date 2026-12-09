using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using FinTrackr.Models;

namespace FinTrackr.Services;

/// <summary>
/// Håller reda på vald valuta och växelkurserna, och räknar om belopp.
///
/// Alla belopp i appen sparas i SEK. Den här klassen räknar bara om dem när de ska
/// visas (<see cref="Format"/>) och när användaren skriver in ett nytt belopp (<see cref="ToSek"/>).
/// Då blir den sparade datan aldrig fel, hur många gånger man än byter valuta.
///
/// Det finns bara en instans (Instance), på samma sätt som LocalizationService.
/// </summary>
public class CurrencyService : ObservableObject
{
    public static CurrencyService Instance { get; } = new();

    // Gratis API utan nyckel med Europeiska centralbankens dagliga kurser.
    // base=SEK ger svar som "1 SEK = 0,106 USD".
    private const string RatesUrl = "https://api.frankfurter.dev/v1/latest?base=SEK&symbols=USD,EUR";

    // En HttpClient ska återanvändas, inte skapas för varje anrop.
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(5) };

    private AppCurrency _currency = AppCurrency.SEK;
    private ExchangeRates _rates = new();

    private CurrencyService() { }

    public AppCurrency Currency
    {
        get => _currency;
        private set => SetProperty(ref _currency, value);
    }

    public ExchangeRates Rates
    {
        get => _rates;
        private set => SetProperty(ref _rates, value);
    }

    public void SetCurrency(AppCurrency currency) => Currency = currency;

    /// <summary>Byter till nya kurser. Ogiltiga kurser (0 eller negativa) ignoreras.</summary>
    public void SetRates(ExchangeRates rates)
    {
        if (rates.IsValid)
            Rates = rates;
    }

    /// <summary>Symbolen för vald valuta, t.ex. "kr", "$" eller "€".</summary>
    public string Symbol => SymbolFor(Currency);

    public static string SymbolFor(AppCurrency currency) => currency switch
    {
        AppCurrency.USD => "$",
        AppCurrency.EUR => "€",
        _ => "kr",
    };

    // ---------- Omräkning ----------

    /// <summary>Räknar om ett belopp i SEK till vald valuta.</summary>
    public decimal FromSek(decimal sek) => sek / Rates.SekPer(Currency);

    /// <summary>
    /// Räknar om ett belopp i vald valuta till SEK (används när en ny transaktion sparas).
    /// Avrundas till hela ören.
    /// </summary>
    public decimal ToSek(decimal amount) =>
        Math.Round(amount * Rates.SekPer(Currency), 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Gör om ett SEK-belopp till en text i vald valuta, t.ex. "1 234,50 kr" eller "$123.45".
    /// Tal formateras efter valt språk (decimalkomma eller decimalpunkt).
    /// </summary>
    /// <param name="sek">Beloppet i SEK.</param>
    /// <param name="showPlusSign">Sätt "+" framför positiva belopp (används för inkomster i listan).</param>
    public string Format(decimal sek, bool showPlusSign = false)
    {
        decimal amount = FromSek(sek);

        // Utgå från språkets talformat och byt bara ut valutasymbolen.
        var format = (NumberFormatInfo)CultureInfo.CurrentCulture.NumberFormat.Clone();
        format.CurrencySymbol = Symbol;

        // "kr" skrivs alltid efter beloppet ("100 kr"), aldrig "kr100".
        if (Currency == AppCurrency.SEK)
        {
            format.CurrencyPositivePattern = 3; // n $
            format.CurrencyNegativePattern = 8; // -n $
        }

        string text = amount.ToString("C2", format);
        return showPlusSign && amount > 0 ? "+" + text : text;
    }

    // ---------- Hämta aktuella kurser ----------

    /// <summary>
    /// Hämtar dagens kurser från nätet. Returnerar null om det inte gick (inget nät,
    /// servern svarar inte, konstigt svar). Då fortsätter appen med de kurser den redan har.
    /// </summary>
    public async Task<ExchangeRates?> FetchLatestRatesAsync()
    {
        try
        {
            RatesResponse? response = await Http.GetFromJsonAsync<RatesResponse>(RatesUrl);

            if (response?.Rates is null ||
                !response.Rates.TryGetValue("USD", out decimal usdPerSek) ||
                !response.Rates.TryGetValue("EUR", out decimal eurPerSek) ||
                usdPerSek <= 0 || eurPerSek <= 0)
            {
                return null;
            }

            // API:t svarar "1 SEK = x USD". Vi vill ha "1 USD = y SEK", alltså 1 / x.
            return new ExchangeRates
            {
                SekPerUsd = Math.Round(1 / usdPerSek, 4),
                SekPerEur = Math.Round(1 / eurPerSek, 4),
                UpdatedAt = DateTime.Now,
            };
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException
                                       or JsonException or NotSupportedException)
        {
            // Nätverksfel, timeout eller felaktigt svar: inte värt att krascha för.
            return null;
        }
    }

    /// <summary>Formen på svaret från API:t, t.ex. { "rates": { "USD": 0.106, "EUR": 0.092 } }.</summary>
    private class RatesResponse
    {
        public Dictionary<string, decimal>? Rates { get; set; }
    }
}
