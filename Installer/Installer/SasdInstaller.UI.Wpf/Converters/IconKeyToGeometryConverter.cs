using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace SasdInstaller.UI.Wpf.Converters;

/// <summary>
/// Löst symbolische Icon-Schlüssel gegen lokal definierte Vektor-Geometrien auf.
/// </summary>
public sealed class IconKeyToGeometryConverter : IValueConverter
{
    /// <summary>
    /// Versucht einen Geometry-Resource-Key wie "Icon.Welcome" aus der WPF-ResourceMap zu lesen.
    /// </summary>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // Wert aus Binding oder ConverterParameter übernehmen.
        var rawKey = parameter as string ?? value as string;
        if (string.IsNullOrWhiteSpace(rawKey))
            return Geometry.Empty;

        var resourceKey = rawKey.StartsWith("Icon.", StringComparison.OrdinalIgnoreCase)
            ? rawKey
            : $"Icon.{rawKey}";

        if (Application.Current.TryFindResource(resourceKey) is Geometry geometry)
            return geometry;

        // Fallback: neutrale Dokument-Geometrie statt harter Ausnahme.
        return Application.Current.TryFindResource("Icon.Summary") as Geometry ?? Geometry.Empty;
    }

    /// <summary>
    /// Wird nicht benötigt, da die Konvertierung nur in eine Richtung erfolgt.
    /// </summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => Binding.DoNothing;
}
