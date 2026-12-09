using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrackr.Models;
using FinTrackr.Services;

namespace FinTrackr.ViewModels;

/// <summary>
/// Huvudsidan för ett inloggat konto. Här finns all logik för att
/// lägga till/ta bort transaktioner, filtrera listan och räkna ut saldot.
/// </summary>
public partial class DashboardViewModel : ViewModelBase
{
    private readonly Account _account;
    private readonly AccountStorage _storage;
    private readonly Action _onLogout;
    private readonly Action _onOpenSettings;

    // ---------- Kontoinformation ----------

    public string AccountId => _account.Id;
    public string AccountName => _account.Name;

    // ---------- Flikarna för budget och fil (egna ViewModels) ----------

    public BudgetViewModel Budget { get; }
    public DataFileViewModel Files { get; }

    // ---------- Summering (räknas om efter varje ändring) ----------

    public decimal Balance => _account.Balance;
    public decimal TotalIncome => _account.Transactions.OfType<Income>().Sum(t => t.Amount);
    public decimal TotalExpenses => _account.Transactions.OfType<Expense>().Sum(t => t.Amount);
    public bool IsBalanceNegative => Balance < 0;

    // ---------- Cirkeldiagram per kategori ----------

    public IReadOnlyList<CategorySlice> IncomeSlices => CreateSlices(_account.Transactions.OfType<Income>());
    public IReadOnlyList<CategorySlice> ExpenseSlices => CreateSlices(_account.Transactions.OfType<Expense>());
    public bool HasIncome => IncomeSlices.Count > 0;
    public bool HasExpenses => ExpenseSlices.Count > 0;

    /// <summary>
    /// Fasta färger per kategori, så att t.ex. "Mat" alltid har samma färg i båda diagrammen.
    /// </summary>
    private static readonly Dictionary<Category, IBrush> CategoryBrushes = new()
    {
        [Category.Salary] = new SolidColorBrush(Color.Parse("#2E8B57")),
        [Category.Benefits] = new SolidColorBrush(Color.Parse("#3B82F6")),
        [Category.Food] = new SolidColorBrush(Color.Parse("#F59E0B")),
        [Category.Housing] = new SolidColorBrush(Color.Parse("#8B5CF6")),
        [Category.Transport] = new SolidColorBrush(Color.Parse("#06B6D4")),
        [Category.Entertainment] = new SolidColorBrush(Color.Parse("#EC4899")),
        [Category.Clothing] = new SolidColorBrush(Color.Parse("#EF4444")),
        [Category.Other] = new SolidColorBrush(Color.Parse("#94A3B8")),
    };

    /// <summary>Grupperar transaktionerna per kategori, störst först.</summary>
    private static IReadOnlyList<CategorySlice> CreateSlices(IEnumerable<Transaction> transactions)
    {
        var totals = transactions
            .GroupBy(t => t.Category)
            .Select(g => (Category: g.Key, Amount: g.Sum(t => t.Amount)))
            .Where(x => x.Amount > 0)
            .OrderByDescending(x => x.Amount)
            .ToList();

        decimal total = totals.Sum(x => x.Amount);

        return totals
            .Select(x => new CategorySlice(x.Category, x.Amount, (double)(x.Amount / total), CategoryBrushes[x.Category]))
            .ToList();
    }

    // ---------- Listan och filtrering ----------

    /// <summary>De transaktioner som syns i listan efter filtrering.</summary>
    public ObservableCollection<Transaction> VisibleTransactions { get; } = new();

    // Enum-värden; texten på valt språk visas med LocalizedEnumConverter i XAML.
    public IReadOnlyList<TransactionFilter> FilterOptions { get; } = Enum.GetValues<TransactionFilter>();

    [ObservableProperty] public partial TransactionFilter SelectedFilter { get; set; } = TransactionFilter.All;
    [ObservableProperty] public partial string SearchText { get; set; } = "";

    // Anropas automatiskt av CommunityToolkit när egenskaperna ändras.
    partial void OnSelectedFilterChanged(TransactionFilter value) => ApplyFilter();
    partial void OnSearchTextChanged(string value) => ApplyFilter();

    // ---------- Formulär för ny transaktion ----------

    public IReadOnlyList<Category> Categories { get; } = Enum.GetValues<Category>();

    /// <summary>Beloppet skrivs in i den valuta som är vald, t.ex. "Belopp ($)".</summary>
    public string AmountLabel => Loc.T.AmountIn(CurrencyService.Instance.Symbol);

    [ObservableProperty] public partial bool IsIncome { get; set; }
    [ObservableProperty] public partial string Description { get; set; } = "";
    [ObservableProperty] public partial decimal? Amount { get; set; }
    // DateTime? eftersom CalendarDatePicker.SelectedDate har den typen.
    [ObservableProperty] public partial DateTime? Date { get; set; } = DateTime.Today;
    [ObservableProperty] public partial Category Category { get; set; } = Category.Other;
    [ObservableProperty] public partial string? ErrorMessage { get; set; }

    /// <summary>Visas när en ny utgift gör att en budgetgräns överskrids.</summary>
    [ObservableProperty] public partial string? BudgetWarning { get; set; }

