using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using FinTrackr.Models;

namespace FinTrackr.Services.Files;

/// <summary>
/// Sparar transaktioner som CSV (en rad per transaktion), så att de kan öppnas i t.ex. Excel:
/// <code>
/// Id,Date,Type,Description,Category,Amount
/// 3f2c...,2026-12-01,expense,ICA,Food,642.50
/// </code>
/// Vid import godtas både komma och semikolon som avskiljare, svenska rubriker
/// (Datum, Typ, Beskrivning, Kategori, Belopp), svenska kategorinamn och decimalkomma.
/// Kolumnen Id är frivillig.
/// </summary>
public class CsvTransactionFormat : ITransactionFileFormat
{
    private const char Separator = ',';
    private const string DateFormat = "yyyy-MM-dd";

    // Rubrikerna som skrivs, och de svenska namn som också godtas vid import.
    private static readonly string[] IdNames = ["id"];
    private static readonly string[] DateNames = ["date", "datum"];
    private static readonly string[] TypeNames = ["type", "typ"];
    private static readonly string[] DescriptionNames = ["description", "beskrivning"];
    private static readonly string[] CategoryNames = ["category", "kategori"];
    private static readonly string[] AmountNames = ["amount", "belopp"];

    public string Extension => ".csv";

    // ---------- Skriva ----------

    public void Write(IEnumerable<Transaction> transactions, TextWriter writer)
    {
        writer.WriteLine(string.Join(Separator, "Id", "Date", "Type", "Description", "Category", "Amount"));

        foreach (Transaction t in transactions.OrderBy(t => t.Date))
        {
            writer.WriteLine(string.Join(Separator,
                t.Id.ToString(),
                t.Date.ToString(DateFormat, CultureInfo.InvariantCulture),
                t is Income ? "income" : "expense",
                Escape(t.Description),
                t.Category.ToString(),
                // InvariantCulture ger alltid decimalpunkt, oavsett vilket språk appen har.
                t.Amount.ToString("0.00", CultureInfo.InvariantCulture)));
        }
    }

    /// <summary>
    /// Text som innehåller avskiljare eller citattecken omges med citattecken, och
    /// citattecken dubbleras ("Kaffe ""to go"""). Det är standard för CSV.
    /// </summary>
    private static string Escape(string text)
    {
        // Radbrytningar skulle dela upp transaktionen på två rader.
        text = text.Replace('\r', ' ').Replace('\n', ' ');

        if (text.IndexOfAny([',', ';', '"']) < 0)
            return text;

        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }

    // ---------- Läsa ----------

    public IReadOnlyList<Transaction> Read(TextReader reader)
    {
        string? header = reader.ReadLine();
        int lineNumber = 1;

        // Hoppa över tomma rader i början av filen.
        while (header is not null && header.Trim().Length == 0)
        {
            header = reader.ReadLine();
            lineNumber++;
        }

        if (header is null)
            throw new DataFileException(DataFileError.EmptyFile);

        // Excel kan spara en osynlig BOM-markering först i filen.
        header = header.TrimStart('﻿');

        // Svenska Excel använder ofta semikolon i stället för komma.
        char separator = header.Contains(';') && !header.Contains(',') ? ';' : ',';
        Columns columns = ParseHeader(SplitLine(header, separator, lineNumber), lineNumber);

        var result = new List<Transaction>();
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            lineNumber++;

            if (line.Trim().Length == 0)
                continue;

            List<string> fields = SplitLine(line, separator, lineNumber);
            if (fields.Count != columns.Count)
                throw new DataFileException(DataFileError.WrongColumnCount, lineNumber, fields.Count.ToString());

            result.Add(ParseTransaction(fields, columns, lineNumber));
        }

