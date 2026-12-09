using System;
using System.Collections.Generic;
using System.Linq;

namespace FinTrackr.Models;

/// <summary>
/// Gränser för hur mycket man vill spendera per månad. Beloppen sparas i SEK, precis som
/// transaktionerna, så att budgeten inte ändras när man byter valuta i inställningarna.
/// </summary>
public class Budget
{
    /// <summary>Kategorier som det är rimligt att budgetera utgifter för (inte lön och bidrag).</summary>
    public static IReadOnlyList<Category> BudgetCategories { get; } =
        Enum.GetValues<Category>().Where(c => c is not (Category.Salary or Category.Benefits)).ToList();

    /// <summary>Gräns för alla utgifter under en månad. null betyder att det inte finns någon gräns.</summary>
    public decimal? MonthlyLimit { get; set; }

    /// <summary>Gräns per kategori och månad. En kategori som saknas här har ingen gräns.</summary>
    public Dictionary<Category, decimal> CategoryLimits { get; set; } = new();

    /// <summary>Gränsen för en kategori, eller null om den inte har någon.</summary>
    public decimal? GetCategoryLimit(Category category) =>
        CategoryLimits.TryGetValue(category, out decimal limit) ? limit : null;

    /// <summary>Sätter gränsen för en kategori. null eller 0 tar bort gränsen.</summary>
    public void SetCategoryLimit(Category category, decimal? limit)
    {
        ValidateLimit(limit);

        if (limit is null or 0)
            CategoryLimits.Remove(category);
        else
            CategoryLimits[category] = limit.Value;
    }

    /// <summary>Sätter totalgränsen per månad. null eller 0 tar bort gränsen.</summary>
    public void SetMonthlyLimit(decimal? limit)
    {
        ValidateLimit(limit);
        MonthlyLimit = limit is null or 0 ? null : limit;
    }

    private static void ValidateLimit(decimal? limit)
    {
        if (limit < 0)
            throw new ArgumentException("En budgetgräns kan inte vara negativ.", nameof(limit));
    }
}
