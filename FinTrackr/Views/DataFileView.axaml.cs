using Avalonia;
using Avalonia.Controls;
using FinTrackr.Services.Files;
using FinTrackr.ViewModels;

namespace FinTrackr.Views;

public partial class DataFileView : UserControl
{
    public DataFileView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Fönstren för att välja fil kräver att vyn sitter i ett fönster. Därför ger vyn sin
    /// ViewModel en <see cref="IFileDialogService"/> först när den visas.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ConnectFileDialogs();
    }

    protected override void OnDataContextChanged(System.EventArgs e)
    {
        base.OnDataContextChanged(e);
        ConnectFileDialogs();
    }

    private void ConnectFileDialogs()
    {
        if (DataContext is DataFileViewModel vm && TopLevel.GetTopLevel(this) is { } topLevel)
            vm.FileDialogs = new AvaloniaFileDialogService(topLevel.StorageProvider);
    }
}
