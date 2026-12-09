using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;

namespace FinTrackr.Services.Files;

/// <summary>Visar Avalonias vanliga fönster för att öppna och spara filer.</summary>
public class AvaloniaFileDialogService(IStorageProvider storageProvider) : IFileDialogService
{
    private static readonly FilePickerFileType JsonType = new("JSON") { Patterns = ["*.json"] };
    private static readonly FilePickerFileType CsvType = new("CSV") { Patterns = ["*.csv"] };

    public async Task<PickedFile?> PickFileToOpenAsync(string title)
    {
        IReadOnlyList<IStorageFile> files = await storageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = title,
            AllowMultiple = false,
            FileTypeFilter = [new FilePickerFileType("JSON / CSV") { Patterns = ["*.json", "*.csv"] }, JsonType, CsvType],
        });

        if (files.Count == 0)
            return null;

        return new PickedFile(files[0].Name, await files[0].OpenReadAsync());
    }

    public async Task<PickedFile?> PickFileToSaveAsync(string title, string suggestedName, ITransactionFileFormat format)
    {
        FilePickerFileType type = format.Extension == ".csv" ? CsvType : JsonType;

        IStorageFile? file = await storageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = title,
            SuggestedFileName = suggestedName,
            DefaultExtension = format.Extension,
            FileTypeChoices = [type],
            ShowOverwritePrompt = true,
        });

        if (file is null)
            return null;

        var stream = await file.OpenWriteAsync();

        // Skriver man över en större fil ska inget av det gamla innehållet ligga kvar på slutet.
        if (stream.CanSeek)
            stream.SetLength(0);

        return new PickedFile(file.Name, stream);
    }
}
