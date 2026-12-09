using System.Globalization;
using FinTrackr.Models;
using FinTrackr.Services;

namespace FinTrackr.Tests;

public class BudgetCalculatorTests
{
    private static readonly DateTime December = new(2026, 12, 10);

    private static List<Transaction> SampleTransactions() =>
    [
        new Income("Lön", 25000, December, Category.Salary),
        new Expense("ICA", 600, December, Category.Food),
        new Expense("Coop", 400, December.AddDays(5), Category.Food),
        new Expense("Hyra", 8000, December, Category.Housing),
        // Förra månaden: ska inte räknas med i december.
        new Expense("ICA november", 999, new DateTime(2026, 11, 30), Category.Food),
    ];

    [Fact]
    public void SpentInMonth_CountsOnlyExpensesInThatMonth()
    {
        decimal spent = BudgetCalculator.SpentInMonth(SampleTransactions(), 2026, 12);

        Assert.Equal(9000m, spent); // 600 + 400 + 8000, inte lönen och inte november
    }

    [Fact]
    public void SpentInMonth_CanFilterOnCategory()
    {
        decimal spent = BudgetCalculator.SpentInMonth(SampleTransactions(), 2026, 12, Category.Food);

        Assert.Equal(1000m, spent);
    }

    // Beloppen skrivs som text, eftersom decimal inte kan stå direkt i ett attribut.
    [Theory]
    [InlineData(null, "500", BudgetStatus.NoLimit)]
    [InlineData("0", "500", BudgetStatus.NoLimit)]
    [InlineData("1000", "0", BudgetStatus.Ok)]
    [InlineData("1000", "799.99", BudgetStatus.Ok)]
    [InlineData("1000", "800", BudgetStatus.NearLimit)]   // exakt 80 % ger varning
    [InlineData("1000", "1000", BudgetStatus.NearLimit)]  // exakt på gränsen är inte överskridet
    [InlineData("1000", "1000.01", BudgetStatus.OverLimit)]
    public void GetStatus_ReturnsCorrectStatus(string? limit, string spent, BudgetStatus expected)
    {
        decimal? limitValue = limit is null ? null : decimal.Parse(limit, CultureInfo.InvariantCulture);

        Assert.Equal(expected, BudgetCalculator.GetStatus(limitValue, decimal.Parse(spent, CultureInfo.InvariantCulture)));
    }

    [Fact]
    public void BudgetLine_RemainingIsNegativeWhenOverLimit()
    {
        var line = new BudgetLine(Category.Food, 800, 1000);

        Assert.Equal(-200m, line.Remaining);
        Assert.Equal(1.25m, line.UsedFraction);
        Assert.Equal(BudgetStatus.OverLimit, line.Status);
    }

    [Fact]
    public void BudgetLine_WithoutLimitHasNoRemaining()
    {
        var line = new BudgetLine(Category.Food, null, 1000);

        Assert.Null(line.Remaining);
        Assert.Equal(0m, line.UsedFraction);
    }

    [Fact]
    public void CalculateCategories_GivesOneLinePerBudgetCategory()
    {
        var budget = new Budget();
        budget.SetCategoryLimit(Category.Food, 3000);

        var lines = BudgetCalculator.CalculateCategories(SampleTransactions(), budget, 2026, 12);

        Assert.Equal(Budget.BudgetCategories.Count, lines.Count);
        Assert.DoesNotContain(lines, l => l.Category == Category.Salary);

        BudgetLine food = lines.Single(l => l.Category == Category.Food);
        Assert.Equal(1000m, food.Spent);
        Assert.Equal(2000m, food.Remaining);
    }

    [Fact]
    public void FindExceeded_FindsTotalAndCategory()
    {
        var budget = new Budget();
        budget.SetMonthlyLimit(5000);                  // 9000 spenderat -> överskriden
        budget.SetCategoryLimit(Category.Food, 900);   // 1000 spenderat -> överskriden
        budget.SetCategoryLimit(Category.Housing, 9000); // 8000 spenderat -> ok

        var exceeded = BudgetCalculator.FindExceeded(SampleTransactions(), budget, 2026, 12);

        Assert.Equal(2, exceeded.Count);
        Assert.Contains(exceeded, l => l.Category is null && l.Remaining == -4000m);
        Assert.Contains(exceeded, l => l.Category == Category.Food && l.Remaining == -100m);
    }

    [Fact]
    public void FindExceeded_IsEmptyWithoutBudget()
    {
        Assert.Empty(BudgetCalculator.FindExceeded(SampleTransactions(), new Budget(), 2026, 12));
    }
}
