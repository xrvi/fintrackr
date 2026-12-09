using System;
using System.IO;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrackr.Models;
using FinTrackr.Services;

namespace FinTrackr.ViewModels;

/// <summary>
/// Startsidan: logga in med ett konto-ID eller skapa ett nytt konto.
/// När det lyckas anropas <c>onLoggedIn</c> så att MainWindowViewModel byter sida.
/// </summary>
public partial class LauncherViewModel : ViewModelBase
{
    private readonly AccountStorage _storage;
    private readonly Action<Account> _onLoggedIn;
    private readonly Action _onOpenSettings;

    [ObservableProperty] public partial string AccountId { get; set; } = "";
    [ObservableProperty] public partial string NewAccountName { get; set; } = "";
    [ObservableProperty] public partial string? ErrorMessage { get; set; }

    // Används bara av förhandsvisningen i Rider (Design.DataContext).
    public LauncherViewModel() : this(new AccountStorage(), _ => { }, () => { }) { }

    public LauncherViewModel(AccountStorage storage, Action<Account> onLoggedIn, Action onOpenSettings)
    {
        _storage = storage;
        _onLoggedIn = onLoggedIn;
        _onOpenSettings = onOpenSettings;
    }

    [RelayCommand]
    private void Login()
    {
        string id = AccountId.Trim();

        if (!AccountStorage.IsValidId(id))
        {
            ErrorMessage = Loc.T.InvalidAccountId;
            return;
        }

        Account? account;
        try
        {
            account = _storage.Load(id);
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        {
            ErrorMessage = Loc.T.CouldNotReadAccount(ex.Message);
            return;
        }

        if (account is null)
        {
            ErrorMessage = Loc.T.AccountNotFound(id);
            return;
        }

        ErrorMessage = null;
        _onLoggedIn(account);
    }

    [RelayCommand]
    private void CreateAccount()
    {
        string name = NewAccountName.Trim();

        if (name.Length == 0)
        {
            ErrorMessage = Loc.T.EnterAccountName;
            return;
        }

        try
        {
            Account account = _storage.Create(name);
            ErrorMessage = null;
            _onLoggedIn(account);
        }
        catch (IOException ex)
        {
            ErrorMessage = Loc.T.CouldNotCreateAccount(ex.Message);
        }
    }

    [RelayCommand]
    private void OpenSettings()
    {
        // Ett gammalt felmeddelande skulle annars stå kvar på fel språk.
        ErrorMessage = null;
        _onOpenSettings();
    }
}
