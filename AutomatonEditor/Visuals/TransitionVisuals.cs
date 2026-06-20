using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using AutomatonEditor.ViewModels;

namespace AutomatonEditor;

public class TransitionVisuals : INotifyPropertyChanged
{
    private Transition _parent;
    private string _label = string.Empty;
    private bool _isSelected = false;
    private bool _isCurrent = false;
    private string _pathData = string.Empty;
    private double _labelX;
    private double _labelY;

    public ObservableCollection<LabelSymbol> Symbols { get; } = new();

    public TransitionVisuals(Transition parent)
    {
        _parent = parent;
        _parent.PropertyChanged += Parent_PropertyChanged;
        CalculateGeometry();
    }

    private void Parent_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == "X1" || e.PropertyName == "Y1" || e.PropertyName == "X2" || e.PropertyName == "Y2")
        {
            CalculateGeometry();
        }
    }

    public string Label
    {
        get => _label;
        set
        {
            _label = value;
            RebuildSymbols();
            OnPropertyChanged();

            if (MainViewModel.CurrentInstance != null)
            {
                MainViewModel.CurrentInstance.RecalculateAlphabet();
            }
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

    public bool IsCurrent
    {
        get => _isCurrent;
        set
        {
            _isCurrent = value;
            OnPropertyChanged();
        }
    }

    public string PathData
    {
        get => _pathData;
        set
        {
            _pathData = value;
            OnPropertyChanged();
        }
    }

    public double LabelX
    {
        get => _labelX;
        set
        {
            _labelX = value;
            OnPropertyChanged();
        }
    }

    public double LabelY
    {
        get => _labelY;
        set
        {
            _labelY = value;
            OnPropertyChanged();
        }
    }

    private void RebuildSymbols()
    {
        Symbols.Clear();

        if (string.IsNullOrWhiteSpace(_label))
        {
            return;
        }

        var parts = _label.Split(',').Select(s => s.Trim()).Where(s => !string.IsNullOrEmpty(s)).ToList();

        for (int i = 0; i < parts.Count; i++)
        {
            Symbols.Add(new LabelSymbol
            {
                Value = parts[i],
                Suffix = (i < parts.Count - 1) ? "," : string.Empty
            });
        }
    }

    public void HighlightSymbol(string? symbol)
    {
        foreach (var ls in Symbols)
        {
            ls.IsCurrent = symbol != null && ls.Value == symbol;
        }
    }

    private const double ArrowLen = 10.0;
    private const double ArrowHalfWidth = 5.0;

    private static string ArrowHead(double ex, double ey, double dirX, double dirY)
    {
        double n = Math.Sqrt(dirX * dirX + dirY * dirY);

        if (n < 1e-6)
        {
            n = 1;
        }

        double ux = dirX / n;
        double uy = dirY / n;
        double ax1 = ex - ux * ArrowLen + (-uy) * ArrowHalfWidth;
        double ay1 = ey - uy * ArrowLen + ux * ArrowHalfWidth;
        double ax2 = ex - ux * ArrowLen - (-uy) * ArrowHalfWidth;
        double ay2 = ey - uy * ArrowLen - ux * ArrowHalfWidth;

        return System.FormattableString.Invariant($" M {ex} {ey} L {ax1} {ay1} M {ex} {ey} L {ax2} {ay2}");
    }

    public void CalculateGeometry()
    {
        State? src = _parent.Source;
        State? tgt = _parent.Target;

        if (src == null || tgt == null)
        {
            return;
        }

        var srcVisuals = AutomatonRegistry.GetVisuals(src);
        var tgtVisuals = AutomatonRegistry.GetVisuals(tgt);
        double rSource = srcVisuals.Radius;
        double rTarget = tgtVisuals.Radius;
        double half = AppConstants.StateEllipseSize / 2.0;
        double cx1 = src.X + half;
        double cy1 = src.Y + half;
        double cx2 = tgt.X + half;
        double cy2 = tgt.Y + half;

        if (src == tgt)
        {
            double phi = Math.PI / 4;
            double sx = cx1 - rSource * Math.Sin(phi);
            double sy = cy1 - rSource * Math.Cos(phi);
            double ex = cx1 + rSource * Math.Sin(phi);
            double ey = sy;

            double loopGap = rSource * 0.9;
            double loopCx = cx1;
            double loopCy = sy - loopGap;

            double dxL = ex - loopCx;
            double dyL = ey - loopCy;
            double loopR = Math.Sqrt(dxL * dxL + dyL * dyL);

            double tangentX = -dyL;
            double tangentY = dxL;

            string body = System.FormattableString.Invariant($"M {sx} {sy} A {loopR} {loopR} 0 1 1 {ex} {ey}");
            PathData = body + ArrowHead(ex, ey, tangentX, tangentY);
            LabelX = loopCx - 8;
            LabelY = loopCy - loopR - 18;
        }
        else
        {
            bool hasReverse = false;

            if (MainViewModel.CurrentInstance != null)
            {
                foreach (var t in MainViewModel.CurrentInstance.Automaton.Transitions)
                {
                    if (t.Source == tgt && t.Target == src)
                    {
                        hasReverse = true;
                        break;
                    }
                }
            }

            double dx = cx2 - cx1;
            double dy = cy2 - cy1;
            double dist = Math.Sqrt(dx * dx + dy * dy);

            if (dist < 1)
            {
                return;
            }

            double nx = -dy / dist;
            double ny = dx / dist;

            if (hasReverse)
            {
                double offset = 30;
                double mx = (cx1 + cx2) / 2 + nx * offset;
                double my = (cy1 + cy2) / 2 + ny * offset;

                double dx1 = mx - cx1;
                double dy1 = my - cy1;
                double dist1 = Math.Sqrt(dx1 * dx1 + dy1 * dy1);

                if (dist1 < 1)
                {
                    dist1 = 1;
                }

                double sx = cx1 + (dx1 / dist1) * rSource;
                double sy = cy1 + (dy1 / dist1) * rSource;

                double dx2 = mx - cx2;
                double dy2 = my - cy2;
                double dist2 = Math.Sqrt(dx2 * dx2 + dy2 * dy2);

                if (dist2 < 1)
                {
                    dist2 = 1;
                }

                double ex = cx2 + (dx2 / dist2) * rTarget;
                double ey = cy2 + (dy2 / dist2) * rTarget;

                double tangentX = ex - mx;
                double tangentY = ey - my;

                string body = System.FormattableString.Invariant($"M {sx} {sy} Q {mx} {my} {ex} {ey}");
                PathData = body + ArrowHead(ex, ey, tangentX, tangentY);
                LabelX = mx - 10;
                LabelY = my - 10;
            }
            else
            {
                double ux = dx / dist;
                double uy = dy / dist;
                double sx = cx1 + ux * rSource;
                double sy = cy1 + uy * rSource;
                double ex = cx2 - ux * rTarget;
                double ey = cy2 - uy * rTarget;

                string body = System.FormattableString.Invariant($"M {sx} {sy} L {ex} {ey}");
                PathData = body + ArrowHead(ex, ey, dx, dy);
                LabelX = (sx + ex) / 2 - 10;
                LabelY = (sy + ey) / 2 - 18;
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
