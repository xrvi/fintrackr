using System;
using System.Text.Json.Serialization;

namespace FinTrackr.Models;

/// <summary>En utgift minskar saldot.</summary>
public class Expense : Transaction
{
    [JsonConstructor]
    public Expense() { }

    public Expense(string description, decimal amount, DateTime date, Category category)
        : base(description, amount, date, category) { }

    [JsonIgnore]
    public override decimal SignedAmount => -Amount;

    [JsonIgnore]
    public override string TypeName => "Utgift";
}
