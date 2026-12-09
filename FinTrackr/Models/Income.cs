using System;
using System.Text.Json.Serialization;

namespace FinTrackr.Models;

/// <summary>En inkomst ökar saldot.</summary>
public class Income : Transaction
{
    [JsonConstructor]
    public Income() { }

    public Income(string description, decimal amount, DateTime date, Category category)
        : base(description, amount, date, category) { }

    [JsonIgnore]
    public override decimal SignedAmount => Amount;

    [JsonIgnore]
    public override string TypeName => "Inkomst";
}
