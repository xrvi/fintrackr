using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrackr.Localization;
using FinTrackr.Models;
using FinTrackr.Services;

namespace FinTrackr.ViewModels;

/// <summary>
/// Budgetfliken: gränser per kategori och totalt per månad, hur mycket som är kvar och
/// varningar när en gräns är överskriden. Uträkningarna görs i <see cref="BudgetCalculator"/>.
/// </summary>
public partial class BudgetViewModel : ViewModelBase
{
    private readonly Account _account;
    private readonly AccountStorage _storage;

    public BudgetViewModel(Account account, AccountStorage storage)
    {
        _account = account;
        _storage = storage;

        Total = new BudgetRowViewModel(null, account.Budget.MonthlyLimit);
        Rows = new ObservableCollection<BudgetRowViewModel>(
            Budget.BudgetCategories.Select(c => new BudgetRowViewModel(c, account.Budget.GetCategoryLimit(c))));

        // Byts språk eller valuta (i inställningarna) ska texter och belopp visas på nytt.
        LocalizationService.Instance.PropertyChanged += OnLanguageOrCurrencyChanged;
        CurrencyService.Instance.PropertyChanged += OnLanguageOrCurrencyChanged;

        Recalculate();
    }

    // ---------- Vald månad ----------

    /// <summary>Den första dagen i månaden som visas.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MonthLabel), nameof(IsCurrentMonth))]
    public partial DateTime SelectedMonth { get; set; } = FirstDayOfMonth(DateTime.Today);

    partial void OnSelectedMonthChanged(DateTime value) => Recalculate();

    /// <summary>T.ex. "December 2026".</summary>
    public string MonthLabel
    {
        get
        {
            string text = SelectedMonth.ToString("MMMM yyyy", CultureInfo.CurrentCulture);
            return char.ToUpper(text[0], CultureInfo.CurrentCulture) + text[1..];
        }
    }

    public bool IsCurrentMonth => SelectedMonth == FirstDayOfMonth(DateTime.Today);

    [RelayCommand]
    private void PreviousMonth() => SelectedMonth = SelectedMonth.AddMonths(-1);

    [RelayCommand]
    private void NextMonth() => SelectedMonth = SelectedMonth.AddMonths(1);

    [RelayCommand]
    private void GoToCurrentMonth() => SelectedMonth = FirstDayOfMonth(DateTime.Today);

    private static DateTime FirstDayOfMonth(DateTime date) => new(date.Year, date.Month, 1);

    // ---------- Rader och varningar ----------

    public BudgetRowViewModel Total { get; }
    public ObservableCollection<BudgetRowViewModel> Rows { get; }

    /// <summary>En text per överskriden gräns den valda månaden.</summary>
    public ObservableCollection<string> Warnings { get; } = new();

    [ObservableProperty] public partial bool HasWarnings { get; private set; }

    /// <summary>Flikens rubrik får en varningssymbol när en gräns är överskriden denna månad.</summary>
    public string TabHeader => CurrentMonthExceeded().Count > 0 ? Loc.T.BudgetTab + " ⚠" : Loc.T.BudgetTab;

    public string LimitLabel => Loc.T.LimitIn(CurrencyService.Instance.Symbol);

    [ObservableProperty] public partial string? StatusMessage { get; set; }
    [ObservableProperty] public partial bool IsStatusError { get; set; }

    /// <summary>Räknar om alla rader. Anropas när transaktioner eller gränser har ändrats.</summary>
    public void Recalculate()
    {
        int year = SelectedMonth.Year, month = SelectedMonth.Month;

        Total.SetLine(BudgetCalculator.CalculateTotal(_account.Transactions, _account.Budget, year, month));

        IReadOnlyList<BudgetLine> lines =
            BudgetCalculator.CalculateCategories(_account.Transactions, _account.Budget, year, month);
        foreach (BudgetRowViewModel row in Rows)
            row.SetLine(lines.First(l => l.Category == row.Category));

        Warnings.Clear();
        foreach (BudgetLine line in BudgetCalculator.FindExceeded(_account.Transactions, _account.Budget, year, month))
            Warnings.Add(WarningText(line));

        HasWarnings = Warnings.Count > 0;
        OnPropertyChanged(nameof(TabHeader));
    }

