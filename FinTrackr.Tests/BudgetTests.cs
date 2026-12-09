using System.Text.Json;
using FinTrackr.Models;

namespace FinTrackr.Tests;

public class BudgetTests
{
    [Fact]
    public void SetCategoryLimit_ZeroOrNullRemovesLimit()
    {
        var budget = new Budget();
        budget.SetCategoryLimit(Category.Food, 3000);
        Assert.Equal(3000m, budget.GetCategoryLimit(Category.Food));

        budget.SetCategoryLimit(Category.Food, 0);
        Assert.Null(budget.GetCategoryLimit(Category.Food));

        budget.SetCategoryLimit(Category.Food, 100);
        budget.SetCategoryLimit(Category.Food, null);
        Assert.Null(budget.GetCategoryLimit(Category.Food));
    }

    [Fact]
    public void NegativeLimit_Throws()
    {
        var budget = new Budget();

        Assert.Throws<ArgumentException>(() => budget.SetCategoryLimit(Category.Food, -1));
        Assert.Throws<ArgumentException>(() => budget.SetMonthlyLimit(-1));
    }

    [Fact]
    public void Account_WithBudget_SurvivesJsonRoundTrip()
    {
        var account = new Account { Id = "123456", Name = "Test" };
        account.Budget.SetMonthlyLimit(12000);
        account.Budget.SetCategoryLimit(Category.Food, 3000);

        string json = JsonSerializer.Serialize(account);
        Account copy = JsonSerializer.Deserialize<Account>(json)!;

        Assert.Equal(12000m, copy.Budget.MonthlyLimit);
        Assert.Equal(3000m, copy.Budget.GetCategoryLimit(Category.Food));
    }

    [Fact]
    public void OldAccountFile_WithoutBudget_GetsEmptyBudget()
    {
        const string oldJson = """{ "Id": "123456", "Name": "Gammalt konto", "Transactions": [] }""";

        Account account = JsonSerializer.Deserialize<Account>(oldJson)!;

        Assert.NotNull(account.Budget);
        Assert.Null(account.Budget.MonthlyLimit);
        Assert.Empty(account.Budget.CategoryLimits);
    }
}