        return result;
    }

    /// <summary>Vilken kolumn varje fält finns i. Id är -1 om kolumnen saknas.</summary>
    private record Columns(int Id, int Date, int Type, int Description, int Category, int Amount, int Count);

    private static Columns ParseHeader(List<string> names, int lineNumber)
    {
        var lower = names.Select(n => n.Trim().ToLowerInvariant()).ToList();

        int Find(string[] accepted) => lower.FindIndex(accepted.Contains);

        var columns = new Columns(Find(IdNames), Find(DateNames), Find(TypeNames), Find(DescriptionNames),
            Find(CategoryNames), Find(AmountNames), names.Count);

        // Alla kolumner utom Id måste finnas, annars är det inte en transaktionsfil.
        if (columns.Date < 0 || columns.Type < 0 || columns.Description < 0 ||
            columns.Category < 0 || columns.Amount < 0)
        {
            throw new DataFileException(DataFileError.WrongFormat, lineNumber);
        }

        return columns;
    }

    private static Transaction ParseTransaction(List<string> fields, Columns columns, int lineNumber)
    {
        // ---- Datum ----
        string dateText = fields[columns.Date].Trim();
        if (!DateTime.TryParseExact(dateText, DateFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime date))
        {
            throw new DataFileException(DataFileError.InvalidDate, lineNumber, dateText);
        }

        // ---- Belopp ----
        string amountText = fields[columns.Amount].Trim();
        if (!TryParseAmount(amountText, out decimal amount))
            throw new DataFileException(DataFileError.InvalidAmount, lineNumber, amountText);

        // ---- Kategori ----
        string categoryText = fields[columns.Category].Trim();
        if (!CategoryParser.TryParse(categoryText, out Category category))
            throw new DataFileException(DataFileError.UnknownCategory, lineNumber, categoryText);

        string description = fields[columns.Description].Trim();

        // ---- Id (frivilligt, saknas det får transaktionen ett nytt) ----
        Guid id = Guid.NewGuid();
        string idText = columns.Id >= 0 ? fields[columns.Id].Trim() : "";
        if (idText.Length > 0 && (!Guid.TryParse(idText, out id) || id == Guid.Empty))
            throw new DataFileException(DataFileError.InvalidId, lineNumber, idText);

        // ---- Typ: här väljs vilken subklass som skapas ----
        string typeText = fields[columns.Type].Trim();
        Transaction transaction = typeText.ToLowerInvariant() switch
        {
            "income" or "inkomst" => new Income(description, amount, date, category) { Id = id },
            "expense" or "utgift" => new Expense(description, amount, date, category) { Id = id },
            _ => throw new DataFileException(DataFileError.InvalidType, lineNumber, typeText),
        };

        return transaction;
    }

    /// <summary>
    /// Läser ett belopp som "642.50" eller "642,50". Det måste vara större än 0 och
    /// avrundas till hela ören.
    /// </summary>
    public static bool TryParseAmount(string text, out decimal amount)
    {
        // Ta bort mellanslag som tusentalsavgränsare ("1 234,50").
        text = text.Replace(" ", "").Replace(" ", "");

        // Decimalkomma -> decimalpunkt, men bara om det inte redan finns en punkt.
        if (text.Contains(',') && !text.Contains('.'))
            text = text.Replace(',', '.');

        if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out amount)
            || amount <= 0)
        {
            return false;
        }

        amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        return amount > 0;
    }

    /// <summary>
    /// Delar upp en rad i fält. Fält inom citattecken får innehålla avskiljaren,
    /// och "" inuti citattecken betyder ett citattecken.
    /// </summary>
    public static List<string> SplitLine(string line, char separator, int lineNumber = 0)
    {
        var fields = new List<string>();
        var current = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (inQuotes)
            {
                if (c == '"' && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++; // hoppa över det andra citattecknet
                }
                else if (c == '"')
                {
                    inQuotes = false;
                }
                else
                {
                    current.Append(c);
                }
            }
            else if (c == '"')
            {
                inQuotes = true;
            }
            else if (c == separator)
            {
                fields.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        // Ett citattecken som aldrig stängs betyder att raden är trasig.
        if (inQuotes)
            throw new DataFileException(DataFileError.WrongColumnCount, lineNumber);

        fields.Add(current.ToString());
        return fields;
    }
}
