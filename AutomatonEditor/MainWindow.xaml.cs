using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using AutomatonEditor.ViewModels;
using Microsoft.Win32;

namespace AutomatonEditor;

public partial class MainWindow : Window
{
    private MainViewModel _viewModel;
    private bool _isDragging = false;
    private Point _clickPosition;
    private Point _stateStartPosition;
    private FrameworkElement? _draggedElement;

    private static readonly JsonSerializerOptions s_jsonOptions = new JsonSerializerOptions
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public MainWindow()
    {
        InitializeComponent();
        _viewModel = new MainViewModel();
        DataContext = _viewModel;
    }

    private void MainGrid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (_viewModel.IsSimulationActive)
        {
            return;
        }

        switch (e.ClickCount)
        {
            case 1:
                _viewModel.ClearSelection();
                break;
            case 2:
                var position = e.GetPosition(MainGrid);
                double r = AppConstants.StateEllipseSize / 2f;
                double newX = position.X - r;
                double newY = position.Y - r;

                if (newX < 0)
                {
                    newX = 0;
                }

                if (newY < 0)
                {
                    newY = 0;
                }

                _viewModel.AddState(newX, newY);
                EnsureCanvasContains(newX + AppConstants.StateEllipseSize, newY + AppConstants.StateEllipseSize);
                break;
        }
    }

    private void EnsureCanvasContains(double x, double y)
    {
        const double margin = 100;

        if (x + margin > MainGrid.MinWidth)
        {
            MainGrid.MinWidth = x + margin;
        }

        if (y + margin > MainGrid.MinHeight)
        {
            MainGrid.MinHeight = y + margin;
        }
    }

    private void State_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (_viewModel.IsSimulationActive)
        {
            return;
        }

        if (sender is FrameworkElement fe && fe.DataContext is State state)
        {
            _viewModel.SetSelectedState(state);
            _isDragging = true;
            _clickPosition = e.GetPosition(MainGrid);
            _stateStartPosition = new Point(state.X, state.Y);
            _draggedElement = fe;
            fe.CaptureMouse();
            e.Handled = true;
        }
    }

    private void State_MouseMove(object sender, MouseEventArgs e)
    {
        if (_isDragging && _draggedElement?.DataContext is State state)
        {
            var currentPos = e.GetPosition(MainGrid);
            double newX = _stateStartPosition.X + (currentPos.X - _clickPosition.X);
            double newY = _stateStartPosition.Y + (currentPos.Y - _clickPosition.Y);

            if (newX < 0)
            {
                newX = 0;
            }

            if (newY < 0)
            {
                newY = 0;
            }

            state.X = newX;
            state.Y = newY;
            EnsureCanvasContains(state.X + AppConstants.StateEllipseSize, state.Y + AppConstants.StateEllipseSize);
        }
    }

    private void State_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (_isDragging)
        {
            _isDragging = false;
            _draggedElement?.ReleaseMouseCapture();
            _draggedElement = null;
        }
    }

    private void Transition_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (_viewModel.IsSimulationActive)
        {
            return;
        }

        if (sender is FrameworkElement fe && fe.DataContext is Transition transition)
        {
            _viewModel.SetSelectedTransition(transition);
            e.Handled = true;
        }
    }

    private void InitialCheckBox_Checked(object sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedState != null)
        {
            _viewModel.UncheckOtherInitialStates(_viewModel.SelectedState);
        }
    }

    private string ResolveExamplesPath()
    {
        string candidate = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Examples");

        if (Directory.Exists(candidate))
        {
            return candidate;
        }

        try
        {
            var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);

            for (int i = 0; i < 6 && dir != null; i++, dir = dir.Parent)
            {
                string projExamples = Path.Combine(dir.FullName, "Examples");

                if (Directory.Exists(projExamples))
                {
                    return projExamples;
                }
            }
        }
        catch
        {
        }

        return AppDomain.CurrentDomain.BaseDirectory;
    }

    private void MenuImport_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog ofd = new OpenFileDialog { Filter = "JSON Files (*.json)|*.json" };
        ofd.InitialDirectory = ResolveExamplesPath();

        if (ofd.ShowDialog() == true)
        {
            try
            {
                string contents = File.ReadAllText(ofd.FileName);
                var data = JsonSerializer.Deserialize<AutomatonData>(contents, s_jsonOptions);

                if (data == null)
                {
                    throw new Exception("Plik jest pusty lub uszkodzony.");
                }

                _viewModel.LoadAutomaton(data);

                foreach (var s in _viewModel.Automaton.States)
                {
                    EnsureCanvasContains(s.X + AppConstants.StateEllipseSize, s.Y + AppConstants.StateEllipseSize);
                }
            }
            catch (JsonException jex)
            {
                MessageBox.Show("Błąd parsowania pliku JSON:\n\n" + jex.Message, "Błąd pliku", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd walidacji:\n\n" + ex.Message, "Błąd pliku", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void MenuExport_Click(object sender, RoutedEventArgs e)
    {
        SaveFileDialog sfd = new SaveFileDialog { Filter = "JSON Files (*.json)|*.json", FileName = "automaton.json" };

        if (sfd.ShowDialog() == true)
        {
            try
            {
                var data = _viewModel.SaveAutomaton();
                string contents = JsonSerializer.Serialize(data, s_jsonOptions);
                File.WriteAllText(sfd.FileName, contents);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd zapisu pliku:\n\n" + ex.Message, "Błąd eksportu", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void MenuExportImage_Click(object sender, RoutedEventArgs e)
    {
        SaveFileDialog sfd = new SaveFileDialog
        {
            Filter = "PNG Image (*.png)|*.png|JPEG Image (*.jpg;*.jpeg)|*.jpg;*.jpeg",
            FileName = "automaton.png"
        };

        if (sfd.ShowDialog() == true)
        {
            try
            {
                RenderTargetBitmap bmp = new RenderTargetBitmap(
                    (int)MainGrid.ActualWidth, (int)MainGrid.ActualHeight,
                    96, 96, PixelFormats.Pbgra32);
                bmp.Render(MainGrid);

                string extension = Path.GetExtension(sfd.FileName).ToLowerInvariant();
                BitmapEncoder encoder;

                if (extension == ".jpg" || extension == ".jpeg")
                {
                    encoder = new JpegBitmapEncoder { QualityLevel = 95 };
                }
                else
                {
                    encoder = new PngBitmapEncoder();
                }

                encoder.Frames.Add(BitmapFrame.Create(bmp));

                using (var stream = File.Create(sfd.FileName))
                {
                    encoder.Save(stream);
                }

                MessageBox.Show("Obraz wyeksportowany.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd: " + ex.Message);
            }
        }
    }

    private void MenuClearAutomaton_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.IsSimulationActive)
        {
            return;
        }

        _viewModel.ClearAutomaton();
        MainGrid.MinWidth = 1500;
        MainGrid.MinHeight = 1000;
    }

    private void InitialCheckBox_Unchecked(object sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedState != null && !_viewModel.Automaton.States.Any(s => s.IsInitial))
        {
            _viewModel.SelectedState.IsInitial = true;
        }
    }
}
