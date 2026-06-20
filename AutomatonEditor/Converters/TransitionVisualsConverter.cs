using System;
using System.Globalization;
using System.Windows.Data;

namespace AutomatonEditor.Converters;

public class TransitionVisualsConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Transition transition)
        {
            return AutomatonRegistry.GetVisuals(transition);
        }

        return new TransitionVisuals(new Transition());
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}
