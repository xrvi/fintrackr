using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using FinTrackr.ViewModels;

namespace FinTrackr.Controls;

/// <summary>
/// Ett enkelt cirkeldiagram som ritar en bit per <see cref="CategorySlice"/>.
/// Ingen extern diagram-bibliotek behövs – bitarna ritas direkt med geometri i Render.
/// </summary>
public class PieChart : Control
{
    public static readonly StyledProperty<IReadOnlyList<CategorySlice>?> SlicesProperty =
        AvaloniaProperty.Register<PieChart, IReadOnlyList<CategorySlice>?>(nameof(Slices));

    public IReadOnlyList<CategorySlice>? Slices
    {
        get => GetValue(SlicesProperty);
        set => SetValue(SlicesProperty, value);
    }

    /// <summary>Färgen på linjen mellan bitarna (sätts till bakgrundsfärgen i XAML).</summary>
    public static readonly StyledProperty<IBrush?> SeparatorBrushProperty =
        AvaloniaProperty.Register<PieChart, IBrush?>(nameof(SeparatorBrush), Brushes.White);

    public IBrush? SeparatorBrush
    {
        get => GetValue(SeparatorBrushProperty);
        set => SetValue(SeparatorBrushProperty, value);
    }

    static PieChart()
    {
        // Rita om diagrammet när en ny lista med bitar (eller ny kantfärg) sätts.
        AffectsRender<PieChart>(SlicesProperty, SeparatorBrushProperty);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        List<CategorySlice> slices = Slices?.Where(s => s.Fraction > 0).ToList() ?? new();
        if (slices.Count == 0)
            return;

        double radius = Math.Min(Bounds.Width, Bounds.Height) / 2 - 2;
        if (radius <= 0)
            return;

        var center = new Point(Bounds.Width / 2, Bounds.Height / 2);

        // Tunn kant i bakgrundsfärgen så att bitarna syns tydligt isär.
        var separator = new Pen(SeparatorBrush, 1.5);

        // En enda kategori = hela cirkeln. ArcTo kan inte rita 360°, så rita en ellips.
        if (slices.Count == 1)
        {
            context.DrawEllipse(slices[0].Brush, null, center, radius, radius);
            return;
        }

        double startAngle = -90; // Börja klockan tolv.
        foreach (CategorySlice slice in slices)
        {
            double sweep = slice.Fraction * 360;
            context.DrawGeometry(slice.Brush, separator, CreateSlice(center, radius, startAngle, sweep));
            startAngle += sweep;
        }
    }

    private static StreamGeometry CreateSlice(Point center, double radius, double startAngle, double sweep)
    {
        Point start = PointOnCircle(center, radius, startAngle);
        Point end = PointOnCircle(center, radius, startAngle + sweep);

        var geometry = new StreamGeometry();
        using (StreamGeometryContext ctx = geometry.Open())
        {
            ctx.BeginFigure(center, isFilled: true);
            ctx.LineTo(start);
            ctx.ArcTo(end, new Size(radius, radius), 0, isLargeArc: sweep > 180, SweepDirection.Clockwise);
            ctx.EndFigure(isClosed: true);
        }
        return geometry;
    }

    private static Point PointOnCircle(Point center, double radius, double angleDegrees)
    {
        double radians = angleDegrees * Math.PI / 180;
        return new Point(center.X + radius * Math.Cos(radians), center.Y + radius * Math.Sin(radians));
    }
}
