using System.Globalization;
using System.Windows.Data;

namespace SasdInstaller.UI.Wpf.Converters;

/// <summary>
/// Hilft beim Binden von RadioButtons an Enum-Werte.
/// </summary>
public sealed class EnumToBooleanConverter : IValueConverter
{
    /// <inheritdoc />
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is null || parameter is null)
            return false;

        return value.Equals(parameter);
    }

    /// <inheritdoc />
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool isChecked && isChecked && parameter is not null)
            return parameter;

        return Binding.DoNothing;
    }
}
