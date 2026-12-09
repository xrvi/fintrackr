using CommunityToolkit.Mvvm.ComponentModel;
using FinTrackr.Localization;

namespace FinTrackr.ViewModels;

public abstract class ViewModelBase : ObservableObject
{
    /// <summary>Texterna på valt språk. I XAML: {Binding Loc.T.NågonText}.</summary>
    public LocalizationService Loc => LocalizationService.Instance;
}
