using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FinTrackr.Models;

/// <summary>
/// Kategorier sparas som en enum i stället för text. Då är datan oberoende av språk:
/// samma transaktion visas som "Mat" på svenska och "Food" på engelska.
/// </summary>
[JsonConverter(typeof(CategoryJsonConverter))]
public enum Category
{
    Salary,
    Benefits,
    Food,
    Housing,
    Transport,
    Entertainment,
    Clothing,
    Other,
}

/// <summary>
/// Sparar kategorin som sitt namn ("Food") i JSON-filen. Kan också läsa äldre filer där
/// kategorin sparades som svensk text ("Mat"). Okänd text blir "Övrigt" så att gamla
/// kontofiler alltid går att öppna.
/// </summary>
public class CategoryJsonConverter : JsonConverter<Category>
{
    public override Category Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        CategoryParser.TryParse(reader.GetString(), out Category category) ? category : Category.Other;

    public override void Write(Utf8JsonWriter writer, Category value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.ToString());

    // Behövs när kategorin används som nyckel i en Dictionary (t.ex. budgetens gränser).
    public override Category ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Read(ref reader, typeToConvert, options);

    public override void WriteAsPropertyName(Utf8JsonWriter writer, Category value, JsonSerializerOptions options) =>
        writer.WritePropertyName(value.ToString());
}

/// <summary>Gör om text till en kategori. Används både av JSON-filerna och CSV-importen.</summary>
public static class CategoryParser
{
    /// <summary>
    /// Tolkar både enum-namnet ("Food") och den svenska texten ("Mat").
    /// Returnerar false om texten inte är någon känd kategori.
    /// </summary>
    public static bool TryParse(string? text, out Category category)
    {
        text = text?.Trim() ?? "";

        // Enum.TryParse godtar även siffror ("3"), men det vill vi inte tillåta.
        if (text.Length > 0 && !char.IsAsciiDigit(text[0]) && Enum.TryParse(text, ignoreCase: true, out category))
            return true;

        Category? swedish = text.ToLowerInvariant() switch
        {
            "lön" => Category.Salary,
            "bidrag" => Category.Benefits,
            "mat" => Category.Food,
            "boende" => Category.Housing,
            "nöje" => Category.Entertainment,
            "kläder" => Category.Clothing,
            "övrigt" => Category.Other,
            _ => null,
        };

        category = swedish ?? Category.Other;
        return swedish is not null;
    }
}
