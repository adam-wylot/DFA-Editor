using System;
using System.Globalization;
using System.Windows.Data;

namespace AutomatonEditor.Converters;

public class StateVisualsConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is State state)
        {
            return AutomatonRegistry.GetVisuals(state);
        }

        return new StateVisuals();
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}
