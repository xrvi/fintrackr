using System;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using FinTrackr.Models;

namespace FinTrackr.Services;

/// <summary>
/// Sparar och läser konton som JSON-filer, en fil per konto: &lt;id&gt;.json.
/// Filerna ligger i %AppData%\FinTrackr\Accounts.
/// </summary>
public class AccountStorage
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        // Skriv å, ä, ö som vanliga tecken i stället för ä osv.
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
    };

    private readonly string _folder;

    public AccountStorage(string? folder = null)
    {
        _folder = folder ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "FinTrackr", "Accounts");
        Directory.CreateDirectory(_folder);
    }

    /// <summary>Ett giltigt ID är exakt 6 siffror (det hindrar också konstiga filnamn).</summary>
    public static bool IsValidId(string id) => id.Length == 6 && id.All(char.IsAsciiDigit);

    public bool Exists(string id) => IsValidId(id) && File.Exists(GetPath(id));

    /// <summary>Läser in kontot, eller returnerar null om det inte finns.</summary>
    public Account? Load(string id)
    {
        if (!Exists(id))
            return null;

        string json = File.ReadAllText(GetPath(id));
        return JsonSerializer.Deserialize<Account>(json, JsonOptions);
    }

    /// <summary>Skapar ett nytt konto med ett slumpat, oanvänt ID och sparar det.</summary>
    public Account Create(string name)
    {
        string id;
        do
        {
            id = Random.Shared.Next(100000, 1000000).ToString();
        } while (File.Exists(GetPath(id)));

        var account = new Account { Id = id, Name = name };
        Save(account);
        return account;
    }

    public void Save(Account account)
    {
        string json = JsonSerializer.Serialize(account, JsonOptions);
        File.WriteAllText(GetPath(account.Id), json);
    }

    private string GetPath(string id) => Path.Combine(_folder, $"{id}.json");
}
