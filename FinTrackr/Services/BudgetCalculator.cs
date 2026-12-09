using System;
using System.Collections.Generic;
using System.Linq;
using FinTrackr.Models;

namespace FinTrackr.Services;

/// <summary>Hur det går för en budgetgräns.</summary>
public enum BudgetStatus
{
    /// <summary>Ingen gräns är satt.</summary>
    NoLimit,

    /// <summary>Under varningsnivån.</summary>
    Ok,

    /// <summary>Minst 80 % av gränsen är använd, men den är inte överskriden.</summary>
    NearLimit,

    /// <summary>Man har spenderat mer än gränsen.</summary>
    OverLimit,
}

/// <summary>
/// Resultatet för en budgetgräns under en månad. Category är null för totalgränsen.
/// Alla belopp är i SEK.
/// </summary>
public record BudgetLine(Category? Category, decimal? Limit, decimal Spent)
{
    /// <summary>Hur mycket som är kvar. Negativt om gränsen är överskriden, null om ingen gräns finns.</summary>
    public decimal? Remaining => Limit - Spent;

    /// <summary>Hur stor del av gränsen som är använd, t.ex. 0,5 för hälften. 0 om ingen gräns finns.</summary>
    public decimal UsedFraction => Limit > 0 ? Spent / Limit.Value : 0;

    public BudgetStatus Status => BudgetCalculator.GetStatus(Limit, Spent);
}

/// <summary>
/// Räknar ut hur mycket som har spenderats och hur mycket som är kvar av budgeten.
/// Klassen har inga beroenden till vyn, så den är lätt att enhetstesta.
/// </summary>
public static class BudgetCalculator
{
    /// <summary>Från den här andelen av gränsen visas en varning ("nära gränsen").</summary>
    public const decimal WarningThreshold = 0.8m;

    /// <summary>Summan av utgifterna under en viss månad, eventuellt bara för en kategori.</summary>
    public static decimal SpentInMonth(IEnumerable<Transaction> transactions, int year, int month,
        Category? category = null)
    {
        return transactions
            .OfType<Expense>()
            .Where(t => t.Date.Year == year && t.Date.Month == month)
            .Where(t => category is null || t.Category == category)
            .Sum(t => t.Amount);
    }

    public static BudgetStatus GetStatus(decimal? limit, decimal spent)
    {
        if (limit is not > 0)
            return BudgetStatus.NoLimit;

        if (spent > limit)
            return BudgetStatus.OverLimit;

        return spent >= limit * WarningThreshold ? BudgetStatus.NearLimit : BudgetStatus.Ok;
    }

    /// <summary>Totalgränsen för månaden jämfört med alla utgifter den månaden.</summary>
    public static BudgetLine CalculateTotal(IEnumerable<Transaction> transactions, Budget budget, int year, int month) =>
        new(null, budget.MonthlyLimit, SpentInMonth(transactions, year, month));

    /// <summary>En rad per kategori i <see cref="Budget.BudgetCategories"/>.</summary>
    public static IReadOnlyList<BudgetLine> CalculateCategories(IEnumerable<Transaction> transactions, Budget budget,
        int year, int month)
    {
        // ToList så att transaktionerna bara gås igenom en gång om de kommer från en LINQ-fråga.
        List<Transaction> list = transactions.ToList();

        return Budget.BudgetCategories
            .Select(c => new BudgetLine(c, budget.GetCategoryLimit(c), SpentInMonth(list, year, month, c)))
            .ToList();
    }

    /// <summary>Alla gränser (total och per kategori) som är överskridna den månaden.</summary>
    public static IReadOnlyList<BudgetLine> FindExceeded(IEnumerable<Transaction> transactions, Budget budget,
        int year, int month)
    {
        List<Transaction> list = transactions.ToList();

        return CalculateCategories(list, budget, year, month)
            .Prepend(CalculateTotal(list, budget, year, month))
            .Where(line => line.Status == BudgetStatus.OverLimit)
            .ToList();
    }
}
