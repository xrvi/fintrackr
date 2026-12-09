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
/// kategorin sparades som svensk text ("Mat").
/// </summary>
public class CategoryJsonConverter : JsonConverter<Category>
{
    public override Category Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        string text = reader.GetString() ?? "";

        if (Enum.TryParse(text, ignoreCase: true, out Category category))
            return category;

        return text switch
        {
            "Lön" => Category.Salary,
            "Bidrag" => Category.Benefits,
            "Mat" => Category.Food,
            "Boende" => Category.Housing,
            "Nöje" => Category.Entertainment,
            "Kläder" => Category.Clothing,
            _ => Category.Other,
        };
    }

    public override void Write(Utf8JsonWriter writer, Category value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.ToString());
}
