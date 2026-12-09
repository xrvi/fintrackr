using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace FinTrackr.Models;

/// <summary>Ett konto identifieras med ett ID på 6 siffror och äger sina transaktioner.</summary>
public class Account
{
    public string Id { get; init; } = "";
    public string Name { get; set; } = "";
    public DateTime CreatedAt { get; init; } = DateTime.Now;

    // Listan har typen Transaction, men innehåller Income- och Expense-objekt.
    public List<Transaction> Transactions { get; init; } = new();

    // Polymorfism: varje transaktion vet själv om den ska räknas som plus eller minus.
    [JsonIgnore]
    public decimal Balance => Transactions.Sum(t => t.SignedAmount);
}
