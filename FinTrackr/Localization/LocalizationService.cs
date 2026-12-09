using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using FinTrackr.Models;

namespace FinTrackr.Localization;

/// <summary>
/// Håller reda på vilket språk som är valt. Det finns bara en instans (Instance),
/// och alla ViewModels når den via ViewModelBase.Loc.
///
/// I XAML binder man till t.ex. {Binding Loc.T.LoginButton}. När språket byts får
/// T ett nytt värde, PropertyChanged skickas och alla texter uppdateras direkt.
/// </summary>
public class LocalizationService : ObservableObject
{
    public static LocalizationService Instance { get; } = new();

    private Strings _t = new SwedishStrings();
    private AppLanguage _language = AppLanguage.Swedish;

    private LocalizationService()
    {
        ApplyCulture(_language);
    }

    /// <summary>Texterna för det valda språket ("T" som i translate).</summary>
    public Strings T
    {
        get => _t;
        private set => SetProperty(ref _t, value);
    }

    public AppLanguage Language
    {
        get => _language;
        private set => SetProperty(ref _language, value);
    }

    public void SetLanguage(AppLanguage language)
    {
        // Kulturen sätts först så att belopp och datum formateras rätt
        // när vyerna uppdateras av T-bytet nedan.
        ApplyCulture(language);
        Language = language;
        T = language == AppLanguage.English ? new EnglishStrings() : new SwedishStrings();
    }

    // Styr formatet på tal och datum, t.ex. "1 234,50" (sv) eller "1,234.50" (en).
    private static void ApplyCulture(AppLanguage language)
    {
        var culture = new CultureInfo(language == AppLanguage.English ? "en-GB" : "sv-SE");
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
    }
}
