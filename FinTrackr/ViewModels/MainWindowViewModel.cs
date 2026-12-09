using System.IO;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using FinTrackr.Models;
using FinTrackr.Services;

namespace FinTrackr.ViewModels;

/// <summary>
/// Fönstrets ViewModel. Den sköter bara navigeringen: vilken "sida" som visas just nu.
/// ViewLocator hittar rätt View för sidan (LauncherViewModel -> LauncherView osv.).
/// </summary>
public partial class MainWindowViewModel : ViewModelBase
{
    private readonly AccountStorage _storage;
    private readonly SettingsStorage _settingsStorage;
    private readonly AppSettings _settings;

    [ObservableProperty] public partial ViewModelBase CurrentPage { get; set; }

    public MainWindowViewModel() : this(new AccountStorage(), new SettingsStorage()) { }

    public MainWindowViewModel(AccountStorage storage, SettingsStorage settingsStorage)
    {
        _storage = storage;
        _settingsStorage = settingsStorage;

        // Läs in sparat språk, tema och valuta innan första sidan visas.
        _settings = settingsStorage.Load();
        Loc.SetLanguage(_settings.Language);
        ThemeService.Apply(_settings.Theme);
        CurrencyService.Instance.SetCurrency(_settings.Currency);
        CurrencyService.Instance.SetRates(_settings.ExchangeRates); // senast sparade kurser

        CurrentPage = CreateLauncher();

        // Hämta dagens kurser i bakgrunden så att appen inte behöver vänta på nätet.
        _ = UpdateExchangeRatesAsync();
    }

    /// <summary>
    /// Försöker hämta aktuella växelkurser. Lyckas det sparas de, så att de finns kvar
    /// om nätet saknas nästa gång. Misslyckas det används de kurser som redan finns.
    /// </summary>
    private async Task UpdateExchangeRatesAsync()
    {
        ExchangeRates? rates = await CurrencyService.Instance.FetchLatestRatesAsync();
        if (rates is null)
            return;

        CurrencyService.Instance.SetRates(rates);
        _settings.ExchangeRates = rates;

        try
        {
            _settingsStorage.Save(_settings);
        }
        catch (IOException)
        {
            // Kurserna används ändå nu, de sparas bara inte till nästa start.
        }
    }

    private LauncherViewModel CreateLauncher() => new(_storage, ShowDashboard, OpenSettings);

    private void ShowDashboard(Account account) =>
        CurrentPage = new DashboardViewModel(account, _storage, ShowLauncher, OpenSettings);

    private void ShowLauncher() => CurrentPage = CreateLauncher();

    /// <summary>Visar inställningarna. "Tillbaka" går till sidan man kom ifrån.</summary>
    private void OpenSettings()
    {
        ViewModelBase previousPage = CurrentPage;
        CurrentPage = new SettingsViewModel(_settingsStorage, _settings, () => CurrentPage = previousPage);
    }
}