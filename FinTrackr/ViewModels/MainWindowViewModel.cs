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

        // Läs in sparat språk och tema innan första sidan visas.
        _settings = settingsStorage.Load();
        Loc.SetLanguage(_settings.Language);
        ThemeService.Apply(_settings.Theme);

        CurrentPage = CreateLauncher();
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