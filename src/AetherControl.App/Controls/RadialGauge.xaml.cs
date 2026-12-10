using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.UI;

namespace AetherControl.App.Controls;

/// <summary>
/// A 270°-sweep circular gauge, ported from Radium PCs Companion's SVG
/// <c>Gauge.tsx</c> (same coordinate system: a 100x100 viewport, arc from
/// 225° to 495°, centre 50,50, radius 37) but drawn with WinUI's
/// <see cref="PathGeometry"/>/<see cref="ArcSegment"/> instead of an SVG
/// path string. Reserved for a handful of headline metrics — see
/// DashboardPage's hero row — rather than every tile, since a wall of
/// circular gauges reads as busier, not more premium.
/// </summary>
public sealed partial class RadialGauge : UserControl
{
    private const double CenterX = 50;
    private const double CenterY = 50;
    private const double Radius = 37;
    private const double StartAngle = 225;
    private const double SweepAngle = 270;
    private static readonly double[] TickFractions = [0, 0.25, 0.5, 0.75, 1.0];

    private readonly NumberTween _tween;
    private readonly List<Ellipse> _ticks = [];
    private string _format = "F0";
    private MetricTone _tone = MetricTone.Cool;
    // Accent the default-tone arc was painted with, or null while a severity tone (Warm/Hot) is in
    // charge. Lets UpdateTicks repaint after a mid-session accent change — see UpdateTicks.
    private Color? _arcAccent;

    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(RadialGauge), new PropertyMetadata(string.Empty, OnLabelChanged));

    public static readonly DependencyProperty UnitProperty =
        DependencyProperty.Register(nameof(Unit), typeof(string), typeof(RadialGauge), new PropertyMetadata(string.Empty, OnUnitChanged));

    public static readonly DependencyProperty FormatProperty =
        DependencyProperty.Register(nameof(Format), typeof(string), typeof(RadialGauge), new PropertyMetadata("F0", OnFormatChanged));

    public static readonly DependencyProperty MaxProperty =
        DependencyProperty.Register(nameof(Max), typeof(double), typeof(RadialGauge), new PropertyMetadata(100.0));

    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(double), typeof(RadialGauge), new PropertyMetadata(0.0, OnValueChanged));

    public static readonly DependencyProperty ToneProperty =
        DependencyProperty.Register(nameof(Tone), typeof(MetricTone), typeof(RadialGauge), new PropertyMetadata(MetricTone.Cool, OnToneChanged));

    public RadialGauge()
    {
        InitializeComponent();
        _tween = new NumberTween(OnTweenUpdate);

        TrackPath.Data = BuildArc(StartAngle, StartAngle + SweepAngle);
        BuildTicks();
        ApplyToneBrush(MetricTone.Cool);
    }

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public string Unit
    {
        get => (string)GetValue(UnitProperty);
        set => SetValue(UnitProperty, value);
    }

    public string Format
    {
        get => (string)GetValue(FormatProperty);
        set => SetValue(FormatProperty, value);
    }

    public double Max
    {
        get => (double)GetValue(MaxProperty);
        set => SetValue(MaxProperty, value);
    }

    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public MetricTone Tone
    {
        get => (MetricTone)GetValue(ToneProperty);
        set => SetValue(ToneProperty, value);
    }

    private static void OnLabelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var gauge = (RadialGauge)d;
        gauge.LabelText.Text = (string)e.NewValue;
        gauge.UpdateAutomationName();
    }

    private static void OnUnitChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((RadialGauge)d).UnitText.Text = (string)e.NewValue;

    private static void OnFormatChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((RadialGauge)d)._format = (string)e.NewValue;

    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var gauge = (RadialGauge)d;
        var value = (double)e.NewValue;
        gauge.UpdateAutomationName();

        if (!double.IsFinite(value))
        {
            gauge.ShowUnavailable();
            return;
        }

        gauge._tween.AnimateTo(value);
    }

    /// <summary>No sensor reading: keep the track and ticks (the gauge still reads as a gauge)
    /// but clear the arc and state "--", matching Portrait Mode. Stops the tween first so its next
    /// frame cannot paint the old number back over the placeholder.</summary>
    private void ShowUnavailable()
    {
        _tween.Cancel();
        ValueText.Text = "--";
        FillPath.Data = null;
        GlowPath.Data = null;
        NeedleDot.Visibility = Visibility.Collapsed;
        UpdateTicks(0);
    }

    private static void OnToneChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var gauge = (RadialGauge)d;
        gauge.ApplyToneBrush((MetricTone)e.NewValue);
        gauge.UpdateAutomationName();
    }

    /// <summary>Narrator gets one sentence ("CPU: 72 °C, hot"). Refreshed on value/tone/label
    /// changes only — never per animation frame, and never announced unprompted (this is a Name,
    /// not a live region, so screen readers read it on focus, not on every poll).</summary>
    private void UpdateAutomationName()
    {
        var state = _tone switch
        {
            MetricTone.Warm => ", warm",
            MetricTone.Hot => ", hot",
            _ => string.Empty
        };
        var reading = double.IsFinite(Value) ? $"{Value.ToString(_format)} {Unit}" : "not available";
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(this, $"{Label}: {reading}{state}".Trim());
    }

    private void OnTweenUpdate(double animatedValue)
    {
        ValueText.Text = animatedValue.ToString(_format);

        var pct = Math.Clamp(Max <= 0 ? 0 : animatedValue / Max, 0, 1);
        var fillEnd = StartAngle + SweepAngle * pct;

        var data = pct > 0.015 ? BuildArc(StartAngle, fillEnd) : null;
        FillPath.Data = data;
        // A separate geometry instance per Path — WinUI's Path.Data rejects a Geometry that is
        // already parented to another element ("Value does not fall within the expected range",
        // E_INVALIDARG). Sharing one instance between fill and glow threw on every rendering
        // frame, which aborted the whole CompositionTarget.Rendering dispatch and blanked every
        // tween-driven number in the app (50,739 logged exceptions before this fix).
        GlowPath.Data = pct > 0.015 ? BuildArc(StartAngle, fillEnd) : null;

        // Needle dot rides the leading end of the fill arc (hidden at ~empty so it doesn't sit
        // misaligned on the track's start cap).
        if (pct > 0.01 && data is not null)
        {
            var tip = PointOnCircle(fillEnd, Radius);
            Canvas.SetLeft(NeedleDot, tip.X - 2.5);
            Canvas.SetTop(NeedleDot, tip.Y - 2.5);
            NeedleDot.Visibility = Visibility.Visible;
        }
        else
        {
            NeedleDot.Visibility = Visibility.Collapsed;
        }

        UpdateTicks(pct);
    }

    private void ApplyToneBrush(MetricTone tone)
    {
        _tone = tone;
        // Default (Neutral/Cool) follows the user's swappable accent rather than the old fixed
        // blue→mint pair, so the gauges repaint with everything else when the accent changes
        // (their ticks already used the shared accent brush — the arc was the one holdout).
        // Warm/Hot stay on fixed severity colours: a hot reading must read as hot whatever accent
        // is chosen (same rule as the Status* tokens in Colors.xaml).
        _arcAccent = tone is MetricTone.Warm or MetricTone.Hot ? null : CurrentAccent();

        // Colours come from the single ToneBrushes mapping (tokens in Colors.xaml) — the pairs are
        // byte-identical to the previously hardcoded ones; only their home changed.
        var (start, end) = ToneBrushes.GradientEndsFor(tone);

        var brush = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(1, 1)
        };
        brush.GradientStops.Add(new GradientStop { Color = start, Offset = 0 });
        brush.GradientStops.Add(new GradientStop { Color = end, Offset = 1 });
        FillPath.Stroke = brush;
        GlowPath.Stroke = brush;

        // The needle rides the end of the gradient, so it takes the end colour — one brush per
        // tone change (rare), never per frame.
        NeedleDot.Fill = new SolidColorBrush(end);

        // The halo reads as heat shimmer: it belongs on a Hot gauge only. Kept in the tree (not
        // collapsed) so tone flips never disturb layout — zero opacity paints nothing.
        GlowPath.Opacity = tone == MetricTone.Hot ? 0.25 : 0;
        GlowPath.Visibility = tone == MetricTone.Hot ? Visibility.Visible : Visibility.Collapsed;
    }

    private void BuildTicks()
    {
        foreach (var fraction in TickFractions)
        {
            var deg = StartAngle + SweepAngle * fraction;
            var point = PointOnCircle(deg, Radius + 6);
            var dot = new Ellipse
            {
                Width = 2.5,
                Height = 2.5,
                Fill = (Brush)Application.Current.Resources["AetherBorderBrush"]
            };
            Canvas.SetLeft(dot, point.X - 1.25);
            Canvas.SetTop(dot, point.Y - 1.25);
            ArcCanvas.Children.Add(dot);
            _ticks.Add(dot);
        }
    }

    private void UpdateTicks(double pct)
    {
        // AccentPalette.Apply mutates AetherAccentColor in place; an arc painted before a
        // mid-session accent change would keep the old colours until severity next changed (which
        // can be hours). Repaint on drift — one colour compare per tween frame, no listeners.
        if (_arcAccent is { } painted && painted != CurrentAccent())
        {
            ApplyToneBrush(_tone);
        }

        var accentBrush = (Brush)Application.Current.Resources["AetherAccentBrush"];
        var inactiveBrush = (Brush)Application.Current.Resources["AetherBorderBrush"];

        for (var i = 0; i < TickFractions.Length; i++)
        {
            _ticks[i].Fill = pct > 0.02 && TickFractions[i] <= pct + 0.01 ? accentBrush : inactiveBrush;
        }
    }

    private static Color CurrentAccent() => (Color)Application.Current.Resources["AetherAccentColor"];

    private static PathGeometry BuildArc(double startDeg, double endDeg)
    {
        var isLargeArc = Math.Abs(endDeg - startDeg) > 180;
        var figure = new PathFigure { StartPoint = PointOnCircle(startDeg, Radius), IsClosed = false };
        figure.Segments.Add(new ArcSegment
        {
            Point = PointOnCircle(endDeg, Radius),
            Size = new Size(Radius, Radius),
            SweepDirection = SweepDirection.Clockwise,
            IsLargeArc = isLargeArc
        });

        var geometry = new PathGeometry();
        geometry.Figures.Add(figure);
        return geometry;
    }

    private static Point PointOnCircle(double degrees, double radius)
    {
        var radians = (degrees - 90) * Math.PI / 180;
        return new Point(CenterX + radius * Math.Cos(radians), CenterY + radius * Math.Sin(radians));
    }
}
