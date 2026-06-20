using System.Collections.ObjectModel;

namespace AutomatonEditor;

public class Automaton
{
    public ObservableCollection<State> States { get; set; } = new();
    public ObservableCollection<Transition> Transitions { get; set; } = new();
}
