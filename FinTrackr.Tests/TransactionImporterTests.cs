using FinTrackr.Models;
using FinTrackr.Services.Files;

namespace FinTrackr.Tests;

public class TransactionImporterTests
{
    [Fact]
    public void Merge_SkipsTransactionsThatAlreadyExist()
    {
        var existing = new Expense("ICA", 100, new DateTime(2026, 12, 1), Category.Food);
        var account = new Account { Id = "123456", Transactions = { existing } };

        var duplicate = new Expense("ICA", 100, existing.Date, Category.Food) { Id = existing.Id };
        var brandNew = new Income("Lön", 25000, new DateTime(2026, 12, 25), Category.Salary);

        ImportResult result = TransactionImporter.Merge(account, [duplicate, brandNew]);

        Assert.Equal(1, result.Added);
        Assert.Equal(1, result.Skipped);
        Assert.Equal(2, account.Transactions.Count);
        Assert.Same(existing, account.Transactions[0]); // den gamla är kvar
    }

    [Fact]
    public void Merge_SameFileTwice_AddsNothingSecondTime()
    {
        var account = new Account { Id = "123456" };
        var file = new List<Transaction> { new Expense("Buss", 39, new DateTime(2026, 12, 3), Category.Transport) };

        TransactionImporter.Merge(account, file);
        ImportResult second = TransactionImporter.Merge(account, file);

        Assert.Equal(0, second.Added);
        Assert.Single(account.Transactions);
    }
}
