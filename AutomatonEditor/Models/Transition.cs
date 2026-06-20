using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AutomatonEditor;

public class Transition : INotifyPropertyChanged
{
    private State? _source;
    private State? _target;

    public State? Source
    {
        get => _source;
        set
        {
            if (_source != null)
            {
                _source.PropertyChanged -= State_PropertyChanged;
            }

            _source = value;

            if (_source != null)
            {
                _source.PropertyChanged += State_PropertyChanged;
            }

            RefreshCoordinates();
        }
    }

    public State? Target
    {
        get => _target;
        set
        {
            if (_target != null)
            {
                _target.PropertyChanged -= State_PropertyChanged;
            }

            _target = value;

            if (_target != null)
            {
                _target.PropertyChanged += State_PropertyChanged;
            }

            RefreshCoordinates();
        }
    }

    public double X1 => (_source?.X ?? 0) + AppConstants.StateEllipseSize / 2.0;
    public double Y1 => (_source?.Y ?? 0) + AppConstants.StateEllipseSize / 2.0;
    public double X2 => (_target?.X ?? 0) + AppConstants.StateEllipseSize / 2.0;
    public double Y2 => (_target?.Y ?? 0) + AppConstants.StateEllipseSize / 2.0;

    private void State_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == "X" || e.PropertyName == "Y")
        {
            RefreshCoordinates();
        }
    }

    private void RefreshCoordinates()
    {
        OnPropertyChanged(nameof(X1));
        OnPropertyChanged(nameof(Y1));
        OnPropertyChanged(nameof(X2));
        OnPropertyChanged(nameof(Y2));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
