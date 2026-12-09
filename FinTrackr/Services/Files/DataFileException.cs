using System;

namespace FinTrackr.Services.Files;

/// <summary>Vad som var fel med en fil som skulle importeras.</summary>
public enum DataFileError
{
    /// <summary>Filen är tom.</summary>
    EmptyFile,

    /// <summary>Filändelsen är varken .json eller .csv.</summary>
    UnknownFileType,

    /// <summary>Filen är större än vad som rimligen kan vara en transaktionsfil.</summary>
    FileTooLarge,

    /// <summary>Filen är inte giltig JSON (t.ex. en saknad klammer).</summary>
    InvalidJson,

    /// <summary>Filen är giltig JSON/CSV men inte en fil från FinTrackr (fel fält eller rubriker).</summary>
    WrongFormat,

    /// <summary>En CSV-rad har fel antal kolumner.</summary>
    WrongColumnCount,

    /// <summary>Ett belopp går inte att läsa eller är inte större än 0.</summary>
    InvalidAmount,

    /// <summary>Ett datum går inte att läsa.</summary>
    InvalidDate,

    /// <summary>Typen är varken inkomst eller utgift.</summary>
    InvalidType,

    /// <summary>Kategorin finns inte.</summary>
    UnknownCategory,

    /// <summary>Ett ID är inte ett giltigt GUID.</summary>
    InvalidId,
}

/// <summary>
/// Kastas när en importerad fil är trasig eller felaktig. Innehåller vad som var fel och
/// på vilken rad, så att vyn kan visa ett begripligt meddelande på rätt språk.
/// </summary>
public class DataFileException : Exception
{
    public DataFileError Error { get; }

    /// <summary>Raden i filen där felet finns (räknat från 1), eller null om det gäller hela filen.</summary>
    public int? LineNumber { get; }

    /// <summary>
    /// Numret på transaktionen i en JSON-fil där felet finns (räknat från 1). JSON-filer
    /// kontrolleras per transaktion i stället för per rad.
    /// </summary>
    public int? ItemNumber { get; init; }

    /// <summary>Värdet som inte gick att läsa, t.ex. "tolv kronor". Kan vara null.</summary>
    public string? Value { get; }

    public DataFileException(DataFileError error, int? lineNumber = null, string? value = null,
        Exception? innerException = null)
        : base($"{error}" + (lineNumber is null ? "" : $" (rad {lineNumber})") + (value is null ? "" : $": {value}"),
            innerException)
    {
        Error = error;
        LineNumber = lineNumber;
        Value = value;
    }
}
