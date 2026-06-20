namespace AutomatonEditor.ViewModels;

public class WordCharacter
{
    public char Value { get; set; }
    public int Index { get; set; }
    public bool IsCurrent => MainViewModel.CurrentInstance != null && MainViewModel.CurrentInstance.CurrentWordIndex == Index;
}