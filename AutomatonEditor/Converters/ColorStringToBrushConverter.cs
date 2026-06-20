using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace AutomatonEditor.Converters;

public class ColorStringToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string s && !string.IsNullOrEmpty(s))
        {
            try
            {
                object? result = new BrushConverter().ConvertFromString(s);

                if (result is SolidColorBrush brush)
                {
                    return brush;
                }
            }
            catch
            {
            }
        }

        return Brushes.Transparent;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}
