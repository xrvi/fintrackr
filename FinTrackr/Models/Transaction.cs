using System;
using System.Text.Json.Serialization;

namespace FinTrackr.Models;

/// <summary>
/// Basklass för alla transaktioner. Den är abstrakt: man kan inte skapa en "Transaction",
/// bara en Income eller en Expense. Det som skiljer dem åt (tecknet på beloppet och namnet)
/// är abstrakta medlemmar som varje subklass själv implementerar (polymorfism).
///
/// JsonPolymorphic/JsonDerivedType gör att listan kan sparas till JSON och läsas tillbaka
/// som rätt subklass – ett "type"-fält i filen talar om vilken klass det är.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(Income), "income")]
[JsonDerivedType(typeof(Expense), "expense")]
public abstract class Transaction
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Description { get; set; } = "";

    /// <summary>Beloppet sparas alltid som ett positivt tal. Se <see cref="SignedAmount"/>.</summary>
    public decimal Amount { get; set; }

    public DateTime Date { get; set; } = DateTime.Today;
    public Category Category { get; set; } = Category.Other;

    // Används av JSON-inläsningen.
    protected Transaction() { }

    protected Transaction(string description, decimal amount, DateTime date, Category category)
    {
        if (amount <= 0)
            throw new ArgumentException("Beloppet måste vara större än 0.", nameof(amount));

        Description = description;
        Amount = amount;
        Date = date;
        Category = category;
    }

    /// <summary>
    /// Beloppet med tecken: positivt för inkomster, negativt för utgifter.
    /// Saldot är summan av SignedAmount för alla transaktioner.
    /// </summary>
    [JsonIgnore]
    public abstract decimal SignedAmount { get; }

    /// <summary>Namnet på transaktionstypen, t.ex. "Inkomst".</summary>
    [JsonIgnore]
    public abstract string TypeName { get; }

    public override string ToString() =>
        $"{Date:yyyy-MM-dd} {TypeName}: {Description} ({Category}) {SignedAmount:N2} kr";
}
