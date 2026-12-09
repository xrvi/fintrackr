using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrackr.Models;
using FinTrackr.Services;
using FinTrackr.Services.Files;

namespace FinTrackr.ViewModels;

/// <summary>
/// Fliken för att spara (exportera) och läsa (importera) transaktioner som JSON eller CSV.
/// Själva filformaten finns i Services/Files – den här klassen sköter bara flödet och felen.
/// </summary>
public partial class DataFileViewModel : ViewModelBase
{
    /// <summary>Större filer än så här läses inte (en vanlig export är några kilobyte).</summary>
    public const long MaxImportBytes = 10 * 1024 * 1024;

    private readonly Account _account;
    private readonly AccountStorage _storage;
    private readonly Action _onImported;

    public DataFileViewModel(Account account, AccountStorage storage, Action onImported)
    {
        _account = account;
        _storage = storage;
        _onImported = onImported;
    }

    /// <summary>Sätts av vyn (DataFileView), eftersom fönstren för att välja fil hör till vyn.</summary>
    public IFileDialogService? FileDialogs { get; set; }

    [ObservableProperty] public partial string? StatusMessage { get; set; }
    [ObservableProperty] public partial bool IsError { get; set; }

    [RelayCommand]
    private Task ExportJsonAsync() => ExportAsync(TransactionFileFormats.Json);

    [RelayCommand]
    private Task ExportCsvAsync() => ExportAsync(TransactionFileFormats.Csv);

    private async Task ExportAsync(ITransactionFileFormat format)
    {
        if (_account.Transactions.Count == 0)
        {
            ShowStatus(Loc.T.NothingToExport, true);
            return;
        }

        if (FileDialogs is null)
        {
            ShowStatus(Loc.T.FileDialogUnavailable, true);
            return;
        }

        string suggestedName = $"FinTrackr_{_account.Id}_{DateTime.Today:yyyy-MM-dd}{format.Extension}";

        try
        {
            await using PickedFile? file = await FileDialogs.PickFileToSaveAsync(Loc.T.ExportHeader, suggestedName, format);
            if (file is null)
                return; // användaren avbröt

            // UTF-8 med BOM gör att Excel visar å, ä och ö rätt i CSV-filen.
            await using (var writer = new StreamWriter(file.Stream, new UTF8Encoding(true), leaveOpen: true))
            {
                format.Write(_account.Transactions, writer);
            }

            ShowStatus(Loc.T.Exported(_account.Transactions.Count, file.Name), false);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowStatus(Loc.T.CouldNotWriteFile(ex.Message), true);
        }
    }

    [RelayCommand]
    private async Task ImportAsync()
    {
        if (FileDialogs is null)
        {
            ShowStatus(Loc.T.FileDialogUnavailable, true);
            return;
        }

        IReadOnlyList<Transaction> imported;
        try
        {
            await using PickedFile? file = await FileDialogs.PickFileToOpenAsync(Loc.T.ImportHeader);
            if (file is null)
                return; // användaren avbröt

            imported = ReadFile(file);
        }
        catch (DataFileException ex)
        {
            // Filen gick att öppna men innehållet var fel: visa vad och på vilken rad.
            ShowStatus(Loc.T.ImportError(ex), true);
            return;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowStatus(Loc.T.CouldNotReadFile(ex.Message), true);
            return;
        }

        ImportResult result = TransactionImporter.Merge(_account, imported);

        if (result.Added > 0 && !TrySaveOrUndo(imported))
            return;

        ShowStatus(Loc.T.Imported(result.Added, result.Skipped), false);
        _onImported();
    }

    /// <summary>Väljer format utifrån filändelsen och läser transaktionerna.</summary>
    public static IReadOnlyList<Transaction> ReadFile(PickedFile file)
    {
        ITransactionFileFormat format = TransactionFileFormats.FromFileName(file.Name);

        if (file.Stream.CanSeek && file.Stream.Length > MaxImportBytes)
            throw new DataFileException(DataFileError.FileTooLarge);

        using var reader = new StreamReader(file.Stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true,
            leaveOpen: true);
        return format.Read(reader);
    }

    /// <summary>Sparar kontot. Misslyckas det tas de importerade transaktionerna bort igen.</summary>
    private bool TrySaveOrUndo(IReadOnlyList<Transaction> imported)
    {
        try
        {
            _storage.Save(_account);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            var importedSet = imported.ToHashSet();
            _account.Transactions.RemoveAll(importedSet.Contains);
            ShowStatus(Loc.T.CouldNotSave(ex.Message), true);
            return false;
        }
    }

    private void ShowStatus(string message, bool isError)
    {
        StatusMessage = message;
        IsError = isError;
    }

    /// <summary>Tar bort gamla meddelanden, t.ex. innan språket byts.</summary>
    public void ClearStatus() => StatusMessage = null;
}
