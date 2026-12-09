using System;
using System.ComponentModel;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrackr.Models;
using FinTrackr.Services;

namespace FinTrackr.ViewModels;

/// <summary>Inställningssidan: välj språk (svenska/engelska), tema (system/ljust/mörkt) och valuta (SEK/USD/EUR).</summary>
public partial class SettingsViewModel : ViewModelBase
{
    private readonly SettingsStorage _storage;
    private readonly AppSettings _settings;
    private readonly Action _onBack;

    [ObservableProperty] public partial string? ErrorMessage { get; set; }

    // Används bara av förhandsvisningen i Rider (Design.DataContext).
    public SettingsViewModel() : this(new SettingsStorage(), new AppSettings(), () => { }) { }

    public SettingsViewModel(SettingsStorage storage, AppSettings settings, Action onBack)
    {
        _storage = storage;
        _settings = settings;
        _onBack = onBack;

        // Om nya kurser hämtas medan sidan är öppen ska texten uppdateras direkt.
        CurrencyService.Instance.PropertyChanged += OnCurrencyServiceChanged;
    }

    private void OnCurrencyServiceChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(CurrencyService.Rates))
            return;

        OnPropertyChanged(nameof(RatesText));
        OnPropertyChanged(nameof(RatesUpdatedText));
    }

    // ---------- Språk ----------

    public bool IsSwedish
    {
        get => _settings.Language == AppLanguage.Swedish;
        set { if (value) ChangeLanguage(AppLanguage.Swedish); }
    }

    public bool IsEnglish
    {
        get => _settings.Language == AppLanguage.English;
        set { if (value) ChangeLanguage(AppLanguage.English); }
    }

    private void ChangeLanguage(AppLanguage language)
    {
        if (_settings.Language == language)
            return;

        _settings.Language = language;
        Loc.SetLanguage(language);   // uppdaterar alla texter direkt

        OnPropertyChanged(nameof(IsSwedish));
        OnPropertyChanged(nameof(IsEnglish));
        OnPropertyChanged(nameof(RatesText));       // talformatet följer språket
        OnPropertyChanged(nameof(RatesUpdatedText));

        Save();
    }

    // ---------- Tema ----------

    public bool IsThemeSystem
    {
        get => _settings.Theme == AppTheme.System;
        set { if (value) ChangeTheme(AppTheme.System); }
    }

    public bool IsThemeLight
    {
        get => _settings.Theme == AppTheme.Light;
        set { if (value) ChangeTheme(AppTheme.Light); }
    }

    public bool IsThemeDark
    {
        get => _settings.Theme == AppTheme.Dark;
        set { if (value) ChangeTheme(AppTheme.Dark); }
    }

    private void ChangeTheme(AppTheme theme)
    {
        if (_settings.Theme == theme)
            return;

        _settings.Theme = theme;
        ThemeService.Apply(theme);   // byter tema i hela appen direkt

        OnPropertyChanged(nameof(IsThemeSystem));
        OnPropertyChanged(nameof(IsThemeLight));
        OnPropertyChanged(nameof(IsThemeDark));

        Save();
    }

    // ---------- Valuta ----------

    public bool IsSek
    {
        get => _settings.Currency == AppCurrency.SEK;
        set { if (value) ChangeCurrency(AppCurrency.SEK); }
    }

    public bool IsUsd
    {
        get => _settings.Currency == AppCurrency.USD;
        set { if (value) ChangeCurrency(AppCurrency.USD); }
    }

    public bool IsEur
    {
        get => _settings.Currency == AppCurrency.EUR;
        set { if (value) ChangeCurrency(AppCurrency.EUR); }
    }

    /// <summary>Kurserna som används just nu, t.ex. "1 $ = 9,40 kr   1 € = 10,90 kr".</summary>
    public string RatesText
    {
        get
        {
            ExchangeRates rates = CurrencyService.Instance.Rates;
            return $"1 $ = {rates.SekPerUsd:N2} kr   1 € = {rates.SekPerEur:N2} kr";
        }
    }

    /// <summary>Talar om när kurserna hämtades, eller att standardkurser används.</summary>
    public string RatesUpdatedText
    {
        get
        {
            DateTime? updatedAt = CurrencyService.Instance.Rates.UpdatedAt;
            return updatedAt is null ? Loc.T.RatesDefault : Loc.T.RatesUpdated(updatedAt.Value);
        }
    }

    private void ChangeCurrency(AppCurrency currency)
    {
        if (_settings.Currency == currency)
            return;

        _settings.Currency = currency;
        CurrencyService.Instance.SetCurrency(currency);   // alla belopp visas i nya valutan

        OnPropertyChanged(nameof(IsSek));
        OnPropertyChanged(nameof(IsUsd));
        OnPropertyChanged(nameof(IsEur));

        Save();
    }

    // ---------- Gemensamt ----------

    private void Save()
    {
        try
        {
            _storage.Save(_settings);
            ErrorMessage = null;
        }
        catch (IOException ex)
        {
            ErrorMessage = Loc.T.CouldNotSave(ex.Message);
        }
    }

    [RelayCommand]
    private void Back()
    {
        // Sluta lyssna, annars lever den här sidan kvar i minnet efter att den stängts.
        CurrencyService.Instance.PropertyChanged -= OnCurrencyServiceChanged;
        _onBack();
    }
}