    // Används bara av förhandsvisningen i Rider (Design.DataContext).
    public DashboardViewModel() : this(CreateDesignAccount(), new AccountStorage(), () => { }, () => { }) { }

    public DashboardViewModel(Account account, AccountStorage storage, Action onLogout, Action onOpenSettings)
    {
        _account = account;
        _storage = storage;
        _onLogout = onLogout;
        _onOpenSettings = onOpenSettings;

        Budget = new BudgetViewModel(account, storage);
        // Efter en import ska listan, summorna och budgeten räknas om.
        Files = new DataFileViewModel(account, storage, Refresh);

        ApplyFilter();
    }

    [RelayCommand]
    private void AddTransaction()
    {
        string description = Description.Trim();

        if (description.Length == 0)
        {
            ErrorMessage = Loc.T.EnterDescription;
            return;
        }

        if (Amount is not > 0)
        {
            ErrorMessage = Loc.T.AmountMustBePositive;
            return;
        }

        // Beloppet skrivs in i vald valuta men sparas alltid i SEK.
        decimal amountInSek = CurrencyService.Instance.ToSek(Amount.Value);
        if (amountInSek <= 0)
        {
            // T.ex. 0,001 $ blir 0 kr efter avrundning till hela ören.
            ErrorMessage = Loc.T.AmountMustBePositive;
            return;
        }

        DateTime date = (Date ?? DateTime.Today).Date;

        // Här väljs vilken subklass som skapas. Resten av programmet behöver inte
        // veta skillnaden – det använder bara Transaction och SignedAmount.
        Transaction transaction = IsIncome
            ? new Income(description, amountInSek, date, Category)
            : new Expense(description, amountInSek, date, Category);

        _account.Transactions.Add(transaction);

        if (!TrySave())
        {
            _account.Transactions.Remove(transaction);
            return;
        }

        // Töm formuläret inför nästa transaktion.
        Description = "";
        Amount = null;
        ErrorMessage = null;
        Refresh();

        // Varna direkt om utgiften gör att en budgetgräns överskrids.
        BudgetWarning = Budget.GetWarningFor(transaction);
    }

    [RelayCommand]
    private void DeleteTransaction(Transaction? transaction)
    {
        if (transaction is null)
            return;

        int index = _account.Transactions.IndexOf(transaction);
        if (index < 0)
            return;

        _account.Transactions.RemoveAt(index);

        if (!TrySave())
        {
            _account.Transactions.Insert(index, transaction);
            return;
        }

        Refresh();
    }

    [RelayCommand]
    private void Logout()
    {
        Budget.Detach();
        _onLogout();
    }

    [RelayCommand]
    private void OpenSettings()
    {
        // Ett gammalt felmeddelande skulle annars stå kvar på fel språk.
        ErrorMessage = null;
        BudgetWarning = null;
        Files.ClearStatus();
        _onOpenSettings();
    }

    private bool TrySave()
    {
        try
        {
            _storage.Save(_account);
            return true;
        }
        catch (IOException ex)
        {
            ErrorMessage = Loc.T.CouldNotSave(ex.Message);
            return false;
        }
    }

    /// <summary>Uppdaterar listan och talar om för vyn att summorna har ändrats.</summary>
    private void Refresh()
    {
        ApplyFilter();
        OnPropertyChanged(nameof(Balance));
        OnPropertyChanged(nameof(TotalIncome));
        OnPropertyChanged(nameof(TotalExpenses));
        OnPropertyChanged(nameof(IsBalanceNegative));
        OnPropertyChanged(nameof(IncomeSlices));
        OnPropertyChanged(nameof(ExpenseSlices));
        OnPropertyChanged(nameof(HasIncome));
        OnPropertyChanged(nameof(HasExpenses));
        Budget.Recalculate();
    }

    private void ApplyFilter()
    {
        IEnumerable<Transaction> result = SelectedFilter switch
        {
            TransactionFilter.Income => _account.Transactions.OfType<Income>(),
            TransactionFilter.Expense => _account.Transactions.OfType<Expense>(),
            _ => _account.Transactions,
        };

        string search = SearchText.Trim();
        if (search.Length > 0)
        {
            result = result.Where(t =>
                t.Description.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                // Sök på kategorins namn på det valda språket ("Mat" eller "Food").
                Loc.T.CategoryName(t.Category).Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        VisibleTransactions.Clear();
        foreach (Transaction t in result.OrderByDescending(t => t.Date))
            VisibleTransactions.Add(t);
    }

    private static Account CreateDesignAccount() => new()
    {
        Id = "123456",
        Name = "Exempelkonto",
        Transactions =
        {
            new Income("Lön", 25000, DateTime.Today.AddDays(-10), Category.Salary),
            new Expense("Hyra", 8500, DateTime.Today.AddDays(-9), Category.Housing),
            new Expense("ICA", 642.50m, DateTime.Today.AddDays(-2), Category.Food),
            new Expense("SL-kort", 970, DateTime.Today.AddDays(-5), Category.Transport),
            new Income("Barnbidrag", 1250, DateTime.Today.AddDays(-3), Category.Benefits),
        },
    };
}
