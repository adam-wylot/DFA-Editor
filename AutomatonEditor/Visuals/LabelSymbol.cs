using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AutomatonEditor;

public class LabelSymbol : INotifyPropertyChanged
{
    private bool _isCurrent;

    public string Value { get; set; } = string.Empty;
    public string Suffix { get; set; } = string.Empty;

    public bool IsCurrent
    {
        get => _isCurrent;
        set
        {
            _isCurrent = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
