using System.ComponentModel;
using System.Runtime.CompilerServices;
using AutomatonEditor.ViewModels;

namespace AutomatonEditor;

public class StateVisuals : INotifyPropertyChanged
{
    private string _fillColor = "Cyan";
    private string _borderColor = "Black";
    private double _radius = 25;
    private double _borderThickness = 2;
    private bool _isCurrent = false;

    public string FillColor
    {
        get => _fillColor;
        set
        {
            _fillColor = value;
            OnPropertyChanged();
        }
    }

    public string BorderColor
    {
        get => _borderColor;
        set
        {
            _borderColor = value;
            OnPropertyChanged();
        }
    }

    public double Radius
    {
        get => _radius;
        set
        {
            _radius = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Diameter));
            OnPropertyChanged(nameof(InnerDiameter));
            OnPropertyChanged(nameof(Shift));

            if (MainViewModel.CurrentInstance != null)
            {
                MainViewModel.CurrentInstance.TriggerAllGeometries();
            }
        }
    }

    public double BorderThickness
    {
        get => _borderThickness;
        set
        {
            _borderThickness = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(InnerDiameter));
        }
    }

    public bool IsCurrent
    {
        get => _isCurrent;
        set
        {
            _isCurrent = value;
            OnPropertyChanged();
        }
    }

    public double Diameter => _radius * 2;
    public double InnerDiameter => System.Math.Max(4, (_radius - _borderThickness - 3) * 2);
    public double Shift => AppConstants.StateEllipseSize / 2.0 - _radius;

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
