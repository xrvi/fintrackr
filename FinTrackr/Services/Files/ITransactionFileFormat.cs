using System.Collections.Generic;
using System.IO;
using FinTrackr.Models;

namespace FinTrackr.Services.Files;

/// <summary>
/// Ett filformat som transaktioner kan sparas i och läsas från. Det finns en klass per
/// format (JSON och CSV). Resten av appen använder bara det här gränssnittet, så det går
/// att lägga till fler format utan att ändra något annat (polymorfism).
///
/// Formaten arbetar med TextReader/TextWriter i stället för filnamn. Då kan enhetstesterna
/// använda StringReader/StringWriter och behöver inga riktiga filer.
/// </summary>
public interface ITransactionFileFormat
{
    /// <summary>Filändelsen, t.ex. ".json".</summary>
    string Extension { get; }

    /// <summary>Skriver transaktionerna. Beloppen skrivs i SEK.</summary>
    void Write(IEnumerable<Transaction> transactions, TextWriter writer);

    /// <summary>
    /// Läser alla transaktioner i filen. Om något i filen är fel kastas
    /// <see cref="DataFileException"/> och ingenting returneras (allt eller inget).
    /// </summary>
    IReadOnlyList<Transaction> Read(TextReader reader);
}

/// <summary>Väljer rätt format utifrån filnamnet.</summary>
public static class TransactionFileFormats
{
    public static ITransactionFileFormat Json { get; } = new JsonTransactionFormat();
    public static ITransactionFileFormat Csv { get; } = new CsvTransactionFormat();

    /// <summary>Returnerar formatet för filen, eller kastar DataFileException om ändelsen är okänd.</summary>
    public static ITransactionFileFormat FromFileName(string fileName)
    {
        string extension = Path.GetExtension(fileName).ToLowerInvariant();

        if (extension == Json.Extension)
            return Json;
        if (extension == Csv.Extension)
            return Csv;

        throw new DataFileException(DataFileError.UnknownFileType, value: Path.GetFileName(fileName));
    }
}