    /// <summary>
    /// Varningar som gäller en ny utgift: överskrider den kategorins gräns eller totalgränsen
    /// för sin månad? Används av huvudsidan direkt efter att en utgift har lagts till.
    /// </summary>
    public string? GetWarningFor(Transaction transaction)
    {
        if (transaction is not Expense)
            return null;

        var texts = BudgetCalculator
            .FindExceeded(_account.Transactions, _account.Budget, transaction.Date.Year, transaction.Date.Month)
            .Where(line => line.Category is null || line.Category == transaction.Category)
            .Select(WarningText)
            .ToList();

        return texts.Count > 0 ? "⚠ " + string.Join(" ", texts) : null;
    }

    private IReadOnlyList<BudgetLine> CurrentMonthExceeded() =>
        BudgetCalculator.FindExceeded(_account.Transactions, _account.Budget, DateTime.Today.Year, DateTime.Today.Month);

    private string WarningText(BudgetLine line)
    {
        string amount = CurrencyService.Instance.Format(-(line.Remaining ?? 0));
        return line.Category is { } category
            ? Loc.T.CategoryBudgetExceeded(Loc.T.CategoryName(category), amount)
            : Loc.T.TotalBudgetExceeded(amount);
    }

    // ---------- Spara ----------

    [RelayCommand]
    private void SaveBudget()
    {
        Budget budget = _account.Budget;

        // Spara en kopia av den gamla budgeten så att den kan återställas om sparandet misslyckas.
        decimal? oldMonthly = budget.MonthlyLimit;
        var oldLimits = new Dictionary<Category, decimal>(budget.CategoryLimits);

        try
        {
            budget.SetMonthlyLimit(Total.GetLimitInSek());
            foreach (BudgetRowViewModel row in Rows)
                budget.SetCategoryLimit(row.Category!.Value, row.GetLimitInSek());

            _storage.Save(_account);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            budget.MonthlyLimit = oldMonthly;
            budget.CategoryLimits = oldLimits;
            ShowStatus(ex is ArgumentException ? Loc.T.AmountMustBePositive : Loc.T.CouldNotSave(ex.Message), true);
            return;
        }

        ResetInputs();
        Recalculate();
        ShowStatus(Loc.T.BudgetSaved, false);
    }

    private void ShowStatus(string message, bool isError)
    {
        StatusMessage = message;
        IsStatusError = isError;
    }

    /// <summary>Fyller i alla fält med de sparade gränserna i vald valuta.</summary>
    private void ResetInputs()
    {
        Total.ResetInput(_account.Budget.MonthlyLimit);
        foreach (BudgetRowViewModel row in Rows)
            row.ResetInput(_account.Budget.GetCategoryLimit(row.Category!.Value));
    }

    private void OnLanguageOrCurrencyChanged(object? sender, PropertyChangedEventArgs e)
    {
        // Fälten visar belopp i vald valuta, så de måste räknas om när valutan byts.
        if (e.PropertyName is nameof(CurrencyService.Currency) or nameof(CurrencyService.Rates))
            ResetInputs();

        // Ett gammalt meddelande skulle annars stå kvar på fel språk.
        StatusMessage = null;

        Total.RefreshTexts();
        foreach (BudgetRowViewModel row in Rows)
            row.RefreshTexts();

        OnPropertyChanged(nameof(MonthLabel));
        OnPropertyChanged(nameof(LimitLabel));
        Recalculate();
    }

    /// <summary>Slutar lyssna på språk och valuta. Anropas när man loggar ut.</summary>
    public void Detach()
    {
        LocalizationService.Instance.PropertyChanged -= OnLanguageOrCurrencyChanged;
        CurrencyService.Instance.PropertyChanged -= OnLanguageOrCurrencyChanged;
    }
}
