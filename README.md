# Automaton Editor

A desktop application for **designing, validating, and simulating Deterministic Finite Automata (DFA)**. Built with WPF and C#, it combines formal language theory with an interactive visual editor — useful for learning automata theory, prototyping state machines, and demonstrating desktop UI development skills.

---

## Overview

Automaton Editor lets you build finite automata on a canvas, define transitions over an alphabet, and run step-by-step simulations on input strings. The app enforces DFA rules (exactly one start state, no conflicting transitions for the same symbol from a state) and provides immediate visual feedback during simulation.

The project was developed as part of a **formal languages and automata theory** course, with a focus on clean separation between domain logic, presentation, and visualization.

---

## Key Features

### Visual Editor
- **Create states** by double-clicking on the canvas
- **Drag and reposition** states; the canvas expands automatically
- Mark states as **initial** or **accepting**
- Customize appearance: fill/border colors (RGB sliders), radius, and stroke thickness
- Add **transitions** between states with comma-separated symbol labels (e.g. `a,b`)
- Select and delete states or transitions

### DFA Validation
- Ensures **exactly one initial state**
- Prevents **non-deterministic transitions** (duplicate symbols from the same source state)
- Validates imported JSON files with descriptive error messages
- Derives the alphabet **Σ** automatically from transition labels

### Simulation Engine
- Enter an input word and validate it against the current alphabet
- **Step forward / step back** through the computation
- **Animated playback** with adjustable speed
- Visual highlighting of the active state, transition, and current input symbol
- **State history** panel showing each step of the run
- Clear accept/reject result when the word is fully processed

### Import / Export
- **JSON import/export** — portable automaton format with metadata, positions, and styling
- **Image export** — save the diagram as PNG or JPEG for reports and documentation
- Sample automata included in the `Examples/` folder

---

## Tech Stack

| Layer | Technology |
|-------|------------|
| Language | C# 12 |
| Framework | .NET 9 (Windows) |
| UI | WPF (XAML) |
| Pattern | MVVM |
| Serialization | System.Text.Json |

---

## Architecture

The codebase follows a **layered MVVM structure**:

```
AutomatonEditor/
├── Models/          # Domain entities (State, Transition, Automaton, JSON DTOs)
├── ViewModels/      # MainViewModel, commands, simulation logic
├── Visuals/         # Presentation helpers (geometry, colors, registry)
├── Converters/      # WPF value converters for data binding
├── Examples/        # Sample JSON automata
├── MainWindow.xaml  # Main UI layout
└── App.xaml         # Application entry point
```

**Design highlights:**

- **MVVM with data binding** — UI stays declarative; business logic lives in `MainViewModel`
- **`RelayCommand`** — reusable `ICommand` implementation with `CanExecute` guards tied to edit/simulation mode
- **`AutomatonRegistry`** — separates visual state (paths, colors, selection) from domain models without polluting `State`/`Transition`
- **`TransitionVisuals`** — computes arrow geometry, self-loop paths, and label placement when states move
- **Mode switching** — edit mode vs. simulation mode with command availability and UI locking
- **JSON persistence** — structured export/import with validation on load

---

## Getting Started

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- Windows (WPF target: `net9.0-windows`)

### Run the application

```bash
git clone <repository-url>
cd AutomatonEditor
dotnet run
```

### Build a release

```bash
dotnet build -c Release
```

---

## Usage

1. **Create an automaton** — double-click the canvas to add states; use the sidebar to mark initial/accepting states and style them.
2. **Add transitions** — pick source and target states, enter symbols, and click *Add transition*.
3. **Simulate** — type an input word in the bottom panel, then use *Next*, *Previous*, or *Start* to run the automaton.
4. **Save your work** — use *File → Export* for JSON or *Export as image* for a diagram snapshot.
5. **Load examples** — import files from `Examples/` (e.g. automaton accepting strings with an even number of zeros).

---

## JSON Format

Automata are stored as JSON with three main sections:

- **`meta`** — description, alphabet, creation timestamp
- **`states`** — id, name, position, initial/accepting flags, appearance
- **`transitions`** — from/to state ids and input symbols

Example automata are provided in `Examples/automaton.json`, `Examples/ends_with_ab.json`, and `Examples/moj_automaton.json`.

---

## Skills Demonstrated

This project showcases practical experience with:

- **Desktop UI development** — WPF layouts, custom control templates, canvas-based diagrams
- **MVVM and data binding** — observable collections, converters, command patterns
- **Object-oriented design** — separation of models, view models, and visual presentation
- **Algorithm implementation** — DFA simulation, determinism checks, transition matching
- **File I/O and serialization** — JSON schema design, validation, error handling
- **Custom graphics** — dynamic path geometry for transitions and self-loops

---

## License

This project was created for educational purposes. Feel free to explore the code and use it as a reference.
