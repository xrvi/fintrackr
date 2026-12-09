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


/// <summary>Inställningar för hela appen (gäller alla konton). Sparas i settings.json.</summary>
public class AppSettings
{
    public AppLanguage Language { get; set; } = AppLanguage.Swedish;
    
    public AppTheme Theme { get; set; } = AppTheme.System;
}
