using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using FinTrackr.Models;

namespace FinTrackr.Services.Files;

/// <summary>
/// Sparar transaktioner som JSON. Filen ser ut så här:
/// <code>
/// {
///   "App": "FinTrackr",
///   "Version": 1,
///   "ExportedAt": "2026-12-09T10:00:00",
///   "Transactions": [ { "type": "expense", "Description": "ICA", "Amount": 250, ... } ]
/// }
/// </code>
/// "App" och "Version" gör att vi kan känna igen våra egna filer och säga ifrån om
/// någon försöker importera en helt annan JSON-fil.
/// </summary>
public class JsonTransactionFormat : ITransactionFileFormat
{
    public const string AppName = "FinTrackr";
    public const int CurrentVersion = 1;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
        // Tillåt att "type" inte står först i varje transaktion (t.ex. om filen redigerats för hand).
        AllowOutOfOrderMetadataProperties = true,
        PropertyNameCaseInsensitive = true,
    };

    public string Extension => ".json";

    public void Write(IEnumerable<Transaction> transactions, TextWriter writer)
    {
        var file = new ExportFile
        {
            App = AppName,
            Version = CurrentVersion,
            ExportedAt = DateTime.Now,
            Transactions = transactions.ToList(),
        };

        writer.Write(JsonSerializer.Serialize(file, JsonOptions));
    }

    public IReadOnlyList<Transaction> Read(TextReader reader)
    {
        string json = reader.ReadToEnd();

        if (string.IsNullOrWhiteSpace(json))
            throw new DataFileException(DataFileError.EmptyFile);

        ExportFile? file;
        try
        {
            file = JsonSerializer.Deserialize<ExportFile>(json, JsonOptions);
        }
        catch (JsonException ex)
        {
            // Trasig JSON, eller rätt JSON men fel typer (t.ex. text där det ska vara ett tal).
            // JsonException räknar rader från 0.
            int? line = ex.LineNumber is { } l ? (int)l + 1 : null;
            throw new DataFileException(DataFileError.InvalidJson, line, innerException: ex);
        }
        catch (NotSupportedException ex)
        {
            // T.ex. en transaktion utan "type", då vet vi inte om det är Income eller Expense.
            throw new DataFileException(DataFileError.WrongFormat, innerException: ex);
        }

        if (file is null || file.App != AppName || file.Transactions is null)
            throw new DataFileException(DataFileError.WrongFormat);

        if (file.Version > CurrentVersion)
            throw new DataFileException(DataFileError.WrongFormat, value: $"version {file.Version}");

        // Kontrollera varje transaktion, så att en felaktig fil inte ger konstiga värden i appen.
        for (int i = 0; i < file.Transactions.Count; i++)
        {
            Transaction? t = file.Transactions[i];

            if (t is null)
                throw new DataFileException(DataFileError.WrongFormat) { ItemNumber = i + 1 };

            if (t.Amount <= 0)
                throw new DataFileException(DataFileError.InvalidAmount, value: t.Amount.ToString(CultureInfo.InvariantCulture)) { ItemNumber = i + 1 };

            if (t.Date == default)
                throw new DataFileException(DataFileError.InvalidDate) { ItemNumber = i + 1 };

            if (t.Id == Guid.Empty)
                throw new DataFileException(DataFileError.InvalidId) { ItemNumber = i + 1 };

            t.Description = t.Description?.Trim() ?? "";
        }

        return file.Transactions;
    }

    /// <summary>Formen på hela filen.</summary>
    private class ExportFile
    {
        public string? App { get; set; }
        public int Version { get; set; }
        public DateTime ExportedAt { get; set; }
        public List<Transaction>? Transactions { get; set; }
    }
}
