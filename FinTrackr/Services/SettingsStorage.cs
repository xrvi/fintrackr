using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using FinTrackr.Models;

namespace FinTrackr.Services;

/// <summary>Sparar appens inställningar i %AppData%\FinTrackr\settings.json.</summary>
public class SettingsStorage
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly string _filePath;

    public SettingsStorage(string? folder = null)
    {
        folder ??= Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FinTrackr");
        Directory.CreateDirectory(folder);
        _filePath = Path.Combine(folder, "settings.json");
    }

    /// <summary>Läser inställningarna. Saknas eller är filen trasig används standardvärden.</summary>
    public AppSettings Load()
    {
        try
        {
            if (File.Exists(_filePath))
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(_filePath), JsonOptions) ?? new();
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        {
            // Inställningarna är inte viktiga nog att krascha för – börja om med standard.
        }

        return new AppSettings();
    }

    public void Save(AppSettings settings) =>
        File.WriteAllText(_filePath, JsonSerializer.Serialize(settings, JsonOptions));
}
