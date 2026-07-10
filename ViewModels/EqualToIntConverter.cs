using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace BajiAdminSneaker.ViewModels;

/// <summary>
/// Converter: returns true if value equals parameter (both as int).
/// Usage: IsVisible="{Binding SelectedMenu, Converter={StaticResource EqualConverter}, ConverterParameter=0}"
/// </summary>
public class EqualToIntConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int intValue && parameter is string paramStr && int.TryParse(paramStr, out int paramInt))
        {
            return intValue == paramInt;
        }
        return false;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
