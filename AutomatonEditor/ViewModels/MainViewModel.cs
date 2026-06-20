using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using AutomatonEditor;

namespace AutomatonEditor.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    public static MainViewModel? CurrentInstance { get; private set; }

    public Automaton Automaton { get; } = new();
    private int _stateCounter = 0;

    private State? _cmbSourceState;
    private State? _cmbTargetState;
    private State? _selectedState;
    private Transition? _selectedTransition;
    private string _transitionLabel = string.Empty;

    private string _inputWord = string.Empty;
    private int _currentWordIndex = -1;
    private bool _isSimulationActive = false;
    private State? _currentSimState;
    private string _simulationStatus = "Wprowadź słowo i rozpocznij symulację.";
    private double _animationSpeedMs = 1000;
    private DispatcherTimer _timer;

    public ObservableCollection<string> Alphabet { get; } = new();
    public ObservableCollection<HistoryStep> History { get; } = new();

    public MainViewModel()
    {
        CurrentInstance = this;

        DeleteStateCommand = new RelayCommand(DeleteState, () => IsStateSelected && !IsSimulationActive);
        AddTransitionCommand = new RelayCommand(AddTransition, () =>
        {
            if (IsSimulationActive || CmbSourceState == null || CmbTargetState == null)
            {
                return false;
            }

            string cleanedLabel = GetCleanedTransitionLabel();
            return !string.IsNullOrEmpty(cleanedLabel) && IsTransitionDeterministic(cleanedLabel);
        });
        DeleteTransitionCommand = new RelayCommand(DeleteTransition, () => IsTransitionSelected && !IsSimulationActive);

        bool HasInitialState() => Automaton.States.Any(s => s.IsInitial);

        StepNextCommand = new RelayCommand(StepNext, () =>
                    HasInitialState() &&
                    !string.IsNullOrEmpty(InputWord) &&
                    IsWordValid &&
                    (_timer == null || !_timer.IsEnabled) &&
                    (!IsSimulationActive || (CurrentWordIndex < InputWord.Length && _currentSimState != null))
                );

        StepPreviousCommand = new RelayCommand(StepPrevious, () =>
            IsSimulationActive &&
            CurrentWordIndex > 0 &&
            (_timer == null || !_timer.IsEnabled)
        );

        StartAnimationCommand = new RelayCommand(StartAnimation, () =>
                    HasInitialState() &&
                    !string.IsNullOrEmpty(InputWord) &&
                    IsWordValid &&
                    (_timer == null || !_timer.IsEnabled) &&
                    (!IsSimulationActive || (CurrentWordIndex < InputWord.Length && _currentSimState != null))
                );
        StopAnimationCommand = new RelayCommand(StopAnimation, () => _timer != null && _timer.IsEnabled);

        ResetSimulationCommand = new RelayCommand(ResetSimulation, () =>
            HasInitialState() &&
            !string.IsNullOrEmpty(InputWord) &&
            IsWordValid
        );

        EndSimulationCommand = new RelayCommand(EndSimulation, () =>
            IsSimulationActive && (_timer == null || !_timer.IsEnabled)
        );

        _timer = new DispatcherTimer();
        _timer.Tick += Timer_Tick;
        UpdateTimerInterval();
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        if (CurrentWordIndex < InputWord.Length && _currentSimState != null)
        {
            StepNext();
        }
        else
        {
            StopAnimation();
        }

        CommandManager.InvalidateRequerySuggested();
    }

    public bool IsStateEditable => IsStateSelected && IsEditable;

    private void UpdateTimerInterval() => _timer.Interval = TimeSpan.FromMilliseconds(_animationSpeedMs);

    public ICommand DeleteStateCommand { get; }
    public ICommand AddTransitionCommand { get; }
    public ICommand DeleteTransitionCommand { get; }
    public ICommand StepNextCommand { get; }
    public ICommand StepPreviousCommand { get; }
    public ICommand StartAnimationCommand { get; }
    public ICommand StopAnimationCommand { get; }
    public ICommand ResetSimulationCommand { get; }
    public ICommand EndSimulationCommand { get; }

    public State? SelectedState
    {
        get => _selectedState;
        set
        {
            _selectedState = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsStateSelected));
            OnPropertyChanged(nameof(IsStateEditable));
            OnPropertyChanged(nameof(SelectedStateFillColor));
            OnPropertyChanged(nameof(SelectedStateBorderColor));
            OnPropertyChanged(nameof(SelectedStateRadius));
            OnPropertyChanged(nameof(SelectedStateBorderThickness));
            OnPropertyChanged(nameof(SelectedStateFillR));
            OnPropertyChanged(nameof(SelectedStateFillG));
            OnPropertyChanged(nameof(SelectedStateFillB));
            OnPropertyChanged(nameof(SelectedStateBorderR));
            OnPropertyChanged(nameof(SelectedStateBorderG));
            OnPropertyChanged(nameof(SelectedStateBorderB));
        }
    }

    public bool IsSimulationActive
    {
        get => _isSimulationActive;
        set
        {
            _isSimulationActive = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsEditable));
            OnPropertyChanged(nameof(IsStateEditable));
            OnPropertyChanged(nameof(ModeLabel));
        }
    }

    public string ModeLabel => IsSimulationActive ? "Tryb: Symulacja" : "Tryb: Edycja";

    public bool IsStateSelected => SelectedState != null;

    private void ColorToRgb(string hex, out byte r, out byte g, out byte b)
    {
        r = 0;
        g = 255;
        b = 255;

        try
        {
            if (string.IsNullOrEmpty(hex))
            {
                return;
            }

            var c = (Color)ColorConverter.ConvertFromString(hex);
            r = c.R;
            g = c.G;
            b = c.B;
        }
        catch
        {
            if (hex == "Cyan")
            {
                r = 0;
                g = 255;
                b = 255;
            }
            else if (hex == "Black")
            {
                r = 0;
                g = 0;
                b = 0;
            }
        }
    }

    public string SelectedStateFillColor
    {
        get => SelectedState != null ? AutomatonRegistry.GetVisuals(SelectedState).FillColor : "Cyan";
        set
        {
            if (SelectedState != null)
            {
                AutomatonRegistry.GetVisuals(SelectedState).FillColor = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedStateFillR));
                OnPropertyChanged(nameof(SelectedStateFillG));
                OnPropertyChanged(nameof(SelectedStateFillB));
            }
        }
    }

    public int SelectedStateFillR
    {
        get
        {
            ColorToRgb(SelectedStateFillColor, out byte r, out _, out _);
            return r;
        }
        set
        {
            SelectedStateFillColor = $"#{((byte)value):X2}{SelectedStateFillG:X2}{SelectedStateFillB:X2}";
        }
    }

    public int SelectedStateFillG
    {
        get
        {
            ColorToRgb(SelectedStateFillColor, out _, out byte g, out _);
            return g;
        }
        set
        {
            SelectedStateFillColor = $"#{SelectedStateFillR:X2}{((byte)value):X2}{SelectedStateFillB:X2}";
        }
    }

    public int SelectedStateFillB
    {
        get
        {
            ColorToRgb(SelectedStateFillColor, out _, out _, out byte b);
            return b;
        }
        set
        {
            SelectedStateFillColor = $"#{SelectedStateFillR:X2}{SelectedStateFillG:X2}{((byte)value):X2}";
        }
    }

    public string SelectedStateBorderColor
    {
        get => SelectedState != null ? AutomatonRegistry.GetVisuals(SelectedState).BorderColor : "Black";
        set
        {
            if (SelectedState != null)
            {
                AutomatonRegistry.GetVisuals(SelectedState).BorderColor = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedStateBorderR));
                OnPropertyChanged(nameof(SelectedStateBorderG));
                OnPropertyChanged(nameof(SelectedStateBorderB));
            }
        }
    }

    public int SelectedStateBorderR
    {
        get
        {
            ColorToRgb(SelectedStateBorderColor, out byte r, out _, out _);
            return r;
        }
        set
        {
            SelectedStateBorderColor = $"#{((byte)value):X2}{SelectedStateBorderG:X2}{SelectedStateBorderB:X2}";
        }
    }

    public int SelectedStateBorderG
    {
        get
        {
            ColorToRgb(SelectedStateBorderColor, out _, out byte g, out _);
            return g;
        }
        set
        {
            SelectedStateBorderColor = $"#{SelectedStateBorderR:X2}{((byte)value):X2}{SelectedStateBorderB:X2}";
        }
    }

    public int SelectedStateBorderB
    {
        get
        {
            ColorToRgb(SelectedStateBorderColor, out _, out _, out byte b);
            return b;
        }
        set
        {
            SelectedStateBorderColor = $"#{SelectedStateBorderR:X2}{SelectedStateBorderG:X2}{((byte)value):X2}";
        }
    }

    public double SelectedStateRadius
    {
        get => SelectedState != null ? AutomatonRegistry.GetVisuals(SelectedState).Radius : 25;
        set
        {
            if (SelectedState != null)
            {
                AutomatonRegistry.GetVisuals(SelectedState).Radius = value;
                OnPropertyChanged();
            }
        }
    }

    public double SelectedStateBorderThickness
    {
        get => SelectedState != null ? AutomatonRegistry.GetVisuals(SelectedState).BorderThickness : 2;
        set
        {
            if (SelectedState != null)
            {
                AutomatonRegistry.GetVisuals(SelectedState).BorderThickness = value;
                OnPropertyChanged();
            }
        }
    }

    public Transition? SelectedTransition
    {
        get => _selectedTransition;
        set
        {
            _selectedTransition = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsTransitionSelected));
        }
    }

    public bool IsTransitionSelected => SelectedTransition != null;

    public State? CmbSourceState
    {
        get => _cmbSourceState;
        set
        {
            _cmbSourceState = value;
            OnPropertyChanged();
        }
    }

    public State? CmbTargetState
    {
        get => _cmbTargetState;
        set
        {
            _cmbTargetState = value;
            OnPropertyChanged();
        }
    }

    public string TransitionLabel
    {
        get => _transitionLabel;
        set
        {
            _transitionLabel = value;
            OnPropertyChanged();
        }
    }

    public string InputWord
    {
        get => _inputWord;
        set
        {
            _inputWord = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Characters));
            OnPropertyChanged(nameof(IsWordValid));
            OnPropertyChanged(nameof(WordValidationMessage));
            ClearSimulation();
        }
    }

    public int CurrentWordIndex
    {
        get => _currentWordIndex;
        set
        {
            _currentWordIndex = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Characters));
        }
    }

    public bool IsEditable => !IsSimulationActive;

    public string SimulationStatus
    {
        get => _simulationStatus;
        set
        {
            _simulationStatus = value;
            OnPropertyChanged();
        }
    }

    public double AnimationSpeedMs
    {
        get => _animationSpeedMs;
        set
        {
            _animationSpeedMs = value;
            OnPropertyChanged();
            UpdateTimerInterval();
        }
    }

    public List<WordCharacter> Characters
    {
        get
        {
            var list = new List<WordCharacter>();

            if (string.IsNullOrEmpty(InputWord))
            {
                return list;
            }

            for (int i = 0; i < InputWord.Length; i++)
            {
                list.Add(new WordCharacter { Value = InputWord[i], Index = i });
            }

            return list;
        }
    }

    public bool IsWordValid
    {
        get
        {
            if (string.IsNullOrEmpty(InputWord))
            {
                return false;
            }

            foreach (char c in InputWord)
            {
                if (!Alphabet.Contains(c.ToString()))
                {
                    return false;
                }
            }

            return true;
        }
    }

    public string WordValidationMessage
    {
        get
        {
            if (string.IsNullOrEmpty(InputWord))
            {
                return "Wprowadź słowo wejściowe.";
            }

            if (IsWordValid)
            {
                return "Słowo poprawne.";
            }

            return "Słowo zawiera znaki spoza alfabetu!";
        }
    }

    public void AddState(double x, double y)
    {
        int id = _stateCounter++;
        var newState = new State { Id = id, Name = $"q{id}", X = x, Y = y };

        if (Automaton.States.Count == 0)
        {
            newState.IsInitial = true;
        }

        Automaton.States.Add(newState);
    }

    public void ClearSelection()
    {
        foreach (var state in Automaton.States)
        {
            state.IsSelected = false;
        }

        foreach (var t in Automaton.Transitions)
        {
            AutomatonRegistry.GetVisuals(t).IsSelected = false;
        }

        SelectedState = null;
        SelectedTransition = null;
    }

    public void SetSelectedState(State state)
    {
        ClearSelection();
        state.IsSelected = true;
        SelectedState = state;
    }

    public void SetSelectedTransition(Transition transition)
    {
        ClearSelection();
        AutomatonRegistry.GetVisuals(transition).IsSelected = true;
        SelectedTransition = transition;
    }

    public void UncheckOtherInitialStates(State currentInitialState)
    {
        foreach (var state in Automaton.States)
        {
            if (state != currentInitialState)
            {
                state.IsInitial = false;
            }
        }
    }

    public void RecalculateAlphabet()
    {
        var symbols = new HashSet<string>();

        foreach (var t in Automaton.Transitions)
        {
            var label = AutomatonRegistry.GetVisuals(t).Label;

            if (!string.IsNullOrWhiteSpace(label))
            {
                var parts = label.Split(',');

                foreach (var p in parts)
                {
                    string trimmed = p.Trim();

                    if (!string.IsNullOrEmpty(trimmed))
                    {
                        symbols.Add(trimmed);
                    }
                }
            }
        }

        Alphabet.Clear();

        foreach (var sym in symbols.OrderBy(s => s))
        {
            Alphabet.Add(sym);
        }

        OnPropertyChanged(nameof(IsWordValid));
        OnPropertyChanged(nameof(WordValidationMessage));
    }

    private void DeleteState()
    {
        if (SelectedState != null)
        {
            var transitionsToRemove = Automaton.Transitions
                .Where(t => t.Source == SelectedState || t.Target == SelectedState)
                .ToList();

            foreach (var t in transitionsToRemove)
            {
                Automaton.Transitions.Remove(t);
                AutomatonRegistry.Remove(t);
            }

            bool wasInitial = SelectedState.IsInitial;
            var stateToRemove = SelectedState;
            Automaton.States.Remove(SelectedState);
            AutomatonRegistry.Remove(stateToRemove);
            SelectedState = null;

            if (wasInitial && Automaton.States.Count > 0)
            {
                Automaton.States[0].IsInitial = true;
            }

            RecalculateAlphabet();
            TriggerAllGeometries();
        }
    }

    private bool IsTransitionDeterministic(string cleanedLabel)
    {
        if (CmbSourceState == null || string.IsNullOrEmpty(cleanedLabel))
        {
            return true;
        }

        var newSymbols = cleanedLabel.Split(',');
        var existingTransitions = Automaton.Transitions.Where(t => t.Source == CmbSourceState);

        foreach (var transition in existingTransitions)
        {
            var existingLabel = AutomatonRegistry.GetVisuals(transition).Label;

            if (string.IsNullOrEmpty(existingLabel))
            {
                continue;
            }

            var existingSymbols = existingLabel.Split(',').Select(s => s.Trim());

            if (newSymbols.Intersect(existingSymbols).Any())
            {
                return false;
            }
        }

        return true;
    }

    private void AddTransition()
    {
        if (CmbSourceState != null && CmbTargetState != null)
        {
            string cleanedLabel = GetCleanedTransitionLabel();

            if (string.IsNullOrEmpty(cleanedLabel) || !IsTransitionDeterministic(cleanedLabel))
            {
                return;
            }

            var tran = new Transition { Source = CmbSourceState, Target = CmbTargetState };
            AutomatonRegistry.GetVisuals(tran).Label = cleanedLabel;
            Automaton.Transitions.Add(tran);

            RecalculateAlphabet();
            TriggerAllGeometries();
            TransitionLabel = string.Empty;
        }
    }

    private void DeleteTransition()
    {
        if (SelectedTransition != null)
        {
            var transitionToRemove = SelectedTransition;
            Automaton.Transitions.Remove(SelectedTransition);
            AutomatonRegistry.Remove(transitionToRemove);
            SelectedTransition = null;
            RecalculateAlphabet();
            TriggerAllGeometries();
        }
    }

    public void TriggerAllGeometries()
    {
        foreach (var t in Automaton.Transitions)
        {
            AutomatonRegistry.GetVisuals(t).CalculateGeometry();
        }
    }

    private void ClearSimulationHighlights()
    {
        foreach (var s in Automaton.States)
        {
            AutomatonRegistry.GetVisuals(s).IsCurrent = false;
        }

        foreach (var t in Automaton.Transitions)
        {
            var vis = AutomatonRegistry.GetVisuals(t);
            vis.IsCurrent = false;
            vis.HighlightSymbol(null);
        }
    }

    private void InitializeSimulation()
    {
        StopAnimation();
        ClearSimulationHighlights();
        History.Clear();
        _currentSimState = Automaton.States.FirstOrDefault(s => s.IsInitial);

        if (_currentSimState == null)
        {
            SimulationStatus = "Błąd: Brak stanu początkowego!";
            return;
        }

        AutomatonRegistry.GetVisuals(_currentSimState).IsCurrent = true;
        CurrentWordIndex = 0;
        IsSimulationActive = true;
        SimulationStatus = $"Symulacja aktywna. Sterowanie w stanie {_currentSimState.Name}.";
    }

    public void StepNext()
    {
        if (!IsSimulationActive)
        {
            InitializeSimulation();
        }

        if (_currentSimState == null)
        {
            return;
        }

        if (CurrentWordIndex >= InputWord.Length)
        {
            FinishSimulation();
            CommandManager.InvalidateRequerySuggested();
            return;
        }

        char ch = InputWord[CurrentWordIndex];
        Transition? matchingTransition = null;

        foreach (var t in Automaton.Transitions)
        {
            if (t.Source == _currentSimState)
            {
                var label = AutomatonRegistry.GetVisuals(t).Label;

                if (!string.IsNullOrEmpty(label))
                {
                    var parts = label.Split(',').Select(p => p.Trim());

                    if (parts.Contains(ch.ToString()))
                    {
                        matchingTransition = t;
                        break;
                    }
                }
            }
        }

        ClearSimulationHighlights();

        if (matchingTransition == null)
        {
            SimulationStatus = $"Słowo ODRZUCONE! Brak przejścia ze stanu {_currentSimState.Name} dla '{ch}'.";
            StopAnimation();
            _currentSimState = null;
            CommandManager.InvalidateRequerySuggested();
            return;
        }

        History.Add(new HistoryStep { StateName = _currentSimState.Name ?? string.Empty, Character = ch.ToString() });

        var matchingVisuals = AutomatonRegistry.GetVisuals(matchingTransition);
        matchingVisuals.IsCurrent = true;
        matchingVisuals.HighlightSymbol(ch.ToString());

        _currentSimState = matchingTransition.Target;

        if (_currentSimState == null)
        {
            return;
        }

        AutomatonRegistry.GetVisuals(_currentSimState).IsCurrent = true;
        CurrentWordIndex++;

        SimulationStatus = $"Przejście do stanu {_currentSimState.Name}. Krok {CurrentWordIndex}.";

        if (CurrentWordIndex == InputWord.Length)
        {
            FinishSimulation();
        }

        CommandManager.InvalidateRequerySuggested();
    }

    public void StepPrevious()
    {
        if (!IsSimulationActive || History.Count == 0)
        {
            return;
        }

        int lastIdx = History.Count - 1;
        var prevStep = History[lastIdx];
        History.RemoveAt(lastIdx);

        ClearSimulationHighlights();
        CurrentWordIndex--;

        _currentSimState = Automaton.States.FirstOrDefault(s => s.Name == prevStep.StateName);

        if (_currentSimState != null)
        {
            AutomatonRegistry.GetVisuals(_currentSimState).IsCurrent = true;
        }

        if (CurrentWordIndex > 0 && History.Count > 0)
        {
            string intermediateSource = History.Last().StateName;
            char intermediateChar = InputWord[CurrentWordIndex - 1];

            var leadingTransition = Automaton.Transitions.FirstOrDefault(t =>
                t.Source != null && t.Source.Name == intermediateSource &&
                t.Target == _currentSimState &&
                AutomatonRegistry.GetVisuals(t).Label.Split(',').Select(p => p.Trim()).Contains(intermediateChar.ToString())
            );

            if (leadingTransition != null)
            {
                var vis = AutomatonRegistry.GetVisuals(leadingTransition);
                vis.IsCurrent = true;
                vis.HighlightSymbol(intermediateChar.ToString());
            }
        }

        SimulationStatus = $"Cofnięto do stanu {_currentSimState?.Name}. Krok {CurrentWordIndex}.";
        CommandManager.InvalidateRequerySuggested();
    }

    private void FinishSimulation()
    {
        StopAnimation();
        SimulationStatus = (_currentSimState != null && _currentSimState.IsAccepting) ? "Słowo ZAAKCEPTOWANE!" : "Słowo ODRZUCONE!";
        CommandManager.InvalidateRequerySuggested();
    }

    public void StartAnimation()
    {
        if (!IsSimulationActive)
        {
            InitializeSimulation();
        }

        if (_currentSimState != null)
        {
            _timer.Start();
        }

        CommandManager.InvalidateRequerySuggested();
    }

    public void StopAnimation()
    {
        if (_timer != null)
        {
            _timer.Stop();
        }

        CommandManager.InvalidateRequerySuggested();
    }

    public void ResetSimulation()
    {
        StopAnimation();
        ClearSimulationHighlights();
        History.Clear();

        var initial = Automaton.States.FirstOrDefault(s => s.IsInitial);

        if (initial != null && !string.IsNullOrEmpty(InputWord) && IsWordValid)
        {
            _currentSimState = initial;
            AutomatonRegistry.GetVisuals(_currentSimState).IsCurrent = true;
            CurrentWordIndex = 0;
            IsSimulationActive = true;
            SimulationStatus = $"Reset. Sterowanie wróciło do stanu {_currentSimState.Name}.";
        }
        else
        {
            CurrentWordIndex = -1;
            IsSimulationActive = false;
            _currentSimState = null;
            SimulationStatus = "Wprowadź słowo i rozpocznij symulację.";
        }

        CommandManager.InvalidateRequerySuggested();
    }

    private void ClearSimulation()
    {
        StopAnimation();
        ClearSimulationHighlights();
        History.Clear();
        CurrentWordIndex = -1;
        IsSimulationActive = false;
        _currentSimState = null;
        SimulationStatus = "Wprowadź słowo i rozpocznij symulację.";
        CommandManager.InvalidateRequerySuggested();
    }

    public void EndSimulation()
    {
        ClearSimulation();
        SimulationStatus = "Tryb edycji. Symulacja zakończona.";
    }

    public void ClearAutomaton()
    {
        ClearSimulation();

        foreach (var s in Automaton.States.ToList())
        {
            AutomatonRegistry.Remove(s);
        }

        foreach (var t in Automaton.Transitions.ToList())
        {
            AutomatonRegistry.Remove(t);
        }

        Automaton.States.Clear();
        Automaton.Transitions.Clear();

        SelectedState = null;
        SelectedTransition = null;
        CmbSourceState = null;
        CmbTargetState = null;
        TransitionLabel = string.Empty;
        InputWord = string.Empty;
        _stateCounter = 0;

        RecalculateAlphabet();
        CommandManager.InvalidateRequerySuggested();
    }

    public void LoadAutomaton(AutomatonData data)
    {
        ValidateAutomatonData(data);
        ClearSimulation();

        foreach (var s in Automaton.States.ToList())
        {
            AutomatonRegistry.Remove(s);
        }

        foreach (var t in Automaton.Transitions.ToList())
        {
            AutomatonRegistry.Remove(t);
        }

        Automaton.States.Clear();
        Automaton.Transitions.Clear();

        var idMap = new Dictionary<int, State>();

        foreach (var s in data.States)
        {
            var state = new State
            {
                Id = s.Id,
                Name = s.Name,
                X = s.Position.X,
                Y = s.Position.Y,
                IsInitial = s.IsStart,
                IsAccepting = s.IsAccepting
            };
            Automaton.States.Add(state);
            idMap[s.Id] = state;

            var vis = AutomatonRegistry.GetVisuals(state);
            vis.FillColor = s.Appearance.FillColor;
            vis.BorderColor = s.Appearance.StrokeColor;
            vis.Radius = s.Appearance.Radius;
            vis.BorderThickness = s.Appearance.StrokeThickness;
        }

        var grouped = new Dictionary<(int, int), List<string>>();

        foreach (var t in data.Transitions)
        {
            var key = (t.FromStateId, t.ToStateId);

            if (!grouped.ContainsKey(key))
            {
                grouped[key] = new List<string>();
            }

            if (!grouped[key].Contains(t.Symbol))
            {
                grouped[key].Add(t.Symbol);
            }
        }

        foreach (var kvp in grouped)
        {
            var src = idMap[kvp.Key.Item1];
            var tgt = idMap[kvp.Key.Item2];
            var tran = new Transition { Source = src, Target = tgt };
            AutomatonRegistry.GetVisuals(tran).Label = string.Join(",", kvp.Value);
            Automaton.Transitions.Add(tran);
        }

        int maxId = -1;

        foreach (var s in Automaton.States)
        {
            if (s.Id > maxId)
            {
                maxId = s.Id;
            }
        }

        _stateCounter = maxId + 1;

        RecalculateAlphabet();
        TriggerAllGeometries();
    }

    private void ValidateAutomatonData(AutomatonData data)
    {
        if (data.States == null || data.States.Count == 0)
        {
            throw new Exception("Automat musi posiadać co najmniej jeden stan.");
        }

        var stateIds = new HashSet<int>();
        var stateNames = new HashSet<string>();

        foreach (var s in data.States)
        {
            if (string.IsNullOrWhiteSpace(s.Name))
            {
                throw new Exception("Wykryto stan bez zdefiniowanej lub pustej nazwy.");
            }

            if (!stateNames.Add(s.Name))
            {
                throw new Exception($"Nazwa stanu '{s.Name}' duplikuje się w pliku.");
            }

            if (!stateIds.Add(s.Id))
            {
                throw new Exception($"Identyfikator stanu '{s.Id}' duplikuje się w pliku.");
            }

            if (s.Position == null)
            {
                throw new Exception($"Stan '{s.Name}' nie ma zdefiniowanej pozycji.");
            }

            if (s.Appearance == null)
            {
                throw new Exception($"Stan '{s.Name}' nie ma zdefiniowanego wyglądu.");
            }
        }

        int initialCount = data.States.Count(s => s.IsStart);

        if (initialCount == 0)
        {
            throw new Exception("Automat nie posiada zdefiniowanego stanu początkowego.");
        }

        if (initialCount > 1)
        {
            throw new Exception($"Wykryto {initialCount} stany początkowe. DFA musi mieć dokładnie jeden stan początkowy.");
        }

        if (data.Transitions != null)
        {
            var handledSymbolsPerState = new Dictionary<int, HashSet<string>>();

            foreach (var t in data.Transitions)
            {
                if (!stateIds.Contains(t.FromStateId))
                {
                    throw new Exception($"Przejście odwołuje się do nieistniejącego stanu źródłowego o id={t.FromStateId}.");
                }

                if (!stateIds.Contains(t.ToStateId))
                {
                    throw new Exception($"Przejście odwołuje się do nieistniejącego stanu docelowego o id={t.ToStateId}.");
                }

                if (string.IsNullOrWhiteSpace(t.Symbol))
                {
                    throw new Exception($"Przejście z id={t.FromStateId} do id={t.ToStateId} posiada pustą etykietę symbolu.");
                }

                if (!handledSymbolsPerState.ContainsKey(t.FromStateId))
                {
                    handledSymbolsPerState[t.FromStateId] = new HashSet<string>();
                }

                if (!handledSymbolsPerState[t.FromStateId].Add(t.Symbol))
                {
                    throw new Exception($"Błąd determinizmu (DFA): Ze stanu id={t.FromStateId} zdefiniowano więcej niż jedno przejście dla symbolu '{t.Symbol}'.");
                }
            }
        }
    }

    public AutomatonData SaveAutomaton()
    {
        var data = new AutomatonData
        {
            Meta = new MetaData
            {
                Description = "Automaton exported by AutomatonEditor",
                Alphabet = Alphabet.ToList(),
                Created = DateTime.UtcNow.ToString("o")
            }
        };

        foreach (var s in Automaton.States)
        {
            var vis = AutomatonRegistry.GetVisuals(s);
            data.States.Add(new StateData
            {
                Id = s.Id,
                Name = s.Name ?? string.Empty,
                IsStart = s.IsInitial,
                IsAccepting = s.IsAccepting,
                Position = new PositionData { X = s.X, Y = s.Y },
                Appearance = new AppearanceData
                {
                    Radius = vis.Radius,
                    FillColor = vis.FillColor,
                    StrokeColor = vis.BorderColor,
                    StrokeThickness = vis.BorderThickness
                }
            });
        }

        foreach (var t in Automaton.Transitions)
        {
            if (t.Source == null || t.Target == null)
            {
                continue;
            }

            var vis = AutomatonRegistry.GetVisuals(t);
            var symbols = (vis.Label ?? string.Empty)
                .Split(',')
                .Select(p => p.Trim())
                .Where(p => !string.IsNullOrEmpty(p));

            foreach (var sym in symbols)
            {
                data.Transitions.Add(new TransitionData
                {
                    FromStateId = t.Source.Id,
                    ToStateId = t.Target.Id,
                    Symbol = sym
                });
            }
        }

        return data;
    }

    private string GetCleanedTransitionLabel()
    {
        if (string.IsNullOrWhiteSpace(TransitionLabel))
        {
            return string.Empty;
        }

        var validSymbols = TransitionLabel.Split(',').Select(p => p.Trim()).Where(p => !string.IsNullOrEmpty(p)).Distinct().ToList();
        return string.Join(",", validSymbols);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
