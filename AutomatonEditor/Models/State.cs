using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AutomatonEditor;

public class State : INotifyPropertyChanged
{
    private double _x;
    private double _y;

    private bool _isInitial;
    private bool _isAccepting;
    private bool _isSelected;

    public int Id { get; set; }
    public string? Name { get; set; }

    public double X
    {
        get => _x;
        set
        {
            _x = value;
            OnPropertyChanged();
        }
    }

    public double Y
    {
        get => _y;
        set
        {
            _y = value;
            OnPropertyChanged();
        }
    }

    public bool IsInitial
    {
        get => _isInitial;
        set
        {
            _isInitial = value;
            OnPropertyChanged();
        }
    }

    public bool IsAccepting
    {
        get => _isAccepting;
        set
        {
            _isAccepting = value;
            OnPropertyChanged();
        }
    }

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            _isSelected = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
