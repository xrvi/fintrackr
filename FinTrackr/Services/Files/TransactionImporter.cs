using System.Collections.Generic;
using System.Linq;
using FinTrackr.Models;

namespace FinTrackr.Services.Files;

/// <summary>Hur det gick att importera: hur många som lades till och hur många som redan fanns.</summary>
public record ImportResult(int Added, int Skipped);

/// <summary>
/// Lägger till importerade transaktioner i ett konto. Transaktioner med ett Id som redan
/// finns i kontot hoppas över, så att man kan importera samma fil två gånger utan dubbletter.
/// </summary>
public static class TransactionImporter
{
    public static ImportResult Merge(Account account, IEnumerable<Transaction> imported)
    {
        var existingIds = account.Transactions.Select(t => t.Id).ToHashSet();
        int added = 0, skipped = 0;

        foreach (Transaction t in imported)
        {
            // HashSet.Add returnerar false om Id:t redan fanns (också dubbletter i själva filen).
            if (existingIds.Add(t.Id))
            {
                account.Transactions.Add(t);
                added++;
            }
            else
            {
                skipped++;
            }
        }

        return new ImportResult(added, skipped);
    }
}
