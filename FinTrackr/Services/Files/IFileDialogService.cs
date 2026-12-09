using System;
using System.IO;
using System.Threading.Tasks;

namespace FinTrackr.Services.Files;

/// <summary>En fil som användaren har valt, med en öppen ström att läsa från eller skriva till.</summary>
public sealed record PickedFile(string Name, Stream Stream) : IAsyncDisposable
{
    public ValueTask DisposeAsync() => Stream.DisposeAsync();
}

/// <summary>
/// Öppnar fönstren där man väljer fil. ViewModels känner bara till det här gränssnittet,
/// inte Avalonia-fönstren, så att logiken inte blandas ihop med vyn (MVVM).
/// Returnerar null om användaren avbryter.
/// </summary>
public interface IFileDialogService
{
    Task<PickedFile?> PickFileToOpenAsync(string title);

    Task<PickedFile?> PickFileToSaveAsync(string title, string suggestedName, ITransactionFileFormat format);
}
