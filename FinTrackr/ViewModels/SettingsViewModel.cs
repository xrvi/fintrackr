using System;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrackr.Models;
using FinTrackr.Services;

namespace FinTrackr.ViewModels;

/// <summary>Inställningssidan: välj språk (svenska/engelska) och tema (system/ljust/mörkt).</summary>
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
    private void Back() => _onBack();
}