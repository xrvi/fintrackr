using Avalonia.Media;
using FinTrackr.Models;

namespace FinTrackr.ViewModels;

/// <summary>
/// En "tårtbit" i cirkeldiagrammet: summan för en kategori och hur stor andel
/// den är av totalen. Används både av PieChart (ritar) och av förklaringen (legend).
/// </summary>
public record CategorySlice(Category Category, decimal Amount, double Fraction, IBrush Brush)
{
    /// <summary>Andelen i procent, t.ex. 34,5.</summary>
    public double Percent => Fraction * 100;
}
