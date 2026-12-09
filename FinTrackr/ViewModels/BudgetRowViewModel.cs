using System;
using CommunityToolkit.Mvvm.ComponentModel;
using FinTrackr.Models;
using FinTrackr.Services;

namespace FinTrackr.ViewModels;

/// <summary>
/// En rad i budgetfliken: antingen totalgränsen (Category == null) eller en kategori.
/// Användaren skriver gränsen i vald valuta, men den sparas i SEK.
/// </summary>
public partial class BudgetRowViewModel : ViewModelBase
{
    // Gränsen i SEK som den var när fältet fylldes i, och samma gräns i vald valuta.
    // Används för att inte ändra en sparad gräns bara för att omräkningen avrundar.
    private decimal? _savedLimitSek;
    private decimal? _shownLimit;

    public BudgetRowViewModel(Category? category, decimal? limitSek)
    {
        Category = category;
        Line = new BudgetLine(category, limitSek, 0);
        ResetInput(limitSek);
    }

    public Category? Category { get; }

    /// <summary>Gränsen som användaren skriver in, i vald valuta. null eller 0 = ingen gräns.</summary>
    [ObservableProperty] public partial decimal? LimitInput { get; set; }

    /// <summary>Den senast uträknade raden (spenderat, kvar, status).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasLimit), nameof(IsOverLimit), nameof(IsNearLimit), nameof(ProgressPercent),
        nameof(SpentText), nameof(StatusText))]
    public partial BudgetLine Line { get; private set; }

    public string Name => Category is { } c ? Loc.T.CategoryName(c) : Loc.T.AllExpenses;

    public bool HasLimit => Line.Status != BudgetStatus.NoLimit;
    public bool IsOverLimit => Line.Status == BudgetStatus.OverLimit;
    public bool IsNearLimit => Line.Status == BudgetStatus.NearLimit;

    /// <summary>Hur full stapeln är (0–100). Överskridna gränser visas som full stapel.</summary>
    public double ProgressPercent => Math.Min(100, (double)Line.UsedFraction * 100);

    /// <summary>T.ex. "642,50 kr av 3 000,00 kr".</summary>
    public string SpentText
    {
        get
        {
            string spent = CurrencyService.Instance.Format(Line.Spent);
            return Line.Limit is { } limit
                ? Loc.T.SpentOf(spent, CurrencyService.Instance.Format(limit))
                : Loc.T.SpentNoLimit(spent);
        }
    }

    /// <summary>T.ex. "2 357,50 kr kvar", "Överskriden med 250,00 kr" eller "Ingen gräns".</summary>
    public string StatusText
    {
        get
        {
            if (Line.Remaining is not { } remaining)
                return Loc.T.NoLimit;

            string amount = CurrencyService.Instance.Format(Math.Abs(remaining));
            return remaining < 0 ? Loc.T.ExceededBy(amount) : Loc.T.Remaining(amount);
        }
    }

    public void SetLine(BudgetLine line) => Line = line;

    /// <summary>Fyller i fältet med den sparade gränsen, omräknad till vald valuta.</summary>
    public void ResetInput(decimal? limitSek)
    {
        _savedLimitSek = limitSek;
        _shownLimit = limitSek is { } sek ? Math.Round(CurrencyService.Instance.FromSek(sek), 2) : null;
        LimitInput = _shownLimit;
    }

    /// <summary>
    /// Gränsen i SEK som ska sparas. Har fältet inte ändrats behålls den gamla gränsen exakt,
    /// annars räknas det inskrivna beloppet om till SEK.
    /// </summary>
    public decimal? GetLimitInSek()
    {
        if (LimitInput == _shownLimit)
            return _savedLimitSek;

        return LimitInput is > 0 ? CurrencyService.Instance.ToSek(LimitInput.Value) : null;
    }

    /// <summary>Talar om för vyn att alla texter ska hämtas på nytt (efter byte av språk eller valuta).</summary>
    public void RefreshTexts()
    {
        OnPropertyChanged(nameof(Name));
        OnPropertyChanged(nameof(SpentText));
        OnPropertyChanged(nameof(StatusText));
    }
}
