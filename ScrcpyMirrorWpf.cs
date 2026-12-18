// aecast (ScrcpyMirror) — Native WPF client with Glacial Frost design (Light & Dark themes)
// Closing the window minimizes to the system tray while scrcpy keeps running; exit fully from the tray menu or Exit button.
// Compatible with .NET Framework 4.0 / C# 4.0+ (built-in Windows csc.exe), zero external dependencies.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using Microsoft.Win32;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Threading;
using System.Xml;
using Forms = System.Windows.Forms;
using ShapeEllipse = System.Windows.Shapes.Ellipse;

[DataContract]
public class AppSettings
{
    [DataMember] public string size { get; set; }
    [DataMember] public int bitrate { get; set; }
    [DataMember] public string fps { get; set; }
    [DataMember] public bool audioOn { get; set; }
    [DataMember] public string audioSrc { get; set; }
    [DataMember] public string orient { get; set; }
    [DataMember] public string hwdec { get; set; }
    [DataMember] public string codec { get; set; }
    [DataMember] public string screenshotDir { get; set; }
    [DataMember] public int screenshotTimeoutSec { get; set; }
    [DataMember] public bool glassTray { get; set; }
    [DataMember] public int configVersion { get; set; }
    [DataMember] public string control { get; set; }
    [DataMember] public bool onTop { get; set; }
    [DataMember] public bool fullscreen { get; set; }
    [DataMember] public bool borderless { get; set; }
    [DataMember] public bool stayAwake { get; set; }
    [DataMember] public bool touches { get; set; }
    [DataMember] public bool fpsCounter { get; set; }
    [DataMember] public bool screensaver { get; set; }
    [DataMember] public bool clipboard { get; set; }
    [DataMember] public bool powerOff { get; set; }
    [DataMember] public bool screenOff { get; set; }
    [DataMember] public bool record { get; set; }
    [DataMember] public string recordDir { get; set; }
    [DataMember] public string recordFmt { get; set; }
    [DataMember] public string startApp { get; set; }
    [DataMember] public string wifiIp { get; set; }
    [DataMember] public string wifiPort { get; set; }
    [DataMember] public string theme { get; set; }

    public AppSettings()
    {
        size = "1280"; bitrate = 4; fps = "60"; audioOn = true; audioSrc = "output";
        orient = ""; hwdec = ""; control = "";
        onTop = false; fullscreen = false; borderless = false; stayAwake = false;
        touches = false; fpsCounter = false; screensaver = true; clipboard = true;
        powerOff = false; screenOff = false; record = false;
        recordDir = ""; recordFmt = "mp4"; startApp = ""; wifiIp = ""; wifiPort = "5555";
        codec = ""; screenshotDir = ""; screenshotTimeoutSec = 15; glassTray = true; configVersion = 2;
        theme = "dark";
    }
}

// Glacial Frost color palette (Light & Dark)
public class GlacialTheme
{
    public bool IsDark;
    public Brush WindowBg;
    public SolidColorBrush TitleBarBg;
    public SolidColorBrush SidebarBg;
    public SolidColorBrush CardBg;
    public SolidColorBrush CardBorder;
    public SolidColorBrush TileBg;
    public SolidColorBrush TileBorder;
    public SolidColorBrush InputBg;
    public SolidColorBrush InputBorder;
    public SolidColorBrush Divider;
    public SolidColorBrush SurfaceVariant;
    public SolidColorBrush Primary;
    public SolidColorBrush OnPrimary;
    public SolidColorBrush PrimarySoft;
    public SolidColorBrush PrimaryBorder;
    public SolidColorBrush Accent;
    public SolidColorBrush Success;
    public SolidColorBrush Warning;
    public SolidColorBrush Error;
    public SolidColorBrush ErrorBg;
    public SolidColorBrush OnErrorBg;
    public SolidColorBrush Text;
    public SolidColorBrush Text2;
    public SolidColorBrush Text3;
    public SolidColorBrush NavHover;
    public SolidColorBrush PillBg;
    public SolidColorBrush SegBg;
    public SolidColorBrush SegActiveBg;
    public SolidColorBrush ToggleOffBg;
    public SolidColorBrush ToggleOffKnob;
    public SolidColorBrush LogBg;
    public SolidColorBrush LogInfo;
    public SolidColorBrush LogOk;
    public SolidColorBrush LogErr;
    public SolidColorBrush LogWarn;
    public SolidColorBrush LogDef;
    public SolidColorBrush Clear;
    public SolidColorBrush TitleHover;
    public SolidColorBrush TitleDangerHover;
    public SolidColorBrush ScrollThumb;
    public SolidColorBrush ModalBg;

    public static SolidColorBrush B(int r, int g, int b)
    {
        SolidColorBrush br = new SolidColorBrush(Color.FromRgb((byte)r, (byte)g, (byte)b));
        br.Freeze();
        return br;
    }

    public static SolidColorBrush A(int a, int r, int g, int b)
    {
        SolidColorBrush br = new SolidColorBrush(Color.FromArgb((byte)a, (byte)r, (byte)g, (byte)b));
        br.Freeze();
        return br;
    }

    public static GlacialTheme Dark()
    {
        GlacialTheme t = new GlacialTheme();
        t.IsDark = true;
        LinearGradientBrush bg = new LinearGradientBrush();
        bg.StartPoint = new Point(0, 0);
        bg.EndPoint = new Point(1, 1);
        bg.GradientStops.Add(new GradientStop(Color.FromArgb(236, 16, 20, 21), 0.0));
        bg.GradientStops.Add(new GradientStop(Color.FromArgb(230, 14, 34, 37), 0.55));
        bg.GradientStops.Add(new GradientStop(Color.FromArgb(234, 12, 28, 31), 1.0));
        bg.Freeze();
        t.WindowBg = bg;

        t.TitleBarBg = A(200, 24, 28, 29);
        t.SidebarBg = A(185, 24, 28, 29);
        t.CardBg = A(205, 28, 32, 33);
        t.CardBorder = A(115, 63, 72, 74);
        t.TileBg = A(170, 24, 28, 29);
        t.TileBorder = A(110, 63, 72, 74);
        t.InputBg = A(220, 11, 15, 16);
        t.InputBorder = B(63, 72, 74);
        t.Divider = A(90, 63, 72, 74);
        t.SurfaceVariant = B(63, 72, 74);
        t.Primary = B(135, 210, 225);        // #87D2E1
        t.OnPrimary = B(0, 54, 62);          // #00363E
        t.PrimarySoft = A(38, 135, 210, 225);
        t.PrimaryBorder = A(95, 135, 210, 225);
        t.Accent = B(94, 215, 231);          // #5ED7E7
        t.Success = B(52, 211, 153);         // #34D399
        t.Warning = B(251, 191, 36);         // #FBBF24
        t.Error = B(255, 180, 171);          // #FFB4AB
        t.ErrorBg = A(185, 147, 0, 10);      // #93000A
        t.OnErrorBg = B(255, 218, 214);      // #FFDAD6
        t.Text = B(224, 227, 228);           // #E0E3E4
        t.Text2 = B(190, 200, 203);          // #BEC8CB
        t.Text3 = B(136, 146, 149);          // #889295
        t.NavHover = A(24, 255, 255, 255);
        t.PillBg = A(175, 39, 43, 43);
        t.SegBg = A(185, 24, 28, 29);
        t.SegActiveBg = B(50, 53, 54);       // #323536
        t.ToggleOffBg = B(63, 72, 74);       // #3F484A
        t.ToggleOffKnob = B(224, 227, 228);
        t.LogBg = A(225, 11, 15, 16);
        t.LogInfo = B(135, 210, 225);
        t.LogOk = B(110, 231, 183);
        t.LogErr = B(255, 180, 171);
        t.LogWarn = B(252, 211, 77);
        t.LogDef = B(190, 200, 203);
        t.Clear = A(0, 255, 255, 255);
        t.TitleHover = B(50, 54, 54);
        t.TitleDangerHover = B(147, 0, 10);
        t.ScrollThumb = A(150, 136, 146, 149);
        t.ModalBg = B(28, 32, 33);
        return t;
    }

    public static GlacialTheme Light()
    {
        GlacialTheme t = new GlacialTheme();
        t.IsDark = false;
        LinearGradientBrush bg = new LinearGradientBrush();
        bg.StartPoint = new Point(0, 0);
        bg.EndPoint = new Point(1, 1);
        bg.GradientStops.Add(new GradientStop(Color.FromArgb(238, 247, 250, 250), 0.0));
        bg.GradientStops.Add(new GradientStop(Color.FromArgb(232, 226, 236, 239), 0.52));
        bg.GradientStops.Add(new GradientStop(Color.FromArgb(236, 206, 231, 236), 1.0));
        bg.Freeze();
        t.WindowBg = bg;

        t.TitleBarBg = A(205, 255, 255, 255);
        t.SidebarBg = A(192, 241, 244, 245);
        t.CardBg = A(212, 255, 255, 255);
        t.CardBorder = A(200, 255, 255, 255);
        t.TileBg = A(180, 241, 244, 245);
        t.TileBorder = A(120, 190, 200, 203);
        t.InputBg = A(235, 255, 255, 255);
        t.InputBorder = B(190, 200, 203);
        t.Divider = A(115, 190, 200, 203);
        t.SurfaceVariant = B(218, 228, 231);
        t.Primary = B(0, 81, 92);            // #00515C
        t.OnPrimary = B(255, 255, 255);      // #FFFFFF
        t.PrimarySoft = A(32, 0, 81, 92);
        t.PrimaryBorder = A(85, 0, 81, 92);
        t.Accent = B(25, 168, 184);          // #19A8B8
        t.Success = B(22, 128, 91);          // #16805B
        t.Warning = B(180, 83, 9);           // #B45309
        t.Error = B(186, 26, 26);            // #BA1A1A
        t.ErrorBg = A(215, 255, 218, 214);   // #FFDAD6
        t.OnErrorBg = B(147, 0, 10);         // #93000A
        t.Text = B(24, 28, 29);              // #181C1D
        t.Text2 = B(63, 72, 74);             // #3F484A
        t.Text3 = B(107, 117, 119);          // #6B7577
        t.NavHover = A(125, 255, 255, 255);
        t.PillBg = A(190, 255, 255, 255);
        t.SegBg = A(185, 230, 235, 237);
        t.SegActiveBg = B(255, 255, 255);
        t.ToggleOffBg = B(190, 200, 203);    // #BEC8CB
        t.ToggleOffKnob = B(255, 255, 255);
        t.LogBg = A(225, 255, 255, 255);
        t.LogInfo = B(0, 81, 92);
        t.LogOk = B(22, 128, 91);
        t.LogErr = B(186, 26, 26);
        t.LogWarn = B(180, 83, 9);
        t.LogDef = B(63, 72, 74);
        t.Clear = A(0, 255, 255, 255);
        t.TitleHover = B(224, 227, 228);
        t.TitleDangerHover = B(255, 218, 214);
        t.ScrollThumb = A(140, 107, 117, 119);
        t.ModalBg = B(247, 250, 250);
        return t;
    }
}

// Animated toggle switch (LTR: knob slides right when ON)
public class ToggleSwitch : Border
{
    private readonly ShapeEllipse _knob;
    private readonly TranslateTransform _knobT;
    private bool _isOn;
    private GlacialTheme _theme;

    public event EventHandler CheckedChanged;
    public bool IsOn { get { return _isOn; } }

    public ToggleSwitch(bool initial, GlacialTheme theme)
    {
        _theme = theme;
        Width = 46; Height = 26; CornerRadius = new CornerRadius(13);
        BorderThickness = new Thickness(0);
        Background = new SolidColorBrush(_theme.ToggleOffBg.Color);
        Cursor = Cursors.Hand;

        Grid host = new Grid();
        _knob = new ShapeEllipse();
        _knob.Width = 18; _knob.Height = 18;
        _knob.Fill = new SolidColorBrush(_theme.ToggleOffKnob.Color);
        _knob.HorizontalAlignment = HorizontalAlignment.Left;
        _knob.VerticalAlignment = VerticalAlignment.Center;
        _knob.Margin = new Thickness(4, 0, 0, 0);
        _knobT = new TranslateTransform();
        _knob.RenderTransform = _knobT;
        host.Children.Add(_knob);
        Child = host;

        MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
        {
            SetOn(!_isOn, true);
            e.Handled = true;
        };

        _isOn = initial;
        ApplyVisual(false);
    }

    public void ApplyTheme(GlacialTheme theme)
    {
        _theme = theme;
        ApplyVisual(false);
    }

    public void SetOn(bool on, bool animate)
    {
        if (_isOn == on)
        {
            ApplyVisual(false);
            return;
        }
        _isOn = on;
        ApplyVisual(animate);
        if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
    }

    private void ApplyVisual(bool animate)
    {
        Color targetBg = _isOn ? _theme.Primary.Color : _theme.ToggleOffBg.Color;
        Color targetKnob = _isOn ? _theme.OnPrimary.Color : _theme.ToggleOffKnob.Color;
        double targetX = _isOn ? 20.0 : 0.0;

        SolidColorBrush bgBrush = Background as SolidColorBrush;
        if (bgBrush == null || bgBrush.IsFrozen)
        {
            bgBrush = new SolidColorBrush(targetBg);
            Background = bgBrush;
        }
        SolidColorBrush knobBrush = _knob.Fill as SolidColorBrush;
        if (knobBrush == null || knobBrush.IsFrozen)
        {
            knobBrush = new SolidColorBrush(targetKnob);
            _knob.Fill = knobBrush;
        }

        if (!animate)
        {
            bgBrush.BeginAnimation(SolidColorBrush.ColorProperty, null);
            knobBrush.BeginAnimation(SolidColorBrush.ColorProperty, null);
            _knobT.BeginAnimation(TranslateTransform.XProperty, null);
            bgBrush.Color = targetBg;
            knobBrush.Color = targetKnob;
            _knobT.X = targetX;
            return;
        }

        ColorAnimation ca = new ColorAnimation(targetBg, TimeSpan.FromMilliseconds(180));
        bgBrush.BeginAnimation(SolidColorBrush.ColorProperty, ca);

        ColorAnimation ka = new ColorAnimation(targetKnob, TimeSpan.FromMilliseconds(180));
        knobBrush.BeginAnimation(SolidColorBrush.ColorProperty, ka);

        DoubleAnimation da = new DoubleAnimation(targetX, TimeSpan.FromMilliseconds(220));
        da.EasingFunction = new BackEase { Amplitude = 0.4, EasingMode = EasingMode.EaseOut };
        _knobT.BeginAnimation(TranslateTransform.XProperty, da);
    }
}

// Animated segmented pill control
public class SegmentedControl : Grid
{
    private readonly Border _container;
    private readonly Canvas _canvas;
    private readonly Border _pill;
    private readonly List<Button> _buttons = new List<Button>();
    private readonly List<string> _values = new List<string>();
    private bool _positioned = false;
    private GlacialTheme _theme;

    public string SelectedValue { get; private set; }
    public event EventHandler SelectionChanged;

    public SegmentedControl(string[] values, string[] labels, string initialValue, GlacialTheme theme)
    {
        _theme = theme;
        Height = 40;
        Background = Brushes.Transparent;

        _container = new Border();
        _container.Background = _theme.SegBg;
        _container.BorderBrush = _theme.TileBorder;
        _container.BorderThickness = new Thickness(1);
        _container.CornerRadius = new CornerRadius(20);
        Children.Add(_container);

        _canvas = new Canvas();
        _canvas.Margin = new Thickness(4);
        Children.Add(_canvas);

        _pill = new Border();
        _pill.Background = _theme.SegActiveBg;
        _pill.CornerRadius = new CornerRadius(16);
        _pill.Height = 30;
        Canvas.SetTop(_pill, 0);
        _canvas.Children.Add(_pill);

        Grid btnGrid = new Grid();
        btnGrid.Margin = new Thickness(4);
        Children.Add(btnGrid);
        for (int i = 0; i < values.Length; i++)
            btnGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        for (int i = 0; i < values.Length; i++)
        {
            Button b = new Button();
            b.Content = labels[i];
            b.Background = Brushes.Transparent;
            b.BorderBrush = Brushes.Transparent;
            b.BorderThickness = new Thickness(0);
            b.Padding = new Thickness(4, 0, 4, 0);
            b.Focusable = false;
            b.Cursor = Cursors.Hand;
            b.FontFamily = new FontFamily("Segoe UI");
            b.FontSize = 12;
            b.FontWeight = FontWeights.SemiBold;
            b.VerticalAlignment = VerticalAlignment.Stretch;
            b.Template = BuildFlatTemplate();
            Grid.SetColumn(b, i);
            string captured = values[i];
            b.Click += delegate { SelectValue(captured, true); };
            btnGrid.Children.Add(b);
            _buttons.Add(b);
            _values.Add(values[i]);
        }

        SelectedValue = initialValue ?? "";
        ApplyTheme(_theme);
        Loaded += delegate { SnapToSelected(); };
        SizeChanged += delegate { if (_positioned) SnapToSelected(); };
    }

    private static ControlTemplate BuildFlatTemplate()
    {
        string xaml = "<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='Button'>"
                    + "<Border Background='Transparent'><ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center' Margin='{TemplateBinding Padding}'/></Border>"
                    + "</ControlTemplate>";
        using (StringReader sr = new StringReader(xaml))
            return (ControlTemplate)XamlReader.Load(XmlReader.Create(sr));
    }

    public void ApplyTheme(GlacialTheme theme)
    {
        _theme = theme;
        _container.Background = _theme.SegBg;
        _container.BorderBrush = _theme.TileBorder;
        _pill.Background = _theme.SegActiveBg;
        _pill.Effect = new DropShadowEffect
        {
            BlurRadius = 6,
            ShadowDepth = 1,
            Opacity = _theme.IsDark ? 0.35 : 0.14,
            Color = Colors.Black
        };
        UpdateForegrounds();
    }

    private void UpdateForegrounds()
    {
        for (int i = 0; i < _buttons.Count; i++)
        {
            bool active = (_values[i] == SelectedValue);
            _buttons[i].Foreground = active ? _theme.Primary : _theme.Text2;
        }
    }

    private void SnapToSelected()
    {
        int idx = _values.IndexOf(SelectedValue);
        if (idx < 0 || idx >= _buttons.Count) return;
        Button b = _buttons[idx];
        if (b.ActualWidth <= 0) return;
        Point p = b.TranslatePoint(new Point(0, 0), _canvas);
        _pill.BeginAnimation(Canvas.LeftProperty, null);
        _pill.BeginAnimation(FrameworkElement.WidthProperty, null);
        Canvas.SetLeft(_pill, p.X);
        _pill.Width = b.ActualWidth;
        _positioned = true;
    }

    public void SelectValue(string value, bool animate)
    {
        if (value == null) value = "";
        bool changed = SelectedValue != value;
        SelectedValue = value;
        UpdateForegrounds();

        if (animate && _positioned)
        {
            int idx = _values.IndexOf(value);
            if (idx >= 0 && idx < _buttons.Count && _buttons[idx].ActualWidth > 0)
            {
                Button b = _buttons[idx];
                Point p = b.TranslatePoint(new Point(0, 0), _canvas);
                CubicEase ease = new CubicEase { EasingMode = EasingMode.EaseOut };
                DoubleAnimation dx = new DoubleAnimation(p.X, TimeSpan.FromMilliseconds(210));
                dx.EasingFunction = ease;
                DoubleAnimation dw = new DoubleAnimation(b.ActualWidth, TimeSpan.FromMilliseconds(210));
                dw.EasingFunction = ease;
                _pill.BeginAnimation(Canvas.LeftProperty, dx);
                _pill.BeginAnimation(FrameworkElement.WidthProperty, dw);
            }
        }
        else
        {
            SnapToSelected();
        }

        if (changed && SelectionChanged != null) SelectionChanged(this, EventArgs.Empty);
    }
}

// Bitrate slider (standard LTR: value increases to the RIGHT) with live pill badge
public class BitrateSlider : Canvas
{
    private readonly Border _track;
    private readonly Border _fill;
    private readonly ShapeEllipse _thumb;
    private readonly Border _bubble;
    private readonly TextBlock _bubbleText;
    private bool _dragging = false;
    private GlacialTheme _theme;

    public int Minimum = 1;
    public int Maximum = 32;
    public int Value { get; private set; }
    public event EventHandler ValueChanged;

    public BitrateSlider(GlacialTheme theme)
    {
        _theme = theme;
        Height = 48;
        Background = Brushes.Transparent;
        Value = 4;

        _track = new Border();
        _track.Height = 8;
        _track.CornerRadius = new CornerRadius(4);
        Children.Add(_track);

        _fill = new Border();
        _fill.Height = 8;
        _fill.CornerRadius = new CornerRadius(4);
        Children.Add(_fill);

        _thumb = new ShapeEllipse();
        _thumb.Width = 20; _thumb.Height = 20;
        _thumb.StrokeThickness = 2.5;
        _thumb.Cursor = Cursors.Hand;
        Children.Add(_thumb);

        _bubbleText = new TextBlock();
        _bubbleText.FontFamily = new FontFamily("Consolas");
        _bubbleText.FontSize = 11.5;
        _bubbleText.FontWeight = FontWeights.Bold;
        _bubble = new Border();
        _bubble.CornerRadius = new CornerRadius(8);
        _bubble.Padding = new Thickness(8, 2, 8, 2);
        _bubble.Child = _bubbleText;
        Children.Add(_bubble);

        ApplyTheme(_theme);

        SizeChanged += delegate { LayoutPositions(Value, false); };
        MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
        {
            _dragging = true;
            CaptureMouse();
            ApplyFromPoint(e.GetPosition(this));
            e.Handled = true;
        };
        MouseMove += delegate(object s, MouseEventArgs e)
        {
            if (_dragging) ApplyFromPoint(e.GetPosition(this));
        };
        MouseLeftButtonUp += delegate
        {
            _dragging = false;
            ReleaseMouseCapture();
        };
    }

    public void ApplyTheme(GlacialTheme theme)
    {
        _theme = theme;
        _track.Background = _theme.SurfaceVariant;
        LinearGradientBrush grad = new LinearGradientBrush();
        grad.StartPoint = new Point(0, 0);
        grad.EndPoint = new Point(1, 0);
        grad.GradientStops.Add(new GradientStop(_theme.Primary.Color, 0.0));
        grad.GradientStops.Add(new GradientStop(_theme.Accent.Color, 1.0));
        grad.Freeze();
        _fill.Background = grad;
        _thumb.Fill = _theme.SegActiveBg;
        _thumb.Stroke = _theme.Primary;
        _bubble.Background = _theme.Primary;
        _bubbleText.Foreground = _theme.OnPrimary;
    }

    private void ApplyFromPoint(Point p)
    {
        double w = ActualWidth;
        if (w <= 0) return;
        double ratio = p.X / w;
        if (ratio < 0) ratio = 0;
        if (ratio > 1) ratio = 1;
        int v = (int)Math.Round(Minimum + ratio * (Maximum - Minimum));
        SetValue(v, false);
    }

    public void SetValue(int v, bool animate)
    {
        if (v < Minimum) v = Minimum;
        if (v > Maximum) v = Maximum;
        bool changed = (v != Value);
        Value = v;
        LayoutPositions(v, animate);
        if (changed && ValueChanged != null) ValueChanged(this, EventArgs.Empty);
    }

    private void LayoutPositions(int v, bool animate)
    {
        double w = ActualWidth;
        if (w <= 0) return;
        double trackY = Height - 14;
        Canvas.SetLeft(_track, 0);
        Canvas.SetTop(_track, trackY);
        _track.Width = w;

        double ratio = (double)(v - Minimum) / (Maximum - Minimum);
        double thumbX = ratio * (w - _thumb.Width);
        double fillW = thumbX + (_thumb.Width / 2.0);
        double thumbY = trackY + (_track.Height / 2.0) - (_thumb.Height / 2.0);

        _bubbleText.Text = v + " Mbps";
        _bubble.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        double bubbleW = _bubble.DesiredSize.Width;
        double bubbleX = thumbX + (_thumb.Width / 2.0) - (bubbleW / 2.0);
        if (bubbleX < 0) bubbleX = 0;
        if (bubbleX + bubbleW > w) bubbleX = w - bubbleW;
        double bubbleY = trackY - 26;

        Canvas.SetLeft(_fill, 0);
        Canvas.SetTop(_fill, trackY);
        Canvas.SetTop(_thumb, thumbY);
        Canvas.SetTop(_bubble, bubbleY);

        if (!animate)
        {
            _fill.BeginAnimation(FrameworkElement.WidthProperty, null);
            _thumb.BeginAnimation(Canvas.LeftProperty, null);
            _bubble.BeginAnimation(Canvas.LeftProperty, null);
            _fill.Width = fillW;
            Canvas.SetLeft(_thumb, thumbX);
            Canvas.SetLeft(_bubble, bubbleX);
            return;
        }

        CubicEase ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        TimeSpan dur = TimeSpan.FromMilliseconds(220);
        _fill.BeginAnimation(FrameworkElement.WidthProperty, new DoubleAnimation(fillW, dur) { EasingFunction = ease });
        _thumb.BeginAnimation(Canvas.LeftProperty, new DoubleAnimation(thumbX, dur) { EasingFunction = ease });
        _bubble.BeginAnimation(Canvas.LeftProperty, new DoubleAnimation(bubbleX, dur) { EasingFunction = ease });
    }
}

public class DeviceInfo
{
    public string Serial = "";
    public string Model = "";
    public string State = "";
    public bool IsWifi { get { return Serial.IndexOf(':') >= 0; } }
}

public class MainWindow : Window
{
    static readonly FontFamily IconFont = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets");
    static readonly FontFamily MonoFont = new FontFamily("Consolas");
    static readonly FontFamily BodyFont = new FontFamily("Segoe UI");
    public const string AppVersion = "2.0.0";
    const string RepoSlug = "Elmoshy/aecast";
    string _updateUrl = "https://github.com/Elmoshy/aecast/releases";
    TextBlock _updateStatus;
    Button _checkUpdateBtn, _openReleaseBtn;
    TextBox _shotDirBox;
    Popup _wpfTrayMenu;

    GlacialTheme _theme;
    string _exeDir;
    string _scrcpyPath = "";
    string _adbPath = "";
    bool _scrcpyFound = false;
    bool _suppress = false;
    bool _applyingPreset = false;
    bool _exitConfirmed = false;
    bool _balloonShown = false;
    bool _autostart = false;
    int _quitAfterSec = 0;
    bool _running = false;
    bool _pulseHigh = false;
    bool _sidebarCompact = true;
    bool _refreshing = false;
    bool _installingScrcpy = false;
    int _tabIndex = 0;
    string _activePreset = null;
    string _activePresetLabel = null;

    Process _proc = null;
    DateTime _startTime;
    AppSettings _s = new AppSettings();
    List<DeviceInfo> _devices = new List<DeviceInfo>();
    string _selectedSerial = "";
    string _detailsFetchedFor = "";
    string _lastAndroid = "";
    string _lastResolution = "";
    string _lastBatteryText = "";
    string _lastBatteryLvl = "";

    Forms.NotifyIcon _tray;
    Forms.ToolStripMenuItem _miStart, _miStop;
    DispatcherTimer _elapsedTimer, _pulseTimer, _saveTimer, _refreshTimer, _quitTimer;

    readonly List<Border> _entranceCards = new List<Border>();
    readonly List<Border> _navItems = new List<Border>();
    readonly List<TextBlock> _navIcons = new List<TextBlock>();
    readonly List<TextBlock> _navLabels = new List<TextBlock>();
    readonly List<TextBlock> _navChev = new List<TextBlock>();
    readonly List<TextBlock> _btnLabels = new List<TextBlock>();
    readonly List<FrameworkElement> _panels = new List<FrameworkElement>();
    readonly Dictionary<string, ToggleSwitch> _toggles = new Dictionary<string, ToggleSwitch>();
    readonly Dictionary<string, SegmentedControl> _segs = new Dictionary<string, SegmentedControl>();
    readonly Dictionary<string, Button> _presetBtns = new Dictionary<string, Button>();
    readonly Dictionary<string, TextBlock> _presetTitles = new Dictionary<string, TextBlock>();
    readonly Dictionary<string, TextBlock> _presetIcons = new Dictionary<string, TextBlock>();
    readonly Dictionary<string, string> _presetBaseIcons = new Dictionary<string, string>();
    readonly Dictionary<string, string> _presetLabels = new Dictionary<string, string>();

    Border _windowFrame;
    Grid _root;
    Border _titleBar, _sidebar, _statusPill, _keysBtn, _logoBox, _sumCard, _appearanceGroup, _logBorder, _startHost;
    Border _btnLight, _btnDark;
    TextBlock _lightLabel, _darkLabel, _lightIcon, _darkIcon, _appearanceHeader;
    TextBlock _brandTitle, _brandSub, _statusText, _maxGlyph, _keysText, _keysIcon;
    TextBlock _sumHeader, _sumTitle, _sumLine1, _sumLine2, _runIndicator, _bitrateCaption;
    ShapeEllipse _statusDot;
    Button _btnStart, _btnStop, _exitBtn, _checkScrcpyBtn;
    WrapPanel _devicePills;
    ScrollViewer _panelScroll;
    BitrateSlider _bitrate;
    TextBox _ipBox, _portBox, _recordDirBox, _startAppBox, _previewBox;
    RichTextBox _log;

    TextBlock _specDevice, _specConn, _specAndroid, _specRes, _specBat, _specStatus;
    Border _batBarTrack, _batBarFill;
    string _statusKind = "idle";

    public MainWindow(string[] args)
    {
        _exeDir = AppDomain.CurrentDomain.BaseDirectory;
        foreach (string a in args)
        {
            if (a == "--autostart") _autostart = true;
            if (a.StartsWith("--quit-after="))
            {
                int n;
                if (int.TryParse(a.Substring("--quit-after=".Length), out n)) _quitAfterSec = n;
            }
        }

        LoadSettings();
        _theme = (_s.theme == "light") ? GlacialTheme.Light() : GlacialTheme.Dark();

        Title = "aecast";
        Width = 1040; Height = 740;
        MinWidth = 880; MinHeight = 600;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        FontFamily = BodyFont;
        FlowDirection = FlowDirection.LeftToRight;
        UseLayoutRounding = true;
        SnapsToDevicePixels = true;
        TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);
        TextOptions.SetTextRenderingMode(this, TextRenderingMode.ClearType);
        RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.HighQuality);
        RenderOptions.SetClearTypeHint(this, ClearTypeHint.Enabled);

        FindTools();
        ApplyResourceDictionary();
        BuildUi();
        SetupTray();

        _elapsedTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
        _elapsedTimer.Tick += OnElapsedTick;

        _pulseTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(550) };
        _pulseTimer.Tick += delegate
        {
            _pulseHigh = !_pulseHigh;
            if (_statusDot != null) _statusDot.Opacity = _pulseHigh ? 1.0 : 0.4;
        };

        _saveTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(600) };
        _saveTimer.Tick += delegate { _saveTimer.Stop(); SaveSettings(); };

        _refreshTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(15) };
        _refreshTimer.Tick += delegate { RefreshDevicesAsync(); };

        SourceInitialized += OnSourceInitialized;
        Loaded += OnLoaded;
        Closed += OnClosedWindow;
    }

    // ---------- Proper Win32 maximize bounds (prevents clipping under taskbar) ----------

    void OnSourceInitialized(object sender, EventArgs e)
    {
        IntPtr handle = new WindowInteropHelper(this).Handle;
        HwndSource source = HwndSource.FromHwnd(handle);
        if (source != null) source.AddHook(WindowProc);
        // Rounding is handled cleanly by _windowFrame +AllowsTransparency (works identically on Win10 & Win11 without DWM conflicts)
    }

    const int WM_GETMINMAXINFO = 0x0024;
    const uint MONITOR_DEFAULTTONEAREST = 0x00000002;

    [StructLayout(LayoutKind.Sequential)]
    struct POINT { public int x; public int y; }

    [StructLayout(LayoutKind.Sequential)]
    struct MINMAXINFO
    {
        public POINT ptReserved;
        public POINT ptMaxSize;
        public POINT ptMaxPosition;
        public POINT ptMinTrackSize;
        public POINT ptMaxTrackSize;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct RECT { public int left, top, right, bottom; }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    class MONITORINFO
    {
        public int cbSize = Marshal.SizeOf(typeof(MONITORINFO));
        public RECT rcMonitor;
        public RECT rcWork;
        public int dwFlags;
    }

    [DllImport("user32.dll")]
    static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    static extern bool GetMonitorInfo(IntPtr hMonitor, MONITORINFO lpmi);

    IntPtr WindowProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_GETMINMAXINFO)
        {
            IntPtr monitor = MonitorFromWindow(hwnd, MONITOR_DEFAULTTONEAREST);
            if (monitor != IntPtr.Zero)
            {
                MONITORINFO info = new MONITORINFO();
                if (GetMonitorInfo(monitor, info))
                {
                    MINMAXINFO mmi = (MINMAXINFO)Marshal.PtrToStructure(lParam, typeof(MINMAXINFO));
                    RECT work = info.rcWork;
                    RECT mon = info.rcMonitor;
                    mmi.ptMaxPosition.x = Math.Abs(work.left - mon.left);
                    mmi.ptMaxPosition.y = Math.Abs(work.top - mon.top);
                    mmi.ptMaxSize.x = Math.Abs(work.right - work.left);
                    mmi.ptMaxSize.y = Math.Abs(work.bottom - work.top);

                    double dpiX = 1.0, dpiY = 1.0;
                    PresentationSource ps = PresentationSource.FromVisual(this);
                    if (ps != null && ps.CompositionTarget != null)
                    {
                        dpiX = ps.CompositionTarget.TransformToDevice.M11;
                        dpiY = ps.CompositionTarget.TransformToDevice.M22;
                    }
                    mmi.ptMinTrackSize.x = (int)Math.Ceiling(MinWidth * dpiX);
                    mmi.ptMinTrackSize.y = (int)Math.Ceiling(MinHeight * dpiY);

                    Marshal.StructureToPtr(mmi, lParam, true);
                    handled = true;
                }
            }
        }
        return IntPtr.Zero;
    }

    // ---------- Dynamic ResourceDictionary ----------
    void ApplyResourceDictionary()
    {
        Resources.MergedDictionaries.Clear();
        Resources.MergedDictionaries.Add(BuildStyles(_theme));
    }

    static string Hex(Color c)
    {
        return string.Format("#{0:X2}{1:X2}{2:X2}{3:X2}", c.A, c.R, c.G, c.B);
    }

    static ResourceDictionary BuildStyles(GlacialTheme t)
    {
        // Note: TextBox Padding='12,0' + VerticalAlignment='Center' on PART_ContentHost prevents vertical text clipping!
        string xaml = string.Format(@"<ResourceDictionary xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>
  <SolidColorBrush x:Key='CardBg' Color='{0}'/>
  <SolidColorBrush x:Key='CardBorder' Color='{1}'/>
  <SolidColorBrush x:Key='TileBg' Color='{2}'/>
  <SolidColorBrush x:Key='TileBorder' Color='{3}'/>
  <SolidColorBrush x:Key='Divider' Color='{4}'/>
  <SolidColorBrush x:Key='Txt' Color='{5}'/>
  <SolidColorBrush x:Key='Txt2' Color='{6}'/>
  <SolidColorBrush x:Key='Txt3' Color='{7}'/>
  <SolidColorBrush x:Key='Primary' Color='{8}'/>
  <SolidColorBrush x:Key='OnPrimary' Color='{9}'/>
  <SolidColorBrush x:Key='ScrollThumb' Color='{10}'/>
  <Style x:Key='BtnBase' TargetType='Button'>
    <Setter Property='Background' Value='{11}'/>
    <Setter Property='Foreground' Value='{5}'/>
    <Setter Property='BorderBrush' Value='{12}'/>
    <Setter Property='BorderThickness' Value='1'/>
    <Setter Property='FontFamily' Value='Segoe UI'/>
    <Setter Property='FontSize' Value='13'/>
    <Setter Property='FontWeight' Value='SemiBold'/>
    <Setter Property='Cursor' Value='Hand'/>
    <Setter Property='Padding' Value='14,0'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='Button'>
          <Border x:Name='root' CornerRadius='18' Background='{{TemplateBinding Background}}' BorderBrush='{{TemplateBinding BorderBrush}}' BorderThickness='{{TemplateBinding BorderThickness}}'>
            <Grid>
              <Border x:Name='hoverOv' CornerRadius='18' Background='{8}' Opacity='0'/>
              <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center' Margin='{{TemplateBinding Padding}}'/>
            </Grid>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='hoverOv' Property='Opacity' Value='0.09'/></Trigger>
            <Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='0.45'/></Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>
  <Style x:Key='BtnPrimary' TargetType='Button' BasedOn='{{StaticResource BtnBase}}'>
    <Setter Property='Background' Value='{8}'/>
    <Setter Property='Foreground' Value='{9}'/>
    <Setter Property='BorderBrush' Value='{8}'/>
    <Setter Property='FontWeight' Value='Bold'/>
  </Style>
  <Style x:Key='BtnDanger' TargetType='Button' BasedOn='{{StaticResource BtnBase}}'>
    <Setter Property='Background' Value='{13}'/>
    <Setter Property='Foreground' Value='{14}'/>
    <Setter Property='BorderBrush' Value='Transparent'/>
  </Style>
  <Style x:Key='BtnGhost' TargetType='Button' BasedOn='{{StaticResource BtnBase}}'>
    <Setter Property='Background' Value='Transparent'/>
    <Setter Property='BorderBrush' Value='Transparent'/>
    <Setter Property='Foreground' Value='{8}'/>
  </Style>
  <Style x:Key='BtnDevice' TargetType='Button' BasedOn='{{StaticResource BtnBase}}'>
    <Setter Property='Background' Value='{2}'/>
    <Setter Property='Foreground' Value='{6}'/>
    <Setter Property='BorderBrush' Value='{3}'/>
    <Setter Property='Padding' Value='12,0'/>
  </Style>
  <Style x:Key='BtnDeviceActive' TargetType='Button' BasedOn='{{StaticResource BtnBase}}'>
    <Setter Property='Background' Value='{15}'/>
    <Setter Property='Foreground' Value='{8}'/>
    <Setter Property='BorderBrush' Value='{16}'/>
    <Setter Property='Padding' Value='12,0'/>
  </Style>
  <Style x:Key='BtnPreset' TargetType='Button' BasedOn='{{StaticResource BtnBase}}'>
    <Setter Property='Background' Value='{2}'/>
    <Setter Property='Foreground' Value='{5}'/>
    <Setter Property='BorderBrush' Value='{3}'/>
    <Setter Property='BorderThickness' Value='1'/>
    <Setter Property='HorizontalContentAlignment' Value='Stretch'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='Button'>
          <Border x:Name='root' CornerRadius='14' Background='{{TemplateBinding Background}}' BorderBrush='{{TemplateBinding BorderBrush}}' BorderThickness='{{TemplateBinding BorderThickness}}'>
            <Grid>
              <Border x:Name='hoverOv' CornerRadius='14' Background='{8}' Opacity='0'/>
              <ContentPresenter HorizontalAlignment='Stretch' VerticalAlignment='Center' Margin='{{TemplateBinding Padding}}'/>
            </Grid>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='root' Property='BorderBrush' Value='{8}'/><Setter TargetName='hoverOv' Property='Opacity' Value='0.06'/></Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>
  <Style x:Key='BtnPresetActive' TargetType='Button' BasedOn='{{StaticResource BtnPreset}}'>
    <Setter Property='Background' Value='{15}'/>
    <Setter Property='BorderBrush' Value='{8}'/>
    <Setter Property='BorderThickness' Value='2'/>
  </Style>
  <Style x:Key='BtnActionTile' TargetType='Button' BasedOn='{{StaticResource BtnPreset}}'>
    <Setter Property='Padding' Value='14,0'/>
    <Setter Property='Background' Value='{2}'/>
    <Setter Property='BorderBrush' Value='{3}'/>
  </Style>
  <Style x:Key='TxBox' TargetType='TextBox'>
    <Setter Property='Background' Value='{17}'/>
    <Setter Property='Foreground' Value='{5}'/>
    <Setter Property='BorderBrush' Value='{12}'/>
    <Setter Property='BorderThickness' Value='1'/>
    <Setter Property='Padding' Value='12,0'/>
    <Setter Property='VerticalContentAlignment' Value='Center'/>
    <Setter Property='FontFamily' Value='Segoe UI'/>
    <Setter Property='FontSize' Value='13'/>
    <Setter Property='CaretBrush' Value='{8}'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='TextBox'>
          <Border x:Name='root' CornerRadius='10' Background='{{TemplateBinding Background}}' BorderBrush='{{TemplateBinding BorderBrush}}' BorderThickness='{{TemplateBinding BorderThickness}}'>
            <ScrollViewer x:Name='PART_ContentHost' Margin='{{TemplateBinding Padding}}' VerticalAlignment='{{TemplateBinding VerticalContentAlignment}}'/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='root' Property='BorderBrush' Value='{8}'/></Trigger>
            <Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='0.5'/></Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>
  <Style x:Key='TxMono' TargetType='TextBox' BasedOn='{{StaticResource TxBox}}'>
    <Setter Property='FontFamily' Value='Consolas'/>
  </Style>
  <Style TargetType='ScrollBar'>
    <Setter Property='Width' Value='8'/>
    <Setter Property='Background' Value='Transparent'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='ScrollBar'>
          <Grid Background='Transparent'>
            <Track x:Name='PART_Track' IsDirectionReversed='True' ViewportSize='{{TemplateBinding ViewportSize}}' Maximum='{{TemplateBinding Maximum}}' Minimum='{{TemplateBinding Minimum}}' Value='{{Binding RelativeSource={{RelativeSource TemplatedParent}}, Path=Value, Mode=TwoWay}}'>
              <Track.Thumb>
                <Thumb>
                  <Thumb.Template>
                    <ControlTemplate TargetType='Thumb'>
                      <Border Background='{{DynamicResource ScrollThumb}}' CornerRadius='4' Margin='1.5'/>
                    </ControlTemplate>
                  </Thumb.Template>
                </Thumb>
              </Track.Thumb>
            </Track>
          </Grid>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>
</ResourceDictionary>",
            Hex(t.CardBg.Color),         // 0
            Hex(t.CardBorder.Color),     // 1
            Hex(t.TileBg.Color),         // 2
            Hex(t.TileBorder.Color),     // 3
            Hex(t.Divider.Color),        // 4
            Hex(t.Text.Color),           // 5
            Hex(t.Text2.Color),          // 6
            Hex(t.Text3.Color),          // 7
            Hex(t.Primary.Color),        // 8
            Hex(t.OnPrimary.Color),      // 9
            Hex(t.ScrollThumb.Color),    // 10
            Hex(t.PillBg.Color),         // 11
            Hex(t.InputBorder.Color),    // 12
            Hex(t.ErrorBg.Color),        // 13
            Hex(t.OnErrorBg.Color),      // 14
            Hex(t.PrimarySoft.Color),    // 15
            Hex(t.PrimaryBorder.Color),  // 16
            Hex(t.InputBg.Color));       // 17

        using (StringReader sr = new StringReader(xaml))
            return (ResourceDictionary)XamlReader.Load(XmlReader.Create(sr));
    }

    // ---------- Live theme switching ----------
    void SetTheme(bool dark, bool save)
    {
        _theme = dark ? GlacialTheme.Dark() : GlacialTheme.Light();
        _s.theme = dark ? "dark" : "light";
        ApplyResourceDictionary();

        if (_windowFrame != null) { _windowFrame.Background = _theme.WindowBg; _windowFrame.BorderBrush = _theme.CardBorder; }
        if (_root != null) _root.Background = Brushes.Transparent;
        if (_titleBar != null) { _titleBar.Background = _theme.TitleBarBg; _titleBar.BorderBrush = _theme.Divider; }
        if (_sidebar != null) { _sidebar.Background = _theme.SidebarBg; _sidebar.BorderBrush = _theme.Divider; }
        if (_logoBox != null) _logoBox.Background = Brushes.Transparent;
        if (_brandTitle != null) _brandTitle.Foreground = _theme.Text;
        if (_brandSub != null) _brandSub.Foreground = _theme.Text3;
        if (_statusPill != null) { _statusPill.Background = _theme.PillBg; _statusPill.BorderBrush = _theme.TileBorder; }
        if (_statusText != null) _statusText.Foreground = _theme.Text;
        if (_keysBtn != null) { _keysBtn.Background = _theme.PillBg; _keysBtn.BorderBrush = _theme.TileBorder; }
        if (_keysText != null) _keysText.Foreground = _theme.Text2;
        if (_keysIcon != null) _keysIcon.Foreground = _theme.Text2;
        if (_sumCard != null) { _sumCard.Background = _theme.TileBg; _sumCard.BorderBrush = _theme.TileBorder; }
        if (_sumHeader != null) _sumHeader.Foreground = _theme.Primary;
        if (_sumTitle != null) _sumTitle.Foreground = _theme.Text;
        if (_sumLine1 != null) _sumLine1.Foreground = _theme.Text2;
        if (_sumLine2 != null) _sumLine2.Foreground = _theme.Text3;
        if (_appearanceHeader != null) _appearanceHeader.Foreground = _theme.Text3;
        if (_appearanceGroup != null) { _appearanceGroup.Background = _theme.SegBg; _appearanceGroup.BorderBrush = _theme.TileBorder; }
        if (_logBorder != null) { _logBorder.Background = _theme.LogBg; _logBorder.BorderBrush = _theme.TileBorder; }
        if (_previewBox != null) _previewBox.Foreground = _theme.Primary;
        if (_batBarTrack != null) _batBarTrack.Background = _theme.SurfaceVariant;
        if (_batBarFill != null) UpdateBatteryColor();

        UpdateAppearanceToggleVisual();
        ApplyNavVisual();
        ApplyStatusDotColor();

        foreach (KeyValuePair<string, ToggleSwitch> kv in _toggles) kv.Value.ApplyTheme(_theme);
        foreach (KeyValuePair<string, SegmentedControl> kv in _segs) kv.Value.ApplyTheme(_theme);
        if (_bitrate != null) _bitrate.ApplyTheme(_theme);

        SetActivePreset(_activePreset);
        RenderDevicePills();

        if (save) DebounceSave();
    }

    void UpdateAppearanceToggleVisual()
    {
        if (_btnLight == null || _btnDark == null) return;
        bool isDark = _theme.IsDark;
        _btnLight.Background = isDark ? _theme.Clear : _theme.SegActiveBg;
        _btnDark.Background = isDark ? _theme.SegActiveBg : _theme.Clear;
        _lightLabel.Foreground = isDark ? _theme.Text3 : _theme.Text;
        _lightIcon.Foreground = isDark ? _theme.Text3 : _theme.Primary;
        _darkLabel.Foreground = isDark ? _theme.Text : _theme.Text3;
        _darkIcon.Foreground = isDark ? _theme.Primary : _theme.Text3;
    }

    // ---------- UI Helpers ----------
    TextBlock DynTxt(string text, double size, string brushKey, FontWeight weight)
    {
        TextBlock t = new TextBlock();
        t.Text = text;
        t.FontSize = size;
        t.FontWeight = weight;
        t.SetResourceReference(TextBlock.ForegroundProperty, brushKey);
        return t;
    }

    TextBlock Glyph(string glyph, double size, Brush color)
    {
        TextBlock t = new TextBlock();
        t.Text = glyph;
        t.FontFamily = IconFont;
        t.FontSize = size;
        if (color != null) t.Foreground = color;
        t.VerticalAlignment = VerticalAlignment.Center;
        t.HorizontalAlignment = HorizontalAlignment.Center;
        return t;
    }

    Border FrostedCard(string title, string subtitle, out StackPanel bodyOut)
    {
        Border card = new Border();
        card.SetResourceReference(Border.BackgroundProperty, "CardBg");
        card.SetResourceReference(Border.BorderBrushProperty, "CardBorder");
        card.BorderThickness = new Thickness(1);
        card.CornerRadius = new CornerRadius(18);
        card.Padding = new Thickness(22);
        card.Margin = new Thickness(0, 0, 0, 16);
        card.Effect = new DropShadowEffect
        {
            BlurRadius = 14,
            ShadowDepth = 2,
            Opacity = 0.14,
            Color = Colors.Black
        };

        StackPanel body = new StackPanel();
        if (!string.IsNullOrEmpty(title))
        {
            StackPanel head = new StackPanel { Margin = new Thickness(0, 0, 0, 14) };
            head.Children.Add(DynTxt(title, 16.5, "Txt", FontWeights.Bold));
            if (!string.IsNullOrEmpty(subtitle))
            {
                TextBlock sub = DynTxt(subtitle, 12.5, "Txt3", FontWeights.Normal);
                sub.Margin = new Thickness(0, 3, 0, 0);
                head.Children.Add(sub);
            }
            body.Children.Add(head);
        }

        bodyOut = new StackPanel();
        body.Children.Add(bodyOut);
        card.Child = body;
        _entranceCards.Add(card);
        return card;
    }

    Button MakeBtn(string text, string styleKey, double height)
    {
        Button b = new Button();
        b.Content = text;
        b.SetResourceReference(FrameworkElement.StyleProperty, styleKey);
        b.Height = height;
        b.MinWidth = 76;
        AttachPressScale(b);
        return b;
    }

    Button MakeIconBtn(string glyph, string text, string styleKey, double height)
    {
        Button b = new Button();
        b.SetResourceReference(FrameworkElement.StyleProperty, styleKey);
        b.Height = height;
        b.Padding = new Thickness(14, 0, 14, 0);
        StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        TextBlock ic = Glyph(glyph, 13.5, null);
        ic.Margin = new Thickness(0, 0, 6, 0);
        sp.Children.Add(ic);
        TextBlock lb = new TextBlock { Text = text, VerticalAlignment = VerticalAlignment.Center };
        sp.Children.Add(lb);
        b.Content = sp;
        AttachPressScale(b);
        return b;
    }

    void AttachPressScale(Button b)
    {
        ScaleTransform st = new ScaleTransform(1, 1);
        b.RenderTransform = st;
        b.RenderTransformOrigin = new Point(0.5, 0.5);
        b.PreviewMouseDown += delegate { AnimateScale(st, 0.97); };
        b.PreviewMouseUp += delegate { AnimateScale(st, 1.0); };
        b.MouseLeave += delegate { AnimateScale(st, 1.0); };
    }

    void AnimateScale(ScaleTransform st, double to)
    {
        Duration dur = new Duration(TimeSpan.FromMilliseconds(140));
        CubicEase ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        st.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(to, dur) { EasingFunction = ease });
        st.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(to, dur) { EasingFunction = ease });
    }

    TextBox MakeTx(string text, bool mono, double height)
    {
        TextBox t = new TextBox();
        t.SetResourceReference(FrameworkElement.StyleProperty, mono ? "TxMono" : "TxBox");
        t.Text = text ?? "";
        t.Height = height;
        t.VerticalContentAlignment = VerticalAlignment.Center;
        return t;
    }

    Border TitleBtn(string glyph, Action onClick, bool danger, out TextBlock glyphBlock)
    {
        Border b = new Border();
        b.Width = 32; b.Height = 32;
        b.CornerRadius = new CornerRadius(16);
        b.Background = _theme.Clear;
        b.Cursor = Cursors.Hand;
        b.Margin = new Thickness(2, 0, 2, 0);
        TextBlock g = Glyph(glyph, 12, _theme.Text2);
        glyphBlock = g;
        b.Child = g;
        b.MouseEnter += delegate
        {
            b.Background = danger ? _theme.TitleDangerHover : _theme.TitleHover;
            g.Foreground = danger ? _theme.OnErrorBg : _theme.Text;
        };
        b.MouseLeave += delegate
        {
            b.Background = _theme.Clear;
            g.Foreground = _theme.Text2;
        };
        b.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        b.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; onClick(); };
        return b;
    }

    Border NavItem(string glyph, string label, int index)
    {
        Border b = new Border();
        b.CornerRadius = new CornerRadius(12);
        b.Padding = new Thickness(12, 9, 12, 9);
        b.Margin = new Thickness(0, 0, 0, 3);
        b.Cursor = Cursors.Hand;
        b.Background = _theme.Clear;

        Grid g = new Grid();
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        TextBlock ic = Glyph(glyph, 16.5, _theme.Text2);
        Grid.SetColumn(ic, 0);
        TextBlock lb = new TextBlock { Text = label, FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = _theme.Text2 };
        lb.Margin = new Thickness(11, 0, 0, 0);
        lb.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(lb, 1);
        TextBlock ch = Glyph("\uE76C", 11, _theme.Primary);
        ch.Opacity = 0;
        Grid.SetColumn(ch, 2);

        g.Children.Add(ic);
        g.Children.Add(lb);
        g.Children.Add(ch);
        b.Child = g;

        _navItems.Add(b);
        _navIcons.Add(ic);
        _navLabels.Add(lb);
        _navChev.Add(ch);

        int captured = index;
        b.MouseEnter += delegate { if (captured != _tabIndex) b.Background = _theme.NavHover; };
        b.MouseLeave += delegate { if (captured != _tabIndex) b.Background = _theme.Clear; };
        b.MouseLeftButtonUp += delegate { SelectTab(captured, true); };
        return b;
    }

    Button SideBtn(string glyph, string text, string styleKey, double height)
    {
        Button b = MakeBtn("", styleKey, height);
        b.MinWidth = 0;
        b.Padding = new Thickness(10, 0, 10, 0);
        StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        TextBlock ic = Glyph(glyph, 14.5, null);
        sp.Children.Add(ic);
        TextBlock lb = new TextBlock { Text = text, Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
        sp.Children.Add(lb);
        b.Content = sp;
        b.ToolTip = text;
        _btnLabels.Add(lb);
        return b;
    }

    void SelectTab(int i, bool animate)
    {
        if (i < 0 || i >= _panels.Count) return;
        _tabIndex = i;
        for (int k = 0; k < _panels.Count; k++)
            _panels[k].Visibility = (k == i) ? Visibility.Visible : Visibility.Collapsed;
        ApplyNavVisual();
        if (_panelScroll != null) _panelScroll.ScrollToTop();
        if (animate) AnimateIn(_panels[i]);
    }

    void ApplyNavVisual()
    {
        for (int k = 0; k < _navItems.Count; k++)
        {
            bool on = (k == _tabIndex);
            _navItems[k].Background = on ? _theme.PrimarySoft : _theme.Clear;
            _navIcons[k].Foreground = on ? _theme.Primary : _theme.Text2;
            _navLabels[k].Foreground = on ? _theme.Primary : _theme.Text2;
            _navChev[k].Foreground = _theme.Primary;
            _navChev[k].Opacity = on ? 1 : 0;
            _navLabels[k].Visibility = _sidebarCompact ? Visibility.Collapsed : Visibility.Visible;
            _navChev[k].Visibility = _sidebarCompact ? Visibility.Collapsed : Visibility.Visible;
            _navItems[k].ToolTip = _sidebarCompact ? _navLabels[k].Text : null;
        }
    }

    void ApplySidebarCompactState()
    {
        Visibility v = _sidebarCompact ? Visibility.Collapsed : Visibility.Visible;
        foreach (TextBlock t in _btnLabels) t.Visibility = v;
        if (_sumCard != null) _sumCard.Visibility = v;
        if (_appearanceHeader != null) _appearanceHeader.Visibility = v;
        if (_lightLabel != null) _lightLabel.Visibility = v;
        if (_darkLabel != null) _darkLabel.Visibility = v;
        if (_appearanceGroup != null) _appearanceGroup.Visibility = v;
        ApplyNavVisual();
    }

    void ToggleSidebar()
    {
        _sidebarCompact = !_sidebarCompact;
        double to = _sidebarCompact ? 76 : 244;
        DoubleAnimation da = new DoubleAnimation(to, TimeSpan.FromMilliseconds(220));
        da.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
        _sidebar.BeginAnimation(FrameworkElement.WidthProperty, da);
        ApplySidebarCompactState();
    }

    void AnimateIn(FrameworkElement el)
    {
        TranslateTransform tt = new TranslateTransform(0, 10);
        el.RenderTransform = tt;
        Duration d1 = new Duration(TimeSpan.FromMilliseconds(200));
        Duration d2 = new Duration(TimeSpan.FromMilliseconds(260));
        CubicEase ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        el.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.0, 1.0, d1));
        tt.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(10.0, 0.0, d2) { EasingFunction = ease });
    }

    // ---------- Main UI (Glacial Frost, English LTR) ----------
    void BuildUi()
    {
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        _windowFrame = new Border();
        _windowFrame.Margin = new Thickness(12);
        _windowFrame.CornerRadius = new CornerRadius(20);
        _windowFrame.Background = _theme.WindowBg;
        _windowFrame.BorderBrush = _theme.CardBorder;
        _windowFrame.BorderThickness = new Thickness(1);
        _windowFrame.UseLayoutRounding = true;
        _windowFrame.SnapsToDevicePixels = true;
        _windowFrame.ClipToBounds = true;
        _windowFrame.Effect = new DropShadowEffect { BlurRadius = 22, ShadowDepth = 5, Direction = 270, Opacity = 0.36, Color = Colors.Black };

        _root = new Grid { ClipToBounds = true, Background = Brushes.Transparent, UseLayoutRounding = true, SnapsToDevicePixels = true };
        RenderOptions.SetClearTypeHint(_root, ClearTypeHint.Enabled);
        _root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(56) });
        _root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        _windowFrame.Child = _root;
        Content = _windowFrame;

        Action updateClip = delegate
        {
            bool max = (WindowState == WindowState.Maximized);
            double r = max ? 0.0 : 19.0;
            _windowFrame.Margin = new Thickness(max ? 0 : 12);
            _windowFrame.CornerRadius = new CornerRadius(max ? 0 : 20);
            _windowFrame.BorderThickness = new Thickness(max ? 0 : 1);
            if (_titleBar != null) _titleBar.CornerRadius = new CornerRadius(r, r, 0, 0);
            if (_sidebar != null) _sidebar.CornerRadius = new CornerRadius(0, 0, 0, r);
            if (_root.ActualWidth > 0 && _root.ActualHeight > 0)
            {
                RectangleGeometry clip = new RectangleGeometry(new Rect(0, 0, _root.ActualWidth, _root.ActualHeight), r, r);
                clip.Freeze();
                _root.Clip = clip;
            }
        };

        _root.SizeChanged += delegate { updateClip(); };
        StateChanged += delegate
        {
            bool max = (WindowState == WindowState.Maximized);
            if (_maxGlyph != null) _maxGlyph.Text = max ? "\uE923" : "\uE922";
            updateClip();
        };

        // ===== Title Bar (56px) =====
        _titleBar = new Border();
        _titleBar.Background = _theme.TitleBarBg;
        _titleBar.BorderBrush = _theme.Divider;
        _titleBar.BorderThickness = new Thickness(0, 0, 0, 1);
        _titleBar.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
        {
            if (e.Handled) return;
            if (e.ClickCount == 2)
            {
                WindowState = (WindowState == WindowState.Maximized) ? WindowState.Normal : WindowState.Maximized;
                return;
            }
            if (e.ChangedButton == MouseButton.Left)
            {
                try { DragMove(); } catch { }
            }
        };
        Grid.SetRow(_titleBar, 0);
        _root.Children.Add(_titleBar);

        Grid header = new Grid { Margin = new Thickness(16, 0, 14, 0) };
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        _titleBar.Child = header;

        StackPanel brand = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(brand, 0);
        TextBlock gx;
        brand.Children.Add(TitleBtn("\uE700", delegate { ToggleSidebar(); }, false, out gx));

        _logoBox = new Border();
        _logoBox.Width = 34; _logoBox.Height = 34;
        _logoBox.CornerRadius = new CornerRadius(9);
        _logoBox.Background = Brushes.Transparent;
        _logoBox.Margin = new Thickness(8, 0, 0, 0);
        _logoBox.ClipToBounds = true;
        _logoBox.Child = BuildBrandMark();
        brand.Children.Add(_logoBox);

        StackPanel titleStack = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
        _brandTitle = new TextBlock { Text = "aecast", FontSize = 18, FontWeight = FontWeights.Bold, Foreground = _theme.Text, VerticalAlignment = VerticalAlignment.Center };
        _brandSub = new TextBlock { Text = "Android Mirror & ADB Control", FontSize = 12, Foreground = _theme.Text3, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 2, 12, 0), TextTrimming = TextTrimming.CharacterEllipsis };
        titleStack.Children.Add(_brandTitle);
        titleStack.Children.Add(_brandSub);
        brand.Children.Add(titleStack);
        header.Children.Add(brand);

        StackPanel actions = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(actions, 1);

        _statusPill = new Border();
        _statusPill.Background = _theme.PillBg;
        _statusPill.BorderBrush = _theme.TileBorder;
        _statusPill.BorderThickness = new Thickness(1);
        _statusPill.CornerRadius = new CornerRadius(16);
        _statusPill.Height = 32;
        _statusPill.Padding = new Thickness(12, 0, 12, 0);
        _statusPill.Margin = new Thickness(0, 0, 8, 0);
        StackPanel pillIn = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        _statusDot = new ShapeEllipse { Width = 8, Height = 8, Fill = _theme.Text3, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 7, 0) };
        _statusText = new TextBlock { Text = "Checking…", FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = _theme.Text };
        pillIn.Children.Add(_statusDot);
        pillIn.Children.Add(_statusText);
        _statusPill.Child = pillIn;
        actions.Children.Add(_statusPill);

        _keysBtn = new Border();
        _keysBtn.Background = _theme.PillBg;
        _keysBtn.BorderBrush = _theme.TileBorder;
        _keysBtn.BorderThickness = new Thickness(1);
        _keysBtn.CornerRadius = new CornerRadius(16);
        _keysBtn.Height = 32;
        _keysBtn.Padding = new Thickness(12, 0, 12, 0);
        _keysBtn.Margin = new Thickness(0, 0, 8, 0);
        _keysBtn.Cursor = Cursors.Hand;
        StackPanel keysIn = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        _keysIcon = Glyph("\uE765", 13.5, _theme.Text2);
        _keysIcon.Margin = new Thickness(0, 0, 6, 0);
        _keysText = new TextBlock { Text = "Shortcuts", FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = _theme.Text2 };
        keysIn.Children.Add(_keysIcon);
        keysIn.Children.Add(_keysText);
        _keysBtn.Child = keysIn;
        _keysBtn.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        _keysBtn.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; ShowShortcuts(); };
        actions.Children.Add(_keysBtn);

        actions.Children.Add(TitleBtn("\uE921", delegate { WindowState = WindowState.Minimized; }, false, out gx));
        actions.Children.Add(TitleBtn("\uE922", delegate { WindowState = (WindowState == WindowState.Maximized) ? WindowState.Normal : WindowState.Maximized; }, false, out _maxGlyph));
        actions.Children.Add(TitleBtn("\uE8BB", delegate { Close(); }, true, out gx));
        header.Children.Add(actions);

        // ===== Body: Sidebar + Main Workspace =====
        Grid body = new Grid();
        Grid.SetRow(body, 1);
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        _root.Children.Add(body);

        // ----- Left Sidebar -----
        _sidebar = new Border();
        _sidebar.Width = _sidebarCompact ? 72 : 244;
        _sidebar.Background = _theme.SidebarBg;
        _sidebar.BorderBrush = _theme.Divider;
        _sidebar.BorderThickness = new Thickness(0, 0, 1, 0);
        _sidebar.ClipToBounds = true;
        Grid.SetColumn(_sidebar, 0);
        body.Children.Add(_sidebar);

        Grid sideGrid = new Grid { Margin = new Thickness(14, 14, 14, 16) };
        sideGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        sideGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        sideGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        sideGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        _sidebar.Child = sideGrid;

        StackPanel nav = new StackPanel();
        Grid.SetRow(nav, 0);
        string[] navGlyphs = new string[] { "\uE8EA", "\uE767", "\uE7F4", "\uE714", "\uE756", "\uE946" };
        string[] navNames = new string[] { "Home & Connection", "Video & Audio", "Window & Control", "Recording & Tools", "Command & Log", "About & Updates" };
        for (int i = 0; i < navNames.Length; i++) nav.Children.Add(NavItem(navGlyphs[i], navNames[i], i));
        sideGrid.Children.Add(nav);

        // Appearance + Active Profile summary
        StackPanel midSide = new StackPanel { Margin = new Thickness(0, 12, 0, 0) };
        Border divSide = new Border { Height = 1, Margin = new Thickness(0, 0, 0, 12) };
        divSide.SetResourceReference(Border.BackgroundProperty, "Divider");
        midSide.Children.Add(divSide);

        _appearanceHeader = new TextBlock { Text = "APPEARANCE", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = _theme.Text3, Margin = new Thickness(4, 0, 4, 7) };
        midSide.Children.Add(_appearanceHeader);

        _appearanceGroup = new Border();
        _appearanceGroup.Background = _theme.SegBg;
        _appearanceGroup.BorderBrush = _theme.TileBorder;
        _appearanceGroup.BorderThickness = new Thickness(1);
        _appearanceGroup.CornerRadius = new CornerRadius(18);
        _appearanceGroup.Padding = new Thickness(3);
        _appearanceGroup.Margin = new Thickness(0, 0, 0, 12);
        Grid themeGrid = new Grid();
        themeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        themeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        _btnLight = new Border { CornerRadius = new CornerRadius(15), Padding = new Thickness(8, 6, 8, 6), Cursor = Cursors.Hand };
        StackPanel lSp = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        _lightIcon = Glyph("\uE706", 13, _theme.Text3);
        _lightIcon.Margin = new Thickness(0, 0, 5, 0);
        _lightLabel = new TextBlock { Text = "Light", FontSize = 12, FontWeight = FontWeights.SemiBold };
        lSp.Children.Add(_lightIcon); lSp.Children.Add(_lightLabel);
        _btnLight.Child = lSp;
        _btnLight.MouseLeftButtonUp += delegate { SetTheme(false, true); };
        Grid.SetColumn(_btnLight, 0);
        themeGrid.Children.Add(_btnLight);

        _btnDark = new Border { CornerRadius = new CornerRadius(15), Padding = new Thickness(8, 6, 8, 6), Cursor = Cursors.Hand };
        StackPanel dSp = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        _darkIcon = Glyph("\uE708", 13, _theme.Text3);
        _darkIcon.Margin = new Thickness(0, 0, 5, 0);
        _darkLabel = new TextBlock { Text = "Dark", FontSize = 12, FontWeight = FontWeights.SemiBold };
        dSp.Children.Add(_darkIcon); dSp.Children.Add(_darkLabel);
        _btnDark.Child = dSp;
        _btnDark.MouseLeftButtonUp += delegate { SetTheme(true, true); };
        Grid.SetColumn(_btnDark, 1);
        themeGrid.Children.Add(_btnDark);

        _appearanceGroup.Child = themeGrid;
        midSide.Children.Add(_appearanceGroup);
        UpdateAppearanceToggleVisual();

        _sumCard = new Border();
        _sumCard.Background = _theme.TileBg;
        _sumCard.BorderBrush = _theme.TileBorder;
        _sumCard.BorderThickness = new Thickness(1);
        _sumCard.CornerRadius = new CornerRadius(14);
        _sumCard.Padding = new Thickness(13, 10, 13, 10);
        StackPanel sumIn = new StackPanel();
        _sumHeader = new TextBlock { Text = "ACTIVE PROFILE", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = _theme.Primary };
        _sumTitle = new TextBlock { Text = "", FontSize = 13, FontWeight = FontWeights.Bold, Foreground = _theme.Text, Margin = new Thickness(0, 2, 0, 3) };
        _sumLine1 = new TextBlock { Text = "", FontSize = 11.5, FontFamily = MonoFont, Foreground = _theme.Text2 };
        _sumLine2 = new TextBlock { Text = "", FontSize = 11.5, Foreground = _theme.Text3, Margin = new Thickness(0, 2, 0, 0) };
        sumIn.Children.Add(_sumHeader);
        sumIn.Children.Add(_sumTitle);
        sumIn.Children.Add(_sumLine1);
        sumIn.Children.Add(_sumLine2);
        _sumCard.Child = sumIn;
        midSide.Children.Add(_sumCard);

        Grid.SetRow(midSide, 1);
        sideGrid.Children.Add(midSide);

        // Bottom actions
        StackPanel bottom = new StackPanel();
        Border bDiv = new Border { Height = 1, Margin = new Thickness(0, 0, 0, 10) };
        bDiv.SetResourceReference(Border.BackgroundProperty, "Divider");
        bottom.Children.Add(bDiv);

        _btnStop = SideBtn("\uE71A", "Stop Mirroring", "BtnDanger", 42);
        _btnStop.Margin = new Thickness(0, 0, 0, 6);
        _btnStop.Visibility = Visibility.Collapsed;
        _btnStop.Click += delegate { StopMirroring(); };
        bottom.Children.Add(_btnStop);

        _startHost = new Border { Background = Brushes.Transparent, Margin = new Thickness(0, 0, 0, 6) };
        _btnStart = SideBtn("\uE768", "Start Mirroring", "BtnPrimary", 44);
        _btnStart.FontSize = 13.5;
        _btnStart.Click += delegate { StartMirroring(); };
        _startHost.Child = _btnStart;
        TranslateTransform startT = new TranslateTransform();
        _startHost.RenderTransform = startT;
        bottom.Children.Add(_startHost);
        AttachMagnetic(_startHost, startT);

        _exitBtn = SideBtn("\uE7E8", "Quit App", "BtnGhost", 34);
        _exitBtn.FontSize = 12;
        _exitBtn.Click += delegate { ExitApp(); };
        bottom.Children.Add(_exitBtn);

        Grid.SetRow(bottom, 3);
        sideGrid.Children.Add(bottom);

        // ----- Main Workspace Scroll -----
        _panelScroll = new ScrollViewer();
        _panelScroll.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
        _panelScroll.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
        Grid.SetColumn(_panelScroll, 1);
        body.Children.Add(_panelScroll);

        Grid panelHost = new Grid { Margin = new Thickness(24, 20, 24, 20) };
        _panelScroll.Content = panelHost;

        panelHost.Children.Add(BuildHomeTab());
        panelHost.Children.Add(BuildAvTab());
        panelHost.Children.Add(BuildWindowTab());
        panelHost.Children.Add(BuildRecordTab());
        panelHost.Children.Add(BuildLogTab());
        panelHost.Children.Add(BuildAboutTab());

        ApplySidebarCompactState();
        SelectTab(0, false);
        TrySetWindowIcon();
    }

    // ========== TAB 1: HOME & CONNECTION ==========
    UIElement BuildHomeTab()
    {
        StackPanel panel = new StackPanel { Visibility = Visibility.Collapsed };
        _panels.Add(panel);

        StackPanel devBody;
        Border devCard = FrostedCard(null, null, out devBody);

        Grid devHead = new Grid { Margin = new Thickness(0, 0, 0, 14) };
        devHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        devHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        StackPanel titleCol = new StackPanel();
        titleCol.Children.Add(DynTxt("Device & Connection", 16.5, "Txt", FontWeights.Bold));
        TextBlock devSub = DynTxt("Auto-updates every 15s on USB or Wi-Fi ADB detection.", 12.5, "Txt3", FontWeights.Normal);
        devSub.Margin = new Thickness(0, 2, 0, 0);
        titleCol.Children.Add(devSub);
        Grid.SetColumn(titleCol, 0);
        devHead.Children.Add(titleCol);

        StackPanel devControls = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        _devicePills = new WrapPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 0) };
        devControls.Children.Add(_devicePills);
        _checkScrcpyBtn = MakeIconBtn("\uE896", "Check scrcpy", "BtnDevice", 34);
        _checkScrcpyBtn.FontSize = 12;
        _checkScrcpyBtn.Margin = new Thickness(0, 0, 6, 0);
        _checkScrcpyBtn.ToolTip = "Verify scrcpy is installed, or auto-install via WinGet";
        _checkScrcpyBtn.Click += delegate { CheckOrInstallScrcpy(); };
        devControls.Children.Add(_checkScrcpyBtn);

        Button refreshBtn = MakeIconBtn("\uE72C", "Refresh", "BtnDevice", 34);
        refreshBtn.FontSize = 12;
        refreshBtn.Click += delegate { _detailsFetchedFor = ""; RefreshDevicesAsync(); };
        devControls.Children.Add(refreshBtn);
        Grid.SetColumn(devControls, 1);
        devHead.Children.Add(devControls);
        devBody.Children.Add(devHead);

        // 6-Tile Specs Grid (proportional widths so nothing truncates awkwardly)
        Grid specs = new Grid { Margin = new Thickness(0, 2, 0, 16) };
        specs.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.15, GridUnitType.Star) });
        specs.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.35, GridUnitType.Star) });
        specs.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.95, GridUnitType.Star) });
        specs.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.05, GridUnitType.Star) });
        specs.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.05, GridUnitType.Star) });
        specs.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.85, GridUnitType.Star) });

        _specDevice = AddSpecTile(specs, 0, "Device", "—", false);
        _specConn = AddSpecTile(specs, 1, "Connection", "—", true);
        _specAndroid = AddSpecTile(specs, 2, "Android", "—", true);
        _specRes = AddSpecTile(specs, 3, "Resolution", "—", true);
        Border batTile = BuildBatteryTile();
        Grid.SetColumn(batTile, 4);
        specs.Children.Add(batTile);
        _specStatus = AddSpecTile(specs, 5, "Status", "Stopped", false);
        devBody.Children.Add(specs);

        // Wi-Fi ADB Bar
        Border wifiDiv = new Border { Height = 1, Margin = new Thickness(0, 0, 0, 14) };
        wifiDiv.SetResourceReference(Border.BackgroundProperty, "Divider");
        devBody.Children.Add(wifiDiv);

        WrapPanel wifiBar = new WrapPanel { VerticalAlignment = VerticalAlignment.Bottom };

        StackPanel ipField = FieldCol("Phone IP Address");
        ipField.Margin = new Thickness(0, 0, 10, 4);
        _ipBox = MakeTx(_s.wifiIp, true, 38);
        _ipBox.Width = 172;
        _ipBox.TextChanged += delegate { _s.wifiIp = _ipBox.Text; DebounceSave(); };
        ipField.Children.Add(_ipBox);
        wifiBar.Children.Add(ipField);

        StackPanel portField = FieldCol("Port");
        portField.Margin = new Thickness(0, 0, 10, 4);
        _portBox = MakeTx(string.IsNullOrEmpty(_s.wifiPort) ? "5555" : _s.wifiPort, true, 38);
        _portBox.Width = 86;
        _portBox.TextAlignment = TextAlignment.Center;
        _portBox.TextChanged += delegate { _s.wifiPort = _portBox.Text; DebounceSave(); };
        portField.Children.Add(_portBox);
        wifiBar.Children.Add(portField);

        Button connBtn = MakeIconBtn("\uE701", "Wi-Fi Connect", "BtnBase", 38);
        connBtn.Margin = new Thickness(0, 0, 8, 4);
        connBtn.VerticalAlignment = VerticalAlignment.Bottom;
        connBtn.Click += delegate { ConnectWifi(); };
        wifiBar.Children.Add(connBtn);

        Button discBtn = MakeIconBtn("\uE71B", "Disconnect", "BtnDanger", 38);
        discBtn.Margin = new Thickness(0, 0, 8, 4);
        discBtn.VerticalAlignment = VerticalAlignment.Bottom;
        discBtn.Click += delegate { DisconnectWifi(); };
        wifiBar.Children.Add(discBtn);

        Button tcpBtn = MakeIconBtn("\uE8AB", "Switch USB to Wi-Fi", "BtnGhost", 38);
        tcpBtn.Margin = new Thickness(0, 0, 0, 4);
        tcpBtn.VerticalAlignment = VerticalAlignment.Bottom;
        tcpBtn.ToolTip = "Enable TCP/IP on the connected USB phone and connect over Wi-Fi";
        tcpBtn.Click += delegate { ConvertToWifi(); };
        wifiBar.Children.Add(tcpBtn);

        devBody.Children.Add(wifiBar);
        panel.Children.Add(devCard);

        // Quick Presets Card (3x2)
        StackPanel preBody;
        Border preCard = FrostedCard("Quick Presets", "One click configures resolution, bitrate, FPS, and audio.", out preBody);

        UniformGrid preGrid = new UniformGrid { Columns = 3 };
        string[] preNames = new string[] { "balanced", "quality", "light", "screenoff", "recordp", "readonly" };
        string[] preLabels = new string[] { "Balanced", "High Quality", "Lite — Weak Wi-Fi", "Phone Screen Off", "Record Video", "View Only" };
        string[] preIcons = new string[] { "\uE73E", "\uE7E6", "\uE870", "\uE708", "\uE7C8", "\uE890" };
        string[] preDescs = new string[] {
            "1280px · 4 Mbps · 60 FPS · Audio on",
            "Native (0) · 16 Mbps · 120 FPS",
            "800px · 1 Mbps · 30 FPS · No clipboard",
            "1024px · 8 Mbps · Turn off display",
            "8 Mbps · Auto-save MP4",
            "Mirror without input (-n)" };

        for (int i = 0; i < preNames.Length; i++)
        {
            Button pb = new Button();
            pb.SetResourceReference(FrameworkElement.StyleProperty, "BtnPreset");
            pb.Padding = new Thickness(16, 14, 16, 14);
            pb.Margin = new Thickness(4);
            pb.Height = 80;

            StackPanel inner = new StackPanel();
            Grid topLine = new Grid();
            topLine.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            topLine.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock title = DynTxt(preLabels[i], 14, "Txt", FontWeights.Bold);
            Grid.SetColumn(title, 0);
            TextBlock icon = Glyph(preIcons[i], 15.5, _theme.Text3);
            Grid.SetColumn(icon, 1);
            topLine.Children.Add(title);
            topLine.Children.Add(icon);

            TextBlock desc = DynTxt(preDescs[i], 11.5, "Txt3", FontWeights.Normal);
            desc.Margin = new Thickness(0, 6, 0, 0);
            desc.TextTrimming = TextTrimming.CharacterEllipsis;

            inner.Children.Add(topLine);
            inner.Children.Add(desc);
            pb.Content = inner;
            AttachPressScale(pb);

            string captured = preNames[i];
            _presetLabels[captured] = preLabels[i];
            _presetTitles[captured] = title;
            _presetIcons[captured] = icon;
            _presetBaseIcons[captured] = preIcons[i];
            _presetBtns[captured] = pb;
            pb.Click += delegate { ApplyPreset(captured); };
            preGrid.Children.Add(pb);
        }

        preBody.Children.Add(preGrid);
        panel.Children.Add(preCard);

        return panel;
    }

    TextBlock AddSpecTile(Grid grid, int col, string label, string value, bool mono)
    {
        Border tile = new Border();
        tile.SetResourceReference(Border.BackgroundProperty, "TileBg");
        tile.SetResourceReference(Border.BorderBrushProperty, "TileBorder");
        tile.BorderThickness = new Thickness(1);
        tile.CornerRadius = new CornerRadius(12);
        tile.Padding = new Thickness(12, 10, 12, 10);
        tile.Margin = new Thickness(col == 0 ? 0 : 4, 0, col == 5 ? 0 : 4, 0);

        StackPanel sp = new StackPanel();
        sp.Children.Add(DynTxt(label, 11, "Txt3", FontWeights.SemiBold));
        TextBlock val = DynTxt(value, mono ? 12 : 13, "Txt", FontWeights.Bold);
        if (mono) val.FontFamily = MonoFont;
        val.Margin = new Thickness(0, 4, 0, 0);
        val.TextTrimming = TextTrimming.CharacterEllipsis;
        sp.Children.Add(val);
        tile.Child = sp;
        Grid.SetColumn(tile, col);
        grid.Children.Add(tile);
        return val;
    }

    Border BuildBatteryTile()
    {
        Border tile = new Border();
        tile.SetResourceReference(Border.BackgroundProperty, "TileBg");
        tile.SetResourceReference(Border.BorderBrushProperty, "TileBorder");
        tile.BorderThickness = new Thickness(1);
        tile.CornerRadius = new CornerRadius(12);
        tile.Padding = new Thickness(12, 10, 12, 10);
        tile.Margin = new Thickness(4, 0, 4, 0);

        StackPanel sp = new StackPanel();
        sp.Children.Add(DynTxt("Battery", 11, "Txt3", FontWeights.SemiBold));
        StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 5, 0, 0), VerticalAlignment = VerticalAlignment.Center };
        _specBat = DynTxt("—", 12, "Primary", FontWeights.Bold);
        _specBat.FontFamily = MonoFont;
        row.Children.Add(_specBat);

        _batBarTrack = new Border { Width = 32, Height = 6, CornerRadius = new CornerRadius(3), Background = _theme.SurfaceVariant, Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
        _batBarFill = new Border { Height = 6, Width = 0, CornerRadius = new CornerRadius(3), Background = _theme.Primary, HorizontalAlignment = HorizontalAlignment.Left };
        _batBarTrack.Child = _batBarFill;
        row.Children.Add(_batBarTrack);

        sp.Children.Add(row);
        tile.Child = sp;
        return tile;
    }

    void UpdateBatteryColor()
    {
        if (_batBarFill == null) return;
        double pct = 0;
        double.TryParse(_lastBatteryLvl, out pct);
        _batBarFill.Background = (!string.IsNullOrEmpty(_lastBatteryLvl) && pct <= 20) ? _theme.Error : _theme.Primary;
    }

    // ========== TAB 2: VIDEO & AUDIO ==========
    UIElement BuildAvTab()
    {
        StackPanel panel = new StackPanel { Visibility = Visibility.Collapsed };
        _panels.Add(panel);

        StackPanel body;
        Border card = FrostedCard("Video & Audio", "Configure max resolution, frame rate, bitrate, and audio routing.", out body);

        body.Children.Add(MakeSegField("Max Resolution", "size",
            new string[] { "0", "1920", "1600", "1280", "1024", "800", "720" },
            new string[] { "Native", "1920", "1600", "1280", "1024", "800", "720" }));

        Grid fpsBitRow = new Grid { Margin = new Thickness(0, 4, 0, 8) };
        fpsBitRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        fpsBitRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(24) });
        fpsBitRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        StackPanel fpsCol = MakeSegField("Frame Rate (FPS)", "fps",
            new string[] { "0", "30", "60", "90", "120" },
            new string[] { "∞", "30", "60", "90", "120" });
        Grid.SetColumn(fpsCol, 0);
        fpsBitRow.Children.Add(fpsCol);

        StackPanel brCol = new StackPanel();
        brCol.Children.Add(DynTxt("Video Bitrate", 12, "Txt2", FontWeights.SemiBold));
        _bitrate = new BitrateSlider(_theme) { Margin = new Thickness(0, 4, 0, 2) };
        _bitrate.ValueChanged += delegate
        {
            _s.bitrate = _bitrate.Value;
            if (_bitrateCaption != null) _bitrateCaption.Text = BitrateCaption(_bitrate.Value);
            OnSettingChanged();
        };
        brCol.Children.Add(_bitrate);
        _bitrateCaption = DynTxt(BitrateCaption(_bitrate.Value), 11.5, "Txt3", FontWeights.Normal);
        brCol.Children.Add(_bitrateCaption);
        Grid.SetColumn(brCol, 2);
        fpsBitRow.Children.Add(brCol);
        body.Children.Add(fpsBitRow);

        Border div = new Border { Height = 1, Margin = new Thickness(0, 12, 0, 16) };
        div.SetResourceReference(Border.BackgroundProperty, "Divider");
        body.Children.Add(div);

        body.Children.Add(MakeToggleRow("audioOn", "Forward Audio", "Stream device audio directly to your PC speakers.", true));

        Grid audioOrient = new Grid { Margin = new Thickness(0, 10, 0, 4) };
        audioOrient.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        audioOrient.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(24) });
        audioOrient.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        StackPanel asCol = MakeSegField("Audio Source", "audioSrc",
            new string[] { "output", "playback", "mic", "mic-unprocessed" },
            new string[] { "Full Audio", "Apps Only", "Mic", "Raw Mic" });
        Grid.SetColumn(asCol, 0);
        audioOrient.Children.Add(asCol);

        StackPanel oCol = MakeSegField("Orientation", "orient",
            new string[] { "", "@0", "@90", "@180", "@270" },
            new string[] { "Auto", "0°", "90°", "180°", "270°" });
        Grid.SetColumn(oCol, 2);
        audioOrient.Children.Add(oCol);
        body.Children.Add(audioOrient);

        body.Children.Add(MakeSegField("Video Codec (--video-codec)", "codec",
            new string[] { "", "h264", "h265", "av1" },
            new string[] { "Auto", "H.264", "H.265 / HEVC", "AV1" }));

        panel.Children.Add(card);
        return panel;
    }

    // ========== TAB 3: WINDOW & CONTROL ==========
    UIElement BuildWindowTab()
    {
        StackPanel panel = new StackPanel { Visibility = Visibility.Collapsed };
        _panels.Add(panel);

        StackPanel body;
        Border card = FrostedCard("Window & Control", "Window behavior, clipboard sync, and input control options.", out body);

        UniformGrid tglGrid = new UniformGrid { Columns = 2, Margin = new Thickness(0, 0, 0, 14) };
        tglGrid.Children.Add(PadToggle(MakeToggleRow("onTop", "Always on top", null, true)));
        tglGrid.Children.Add(PadToggle(MakeToggleRow("fullscreen", "Start in fullscreen", null, true)));
        tglGrid.Children.Add(PadToggle(MakeToggleRow("borderless", "Borderless window", null, true)));
        tglGrid.Children.Add(PadToggle(MakeToggleRow("stayAwake", "Keep phone awake", null, true)));
        tglGrid.Children.Add(PadToggle(MakeToggleRow("touches", "Show touches", null, true)));
        tglGrid.Children.Add(PadToggle(MakeToggleRow("fpsCounter", "Print FPS counter in log", null, true)));
        tglGrid.Children.Add(PadToggle(MakeToggleRow("screensaver", "Disable PC screensaver", null, true)));
        tglGrid.Children.Add(PadToggle(MakeToggleRow("clipboard", "Clipboard sync", "Copy & paste between PC and phone", true)));
        tglGrid.Children.Add(PadToggle(MakeToggleRow("powerOff", "Power off screen on close", null, true)));
        tglGrid.Children.Add(PadToggle(MakeToggleRow("screenOff", "Turn phone screen off while mirroring", null, true)));
        tglGrid.Children.Add(PadToggle(MakeToggleRow("glassTray", "Glass WPF tray menu", "Matches Glacial Frost light/dark theme", true)));
        tglGrid.Children.Add(PadToggle(MakeToggleRow("startWithWindows", "Start with Windows", "Launch silently in the tray on sign-in", true)));
        body.Children.Add(tglGrid);

        Grid ctrlRow = new Grid { Margin = new Thickness(0, 4, 0, 0) };
        ctrlRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        ctrlRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(24) });
        ctrlRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        StackPanel cCol = MakeSegField("Control Mode", "control",
            new string[] { "", "-n" },
            new string[] { "Full Control (Mouse & Keyboard)", "View Only (-n)" });
        Grid.SetColumn(cCol, 0);
        ctrlRow.Children.Add(cCol);

        StackPanel saCol = FieldCol("Launch App on Start (Package Name, optional)");
        _startAppBox = MakeTx(_s.startApp, true, 40);
        _startAppBox.TextChanged += delegate { _s.startApp = _startAppBox.Text; OnSettingChanged(); };
        saCol.Children.Add(_startAppBox);
        Grid.SetColumn(saCol, 2);
        ctrlRow.Children.Add(saCol);
        body.Children.Add(ctrlRow);

        panel.Children.Add(card);
        return panel;
    }

    Border PadToggle(UIElement row)
    {
        return new Border { Child = row, Margin = new Thickness(10, 0, 10, 0) };
    }

    // ========== TAB 4: RECORDING & TOOLS ==========
    UIElement BuildRecordTab()
    {
        StackPanel panel = new StackPanel { Visibility = Visibility.Collapsed };
        _panels.Add(panel);

        Grid twoCols = new Grid();
        twoCols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        twoCols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(16) });
        twoCols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        StackPanel recBody;
        Border recCard = FrostedCard("Video Recording", "Save mirrored video directly to disk.", out recBody);
        recBody.Children.Add(MakeToggleRow("record", "Record screen while mirroring", null, false));

        StackPanel dirField = FieldCol("Output Folder");
        dirField.Margin = new Thickness(0, 12, 0, 12);
        Grid dirRow = new Grid();
        dirRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        dirRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        _recordDirBox = MakeTx(_s.recordDir, true, 38);
        _recordDirBox.TextChanged += delegate { _s.recordDir = _recordDirBox.Text; OnSettingChanged(); };
        Grid.SetColumn(_recordDirBox, 0);
        dirRow.Children.Add(_recordDirBox);
        Button browseBtn = MakeBtn("Browse", "BtnBase", 38);
        browseBtn.Margin = new Thickness(8, 0, 0, 0);
        browseBtn.Click += delegate { BrowseRecordFolder(); };
        Grid.SetColumn(browseBtn, 1);
        dirRow.Children.Add(browseBtn);
        dirField.Children.Add(dirRow);
        recBody.Children.Add(dirField);

        recBody.Children.Add(MakeSegField("Format", "recordFmt", new string[] { "mp4", "mkv" }, new string[] { "MP4", "MKV" }));
        Grid.SetColumn(recCard, 0);
        twoCols.Children.Add(recCard);

        StackPanel actBody;
        Border actCard = FrostedCard("Quick Actions", "Instant ADB utilities for screenshots and files.", out actBody);
        UniformGrid actGrid = new UniformGrid { Columns = 2 };
        actGrid.Children.Add(MakeActionTile("\uE722", "Screenshot", delegate { QuickScreenshot(); }));
        actGrid.Children.Add(MakeActionTile("\uE898", "Push File", delegate { QuickPush(); }));
        actGrid.Children.Add(MakeActionTile("\uE896", "Pull File", delegate { QuickPull(); }));
        actGrid.Children.Add(MakeActionTile("\uE8B7", "Recordings", delegate { OpenRecordings(); }));
        actBody.Children.Add(actGrid);

        Button copyTile = MakeActionTile("\uE8C8", "Copy Command", delegate { CopyCommand(); });
        copyTile.Margin = new Thickness(4, 10, 4, 0);
        actBody.Children.Add(copyTile);

        Grid.SetColumn(actCard, 2);
        twoCols.Children.Add(actCard);

        panel.Children.Add(twoCols);

        StackPanel stBody;
        Border stCard = FrostedCard("Storage & Paths", "Configuration lives in AppData and screenshots default to Pictures\\aecast.", out stBody);
        stCard.Margin = new Thickness(0, 16, 0, 0);

        Grid stGrid = new Grid();
        stGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        stGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(16) });
        stGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        StackPanel cfgCol = FieldCol("Config & Log Directory");
        Grid cfgRow = new Grid();
        cfgRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        cfgRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        TextBox cfgBox = MakeTx(ConfigDir(), true, 38);
        cfgBox.IsReadOnly = true;
        Grid.SetColumn(cfgBox, 0);
        cfgRow.Children.Add(cfgBox);
        Button openCfgBtn = MakeBtn("Open", "BtnBase", 38);
        openCfgBtn.Margin = new Thickness(8, 0, 0, 0);
        openCfgBtn.Click += delegate { OpenFolderSafe(ConfigDir()); };
        Grid.SetColumn(openCfgBtn, 1);
        cfgRow.Children.Add(openCfgBtn);
        cfgCol.Children.Add(cfgRow);
        Grid.SetColumn(cfgCol, 0);
        stGrid.Children.Add(cfgCol);

        StackPanel shCol = FieldCol("Screenshots Folder");
        Grid shRow = new Grid();
        shRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        shRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        _shotDirBox = MakeTx(_s.screenshotDir, true, 38);
        _shotDirBox.TextChanged += delegate { _s.screenshotDir = _shotDirBox.Text; DebounceSave(); };
        Grid.SetColumn(_shotDirBox, 0);
        shRow.Children.Add(_shotDirBox);
        Button shBrowse = MakeBtn("Browse", "BtnBase", 38);
        shBrowse.Margin = new Thickness(8, 0, 0, 0);
        shBrowse.Click += delegate
        {
            string picked = PickFolder("Select screenshots output folder", _shotDirBox.Text);
            if (!string.IsNullOrEmpty(picked)) _shotDirBox.Text = picked;
        };
        Grid.SetColumn(shBrowse, 1);
        shRow.Children.Add(shBrowse);
        shCol.Children.Add(shRow);
        Grid.SetColumn(shCol, 2);
        stGrid.Children.Add(shCol);

        stBody.Children.Add(stGrid);
        panel.Children.Add(stCard);
        return panel;
    }

    Button MakeActionTile(string glyph, string text, RoutedEventHandler onClick)
    {
        Button b = new Button();
        b.SetResourceReference(FrameworkElement.StyleProperty, "BtnActionTile");
        b.Height = 50;
        b.Margin = new Thickness(4);
        StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        TextBlock ic = Glyph(glyph, 15.5, _theme.Primary);
        ic.Margin = new Thickness(0, 0, 8, 0);
        sp.Children.Add(ic);
        sp.Children.Add(DynTxt(text, 13, "Txt", FontWeights.SemiBold));
        b.Content = sp;
        b.Click += onClick;
        AttachPressScale(b);
        return b;
    }

    // ========== TAB 5: COMMAND & LOG ==========
    UIElement BuildLogTab()
    {
        StackPanel panel = new StackPanel { Visibility = Visibility.Collapsed };
        _panels.Add(panel);

        StackPanel body;
        Border card = FrostedCard(null, null, out body);

        Grid cmdHead = new Grid { Margin = new Thickness(0, 0, 0, 10) };
        cmdHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        cmdHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        cmdHead.Children.Add(DynTxt("Command Preview", 16.5, "Txt", FontWeights.Bold));
        Button copyBtn = MakeIconBtn("\uE8C8", "Copy", "BtnDevice", 32);
        copyBtn.FontSize = 12;
        copyBtn.Click += delegate { CopyCommand(); };
        Grid.SetColumn(copyBtn, 1);
        cmdHead.Children.Add(copyBtn);
        body.Children.Add(cmdHead);

        _previewBox = MakeTx("", true, 42);
        _previewBox.Foreground = _theme.Primary;
        _previewBox.IsReadOnly = true;
        _previewBox.Margin = new Thickness(0, 0, 0, 18);
        body.Children.Add(_previewBox);

        Grid logHead = new Grid { Margin = new Thickness(0, 0, 0, 10) };
        logHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        logHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        logHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        logHead.Children.Add(DynTxt("Run Log", 14, "Txt", FontWeights.Bold));
        _runIndicator = DynTxt("", 12, "Primary", FontWeights.SemiBold);
        _runIndicator.Margin = new Thickness(12, 0, 0, 0);
        _runIndicator.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(_runIndicator, 1);
        logHead.Children.Add(_runIndicator);
        Button clearBtn = MakeBtn("Clear", "BtnGhost", 30);
        clearBtn.FontSize = 12;
        clearBtn.MinWidth = 60;
        clearBtn.Click += delegate { _log.Document.Blocks.Clear(); };
        Grid.SetColumn(clearBtn, 2);
        logHead.Children.Add(clearBtn);
        body.Children.Add(logHead);

        _logBorder = new Border();
        _logBorder.Background = _theme.LogBg;
        _logBorder.BorderBrush = _theme.TileBorder;
        _logBorder.BorderThickness = new Thickness(1);
        _logBorder.CornerRadius = new CornerRadius(14);
        _logBorder.Padding = new Thickness(12);
        _logBorder.Height = 320;

        _log = new RichTextBox();
        _log.Background = Brushes.Transparent;
        _log.BorderThickness = new Thickness(0);
        _log.FontFamily = MonoFont;
        _log.FontSize = 12;
        _log.IsReadOnly = true;
        _log.IsUndoEnabled = false;
        _log.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
        _log.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
        _logBorder.Child = _log;
        body.Children.Add(_logBorder);

        panel.Children.Add(card);
        return panel;
    }

    // ========== TAB 6: ABOUT & UPDATES ==========
    UIElement BuildAboutTab()
    {
        StackPanel panel = new StackPanel { Visibility = Visibility.Collapsed };
        _panels.Add(panel);

        StackPanel body;
        Border card = FrostedCard(null, null, out body);

        Grid head = new Grid { Margin = new Thickness(0, 0, 0, 16) };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        StackPanel hLeft = new StackPanel();
        hLeft.Children.Add(DynTxt("About & Updates", 16.5, "Txt", FontWeights.Bold));
        TextBlock hSub = DynTxt("Build metadata, runtime stack, and GitHub Releases.", 12.5, "Txt3", FontWeights.Normal);
        hSub.Margin = new Thickness(0, 2, 0, 0);
        hLeft.Children.Add(hSub);
        head.Children.Add(hLeft);

        Border verPill = new Border();
        verPill.SetResourceReference(Border.BackgroundProperty, "TileBg");
        verPill.SetResourceReference(Border.BorderBrushProperty, "TileBorder");
        verPill.BorderThickness = new Thickness(1);
        verPill.CornerRadius = new CornerRadius(14);
        verPill.Padding = new Thickness(12, 6, 12, 6);
        verPill.VerticalAlignment = VerticalAlignment.Top;
        TextBlock verTxt = DynTxt("v" + AppVersion, 12, "Txt", FontWeights.Bold);
        verTxt.FontFamily = MonoFont;
        verPill.Child = verTxt;
        Grid.SetColumn(verPill, 1);
        head.Children.Add(verPill);
        body.Children.Add(head);

        Grid infoGrid = new Grid();
        infoGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        infoGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
        infoGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        infoGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
        infoGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        AddAboutTile(infoGrid, 0, "VERSION INFO", "aecast v" + AppVersion, "Built with Windows csc.exe");
        AddAboutTile(infoGrid, 2, "RUNTIME STACK", "WPF + scrcpy + adb", "Zero external dependencies");
        AddAboutTile(infoGrid, 4, "LICENSE", "MIT License", "github.com/" + RepoSlug);
        body.Children.Add(infoGrid);

        StackPanel actRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 18, 0, 0) };
        _checkUpdateBtn = MakeIconBtn("\uE896", "Check for Updates", "BtnPrimary", 38);
        _checkUpdateBtn.Click += delegate { CheckForUpdatesAsync(); };
        actRow.Children.Add(_checkUpdateBtn);

        _openReleaseBtn = MakeBtn("Open Release Page", "BtnBase", 38);
        _openReleaseBtn.Margin = new Thickness(8, 0, 0, 0);
        _openReleaseBtn.Visibility = Visibility.Collapsed;
        _openReleaseBtn.Click += delegate
        {
            try { Process.Start(new ProcessStartInfo(_updateUrl) { UseShellExecute = true }); }
            catch { }
        };
        actRow.Children.Add(_openReleaseBtn);

        Button repoBtn = MakeBtn("Open GitHub Repo", "BtnGhost", 38);
        repoBtn.Margin = new Thickness(8, 0, 0, 0);
        repoBtn.Click += delegate
        {
            try { Process.Start(new ProcessStartInfo("https://github.com/" + RepoSlug) { UseShellExecute = true }); }
            catch { }
        };
        actRow.Children.Add(repoBtn);
        body.Children.Add(actRow);

        _updateStatus = DynTxt("", 12.5, "Txt3", FontWeights.SemiBold);
        _updateStatus.Margin = new Thickness(2, 10, 0, 0);
        body.Children.Add(_updateStatus);

        panel.Children.Add(card);
        return panel;
    }

    void AddAboutTile(Grid g, int col, string label, string title, string sub)
    {
        Border tile = new Border();
        tile.SetResourceReference(Border.BackgroundProperty, "TileBg");
        tile.SetResourceReference(Border.BorderBrushProperty, "TileBorder");
        tile.BorderThickness = new Thickness(1);
        tile.CornerRadius = new CornerRadius(14);
        tile.Padding = new Thickness(16, 14, 16, 14);
        StackPanel sp = new StackPanel();
        sp.Children.Add(DynTxt(label, 10.5, "Txt3", FontWeights.Bold));
        TextBlock tt = DynTxt(title, 15, "Txt", FontWeights.Bold);
        tt.Margin = new Thickness(0, 4, 0, 0);
        sp.Children.Add(tt);
        TextBlock sb = DynTxt(sub, 11.5, "Txt3", FontWeights.Normal);
        sb.Margin = new Thickness(0, 3, 0, 0);
        sp.Children.Add(sb);
        tile.Child = sp;
        Grid.SetColumn(tile, col);
        g.Children.Add(tile);
    }

    void CheckForUpdatesAsync()
    {
        if (_checkUpdateBtn != null) _checkUpdateBtn.IsEnabled = false;
        if (_openReleaseBtn != null) _openReleaseBtn.Visibility = Visibility.Collapsed;
        if (_updateStatus != null)
        {
            _updateStatus.Text = "Checking GitHub releases...";
            _updateStatus.Foreground = _theme.Text3;
        }
        ThreadPool.QueueUserWorkItem(delegate
        {
            bool hasUpdate = false;
            string url = "https://github.com/" + RepoSlug + "/releases";
            string msg = "";
            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | (SecurityProtocolType)768 | SecurityProtocolType.Tls;
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create("https://api.github.com/repos/" + RepoSlug + "/releases/latest");
                req.Method = "GET";
                req.UserAgent = "aecast/" + AppVersion;
                req.Accept = "application/vnd.github+json";
                req.Timeout = 10000;
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (StreamReader sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                {
                    string json = sr.ReadToEnd();
                    Match mTag = Regex.Match(json, "\"tag_name\"\\s*:\\s*\"([^\"]+)\"");
                    Match mUrl = Regex.Match(json, "\"html_url\"\\s*:\\s*\"(https://github\\.com/[^\"]+/releases/tag/[^\"]+)\"");
                    string tag = mTag.Success ? mTag.Groups[1].Value.Trim().TrimStart('v', 'V') : "";
                    if (mUrl.Success) url = mUrl.Groups[1].Value;
                    Version vLatest, vCur;
                    if (Version.TryParse(tag, out vLatest) && Version.TryParse(AppVersion, out vCur))
                    {
                        if (vLatest > vCur) { hasUpdate = true; msg = "Update available: v" + tag; }
                        else msg = "You are up to date (v" + AppVersion + ")";
                    }
                    else msg = string.IsNullOrEmpty(tag) ? "No release tag found" : "Latest release: v" + tag;
                }
            }
            catch (Exception ex)
            {
                msg = "Could not check updates: " + ex.Message;
            }
            Dispatcher.BeginInvoke(new Action(delegate
            {
                _updateUrl = url;
                if (_checkUpdateBtn != null) _checkUpdateBtn.IsEnabled = true;
                if (_updateStatus != null)
                {
                    _updateStatus.Text = msg;
                    _updateStatus.Foreground = hasUpdate ? _theme.Primary : (msg.StartsWith("You are up") ? _theme.Success : _theme.Error);
                }
                if (_openReleaseBtn != null)
                    _openReleaseBtn.Visibility = hasUpdate ? Visibility.Visible : Visibility.Collapsed;
            }));
        });
    }

    static bool IsStartupEnabled()
    {
        try
        {
            using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", false))
                return k != null && k.GetValue("aecast") != null;
        }
        catch { return false; }
    }

    static void SetStartupEnabled(bool enable)
    {
        try
        {
            using (RegistryKey k = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run"))
            {
                if (k == null) return;
                if (enable)
                {
                    string exe = System.Reflection.Assembly.GetExecutingAssembly().Location;
                    k.SetValue("aecast", "\"" + exe + "\" --autostart");
                }
                else k.DeleteValue("aecast", false);
            }
        }
        catch { }
    }

    void OpenFolderSafe(string dir)
    {
        try
        {
            Directory.CreateDirectory(dir);
            Process.Start("explorer.exe", "\"" + dir + "\"");
        }
        catch (Exception ex) { AppendLog("ERROR: " + ex.Message); }
    }

    // ---------- Field Helpers ----------
    StackPanel FieldCol(string label)
    {
        StackPanel sp = new StackPanel();
        TextBlock l = DynTxt(label, 12, "Txt2", FontWeights.SemiBold);
        l.Margin = new Thickness(0, 0, 0, 6);
        sp.Children.Add(l);
        return sp;
    }

    StackPanel MakeSegField(string label, string key, string[] values, string[] labels)
    {
        StackPanel sp = FieldCol(label);
        sp.Margin = new Thickness(0, 0, 0, 14);
        SegmentedControl seg = new SegmentedControl(values, labels, GetSettingStr(key), _theme);
        seg.SelectionChanged += delegate
        {
            SetSettingStr(key, seg.SelectedValue);
            OnSettingChanged();
        };
        sp.Children.Add(seg);
        _segs[key] = seg;
        return sp;
    }

    Border MakeToggleRow(string key, string label, string sub, bool showDivider)
    {
        Border outer = new Border { Padding = new Thickness(0, 8, 0, 8) };
        if (showDivider)
        {
            outer.BorderThickness = new Thickness(0, 0, 0, 1);
            outer.SetResourceReference(Border.BorderBrushProperty, "Divider");
        }

        Grid row = new Grid();
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        StackPanel texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Cursor = Cursors.Hand };
        texts.Children.Add(DynTxt(label, 13, "Txt", FontWeights.Normal));
        if (!string.IsNullOrEmpty(sub))
            texts.Children.Add(DynTxt(sub, 11.5, "Txt3", FontWeights.Normal));
        Grid.SetColumn(texts, 0);
        row.Children.Add(texts);

        ToggleSwitch tgl = new ToggleSwitch(GetSettingBool(key), _theme) { VerticalAlignment = VerticalAlignment.Center };
        tgl.CheckedChanged += delegate
        {
            SetSettingBool(key, tgl.IsOn);
            OnSettingChanged();
        };
        Grid.SetColumn(tgl, 1);
        row.Children.Add(tgl);

        texts.MouseLeftButtonDown += delegate { tgl.SetOn(!tgl.IsOn, true); };
        _toggles[key] = tgl;
        outer.Child = row;
        return outer;
    }

    void AttachMagnetic(Border host, TranslateTransform t)
    {
        host.MouseMove += delegate(object s, MouseEventArgs e)
        {
            double w = host.ActualWidth, h = host.ActualHeight;
            if (w <= 0 || h <= 0) return;
            Point p = e.GetPosition(host);
            double dx = Math.Max(-1, Math.Min(1, (p.X - w / 2) / (w / 2))) * 6;
            double dy = Math.Max(-1, Math.Min(1, (p.Y - h / 2) / (h / 2))) * 4;
            t.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(dx, TimeSpan.FromMilliseconds(160)));
            t.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(dy, TimeSpan.FromMilliseconds(160)));
        };
        host.MouseLeave += delegate
        {
            BackEase back = new BackEase { Amplitude = 0.45, EasingMode = EasingMode.EaseOut };
            t.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(0, TimeSpan.FromMilliseconds(260)) { EasingFunction = back });
            t.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0, TimeSpan.FromMilliseconds(260)) { EasingFunction = back });
        };
    }

    UIElement BuildBrandMark()
    {
        // Razor-sharp native vector aecast emblem (phone + screen + broadcast waves)
        // Always crisp at any DPI and never falls back to scrcpy.png
        Canvas c = new Canvas { Width = 34, Height = 34 };

        System.Windows.Media.LinearGradientBrush bg = new System.Windows.Media.LinearGradientBrush(
            Color.FromRgb(0x0E, 0x7C, 0x86),
            Color.FromRgb(0x00, 0x3B, 0x44),
            new Point(1, 0), new Point(0, 1));
        bg.Freeze();
        System.Windows.Shapes.Rectangle sq = new System.Windows.Shapes.Rectangle
        {
            Width = 34, Height = 34, RadiusX = 9, RadiusY = 9, Fill = bg
        };
        c.Children.Add(sq);

        SolidColorBrush screenFill = new SolidColorBrush(Color.FromRgb(0x87, 0xD2, 0xE1));
        screenFill.Freeze();
        SolidColorBrush strokeBrush = new SolidColorBrush(Color.FromRgb(0xE8, 0xFB, 0xFF));
        strokeBrush.Freeze();

        // Back desktop screen
        System.Windows.Shapes.Rectangle desk = new System.Windows.Shapes.Rectangle
        {
            Width = 15, Height = 11, RadiusX = 2.2, RadiusY = 2.2,
            Fill = screenFill, Stroke = strokeBrush, StrokeThickness = 1.7
        };
        Canvas.SetLeft(desk, 11);
        Canvas.SetTop(desk, 12.5);
        c.Children.Add(desk);

        // Front overlapping phone
        System.Windows.Shapes.Rectangle phone = new System.Windows.Shapes.Rectangle
        {
            Width = 8.5, Height = 13.5, RadiusX = 2.2, RadiusY = 2.2,
            Fill = screenFill, Stroke = strokeBrush, StrokeThickness = 1.7
        };
        Canvas.SetLeft(phone, 7.5);
        Canvas.SetTop(phone, 14.5);
        c.Children.Add(phone);

        // Two subtle broadcast wave arcs (top-right)
        System.Windows.Shapes.Path arc1 = new System.Windows.Shapes.Path
        {
            Data = Geometry.Parse("M 21,9.5 A 3.6,3.6 0 0 1 24.6,13.1"),
            Stroke = strokeBrush, StrokeThickness = 1.6,
            StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round
        };
        c.Children.Add(arc1);

        System.Windows.Shapes.Path arc2 = new System.Windows.Shapes.Path
        {
            Data = Geometry.Parse("M 21,6.5 A 6.6,6.6 0 0 1 27.6,13.1"),
            Stroke = strokeBrush, StrokeThickness = 1.6,
            StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round
        };
        c.Children.Add(arc2);

        return new Viewbox { Child = c, Stretch = Stretch.Uniform };
    }

    void TrySetWindowIcon()
    {
        try
        {
            string ico = Path.Combine(_exeDir, "icon.ico");
            if (File.Exists(ico))
            {
                using (FileStream fs = File.OpenRead(ico))
                {
                    System.Windows.Media.Imaging.BitmapDecoder dec = System.Windows.Media.Imaging.BitmapDecoder.Create(
                        fs,
                        System.Windows.Media.Imaging.BitmapCreateOptions.None,
                        System.Windows.Media.Imaging.BitmapCacheOption.OnLoad);
                    System.Windows.Media.Imaging.BitmapFrame best = null;
                    foreach (System.Windows.Media.Imaging.BitmapFrame f in dec.Frames)
                    {
                        if (best == null || f.PixelWidth > best.PixelWidth) best = f;
                    }
                    if (best != null) { best.Freeze(); Icon = best; }
                }
                return;
            }
            string exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            if (!string.IsNullOrEmpty(exePath) && File.Exists(exePath))
            {
                using (System.Drawing.Icon dIco = System.Drawing.Icon.ExtractAssociatedIcon(exePath))
                {
                    if (dIco != null)
                    {
                        Icon = System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(
                            dIco.Handle, Int32Rect.Empty,
                            System.Windows.Media.Imaging.BitmapSizeOptions.FromEmptyOptions());
                    }
                }
            }
        }
        catch { }
    }

    // ---------- Shortcuts Modal ----------
    void ShowShortcuts()
    {
        Window w = new Window();
        w.Owner = this;
        w.Title = "Mirror Window Shortcuts";
        w.Width = 560;
        w.SizeToContent = SizeToContent.Height;
        w.ResizeMode = ResizeMode.NoResize;
        w.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        w.WindowStyle = WindowStyle.None;
        w.AllowsTransparency = true;
        w.Background = Brushes.Transparent;
        w.FontFamily = BodyFont;
        w.FlowDirection = FlowDirection.LeftToRight;
        w.KeyDown += delegate(object s, KeyEventArgs e) { if (e.Key == Key.Escape) w.Close(); };

        Border shell = new Border();
        shell.Background = _theme.ModalBg;
        shell.BorderBrush = _theme.TileBorder;
        shell.BorderThickness = new Thickness(1);
        shell.CornerRadius = new CornerRadius(18);
        shell.Padding = new Thickness(24);
        shell.Effect = new DropShadowEffect { BlurRadius = 22, ShadowDepth = 6, Opacity = 0.35, Color = Colors.Black };

        StackPanel sp = new StackPanel();
        Grid head = new Grid { Margin = new Thickness(0, 0, 0, 16) };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        StackPanel titles = new StackPanel();
        titles.Children.Add(new TextBlock { Text = "Mirror Window Shortcuts", FontSize = 17, FontWeight = FontWeights.Bold, Foreground = _theme.Text });
        titles.Children.Add(new TextBlock { Text = "MOD = Alt or Windows key · Drag & drop APK onto mirror window to install", FontSize = 12, Foreground = _theme.Text3, Margin = new Thickness(0, 3, 0, 0) });
        head.Children.Add(titles);

        Border closeBtn = new Border { Width = 32, Height = 32, CornerRadius = new CornerRadius(16), Background = _theme.TileBg, BorderBrush = _theme.TileBorder, BorderThickness = new Thickness(1), Cursor = Cursors.Hand };
        closeBtn.Child = Glyph("\uE8BB", 12, _theme.Text2);
        closeBtn.MouseLeftButtonUp += delegate { w.Close(); };
        Grid.SetColumn(closeBtn, 1);
        head.Children.Add(closeBtn);
        sp.Children.Add(head);

        UniformGrid grid = new UniformGrid { Columns = 2 };
        AddKeyTile(grid, "Close window", "MOD+Q");
        AddKeyTile(grid, "Fullscreen", "MOD+F");
        AddKeyTile(grid, "Home", "MOD+H");
        AddKeyTile(grid, "Back", "MOD+B");
        AddKeyTile(grid, "App Switcher", "MOD+S");
        AddKeyTile(grid, "Turn screen off", "MOD+O");
        AddKeyTile(grid, "Rotate screen", "MOD+R");
        AddKeyTile(grid, "Notification shade", "MOD+N");
        AddKeyTile(grid, "Copy", "MOD+C");
        AddKeyTile(grid, "Paste from PC", "MOD+V");
        sp.Children.Add(grid);

        shell.Child = sp;
        w.Content = shell;
        w.ShowDialog();
    }

    void AddKeyTile(UniformGrid grid, string label, string keyCombo)
    {
        Border b = new Border();
        b.Background = _theme.TileBg;
        b.BorderBrush = _theme.TileBorder;
        b.BorderThickness = new Thickness(1);
        b.CornerRadius = new CornerRadius(10);
        b.Padding = new Thickness(12, 8, 12, 8);
        b.Margin = new Thickness(4);

        Grid g = new Grid();
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        g.Children.Add(new TextBlock { Text = label, FontSize = 12.5, Foreground = _theme.Text, VerticalAlignment = VerticalAlignment.Center });

        TextBlock k = new TextBlock { Text = keyCombo, FontSize = 11.5, FontFamily = MonoFont, FontWeight = FontWeights.Bold, Foreground = _theme.Primary, VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(k, 1);
        g.Children.Add(k);
        b.Child = g;
        grid.Children.Add(b);
    }

    // ---------- System Tray ----------
    void SetupTray()
    {
        _tray = new Forms.NotifyIcon();
        try
        {
            string ico = Path.Combine(_exeDir, "icon.ico");
            _tray.Icon = File.Exists(ico) ? new System.Drawing.Icon(ico) : System.Drawing.SystemIcons.Application;
        }
        catch { _tray.Icon = System.Drawing.SystemIcons.Application; }
        _tray.Text = "aecast — scrcpy";
        _tray.Visible = true;

        Forms.ContextMenuStrip menu = new Forms.ContextMenuStrip();
        menu.RightToLeft = Forms.RightToLeft.No;
        Forms.ToolStripMenuItem miShow = new Forms.ToolStripMenuItem("Show Window");
        miShow.Click += delegate { ShowWindowFromTray(); };
        Forms.ToolStripMenuItem miHide = new Forms.ToolStripMenuItem("Hide Window");
        miHide.Click += delegate { Hide(); };
        _miStart = new Forms.ToolStripMenuItem("Start Mirroring");
        _miStart.Click += delegate { StartMirroring(); };
        _miStop = new Forms.ToolStripMenuItem("Stop Mirroring");
        _miStop.Click += delegate { StopMirroring(); };
        Forms.ToolStripMenuItem miExit = new Forms.ToolStripMenuItem("Quit App");
        miExit.Click += delegate { ExitApp(); };

        menu.Items.Add(miShow);
        menu.Items.Add(miHide);
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add(_miStart);
        menu.Items.Add(_miStop);
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add(miExit);
        _tray.ContextMenuStrip = null;
        _tray.MouseUp += delegate(object s, Forms.MouseEventArgs e)
        {
            if (e.Button == Forms.MouseButtons.Right)
            {
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    if (_s.glassTray) ShowWpfTrayMenu();
                    else
                    {
                        UpdateTrayMenu();
                        menu.Show(Forms.Control.MousePosition);
                    }
                }));
            }
        };
        _tray.MouseDoubleClick += delegate { ToggleWindowFromTray(); };
        menu.Opening += delegate { UpdateTrayMenu(); };
    }

    void ShowWpfTrayMenu()
    {
        if (_wpfTrayMenu != null && _wpfTrayMenu.IsOpen) { _wpfTrayMenu.IsOpen = false; return; }
        string selSerial = GetSelectedSerial();
        bool hasDev = !string.IsNullOrEmpty(selSerial);

        Popup pop = new Popup();
        pop.AllowsTransparency = true;
        pop.StaysOpen = false;
        pop.PopupAnimation = PopupAnimation.Fade;

        // Taskbar-safe popup position centered above the tray icon cursor (DPI-aware)
        double dpiX = 1.0, dpiY = 1.0;
        PresentationSource ps = PresentationSource.FromVisual(this);
        if (ps != null && ps.CompositionTarget != null)
        {
            dpiX = ps.CompositionTarget.TransformToDevice.M11;
            dpiY = ps.CompositionTarget.TransformToDevice.M22;
        }
        System.Drawing.Point mp = Forms.Control.MousePosition;
        System.Drawing.Rectangle wa = Forms.Screen.FromPoint(mp).WorkingArea;
        double pad = 16.0;
        double cardW = 244.0, cardH = 266.0;
        double totalW = cardW + (pad * 2.0), totalH = cardH + (pad * 2.0);
        double x = (mp.X / dpiX) - (totalW / 2.0);
        double y = (mp.Y / dpiY) - cardH - pad - 12.0;
        double minX = (wa.Left / dpiX) - pad + 8.0;
        double maxX = (wa.Right / dpiX) - totalW + pad - 8.0;
        double minY = (wa.Top / dpiY) - pad + 8.0;
        double maxY = (wa.Bottom / dpiY) - totalH + pad - 8.0;
        if (x < minX) x = minX;
        if (x > maxX) x = maxX;
        if (y < minY) y = minY;
        if (y > maxY) y = maxY;
        pop.Placement = PlacementMode.AbsolutePoint;
        pop.HorizontalOffset = x;
        pop.VerticalOffset = y;

        Border shell = new Border();
        shell.Margin = new Thickness(pad);
        shell.CornerRadius = new CornerRadius(16);
        shell.Background = _theme.IsDark ? GlacialTheme.A(234, 22, 26, 27) : GlacialTheme.A(242, 247, 250, 250);
        shell.BorderBrush = _theme.IsDark ? GlacialTheme.A(34, 255, 255, 255) : GlacialTheme.A(180, 190, 200, 203);
        shell.BorderThickness = new Thickness(1);
        shell.Padding = new Thickness(10, 10, 10, 8);
        shell.Width = cardW;
        shell.UseLayoutRounding = true;
        shell.SnapsToDevicePixels = true;
        shell.Effect = new DropShadowEffect { BlurRadius = 20, ShadowDepth = 4, Direction = 270, Opacity = 0.42, Color = Colors.Black };

        StackPanel list = new StackPanel();

        // Header matching AEDictation v2.3.1 tray card
        Grid hRow = new Grid { Margin = new Thickness(6, 4, 6, 10) };
        hRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        hRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        hRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        Border mark = new Border { Width = 34, Height = 34, CornerRadius = new CornerRadius(10), Background = _theme.IsDark ? GlacialTheme.A(255, 34, 41, 44) : _theme.PrimarySoft, BorderBrush = _theme.IsDark ? GlacialTheme.A(30, 255, 255, 255) : _theme.PrimaryBorder, BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 10, 0) };
        mark.Child = Glyph("\uE8EA", 16, _theme.Primary);
        Grid.SetColumn(mark, 0);
        hRow.Children.Add(mark);

        StackPanel titleStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        titleStack.Children.Add(new TextBlock { Text = "aecast", FontSize = 14, FontWeight = FontWeights.SemiBold, Foreground = _theme.Text });
        string sub = _running ? "Mirroring active" : (hasDev ? selSerial : "Mirror & ADB");
        titleStack.Children.Add(new TextBlock { Text = sub, FontSize = 11.5, Foreground = _running ? _theme.Success : _theme.Text3, TextTrimming = TextTrimming.CharacterEllipsis });
        Grid.SetColumn(titleStack, 1);
        hRow.Children.Add(titleStack);

        TextBlock vLbl = new TextBlock { Text = "v" + AppVersion, FontSize = 11, FontFamily = MonoFont, Foreground = _theme.Text3, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0) };
        Grid.SetColumn(vLbl, 2);
        hRow.Children.Add(vLbl);
        list.Children.Add(hRow);

        list.Children.Add(new Border { Height = 1, Background = _theme.Divider, Margin = new Thickness(4, 0, 4, 6) });
        list.Children.Add(BuildTrayRow(pop, "\uE8EA", "Open aecast", true, false, delegate { ShowWindowFromTray(); }));
        list.Children.Add(BuildTrayRow(pop, "\uE768", "Start Mirroring", !_running && _scrcpyFound && hasDev, false, delegate { StartMirroring(); }));
        list.Children.Add(BuildTrayRow(pop, "\uE71A", "Stop Mirroring", _running, false, delegate { StopMirroring(); }));
        list.Children.Add(BuildTrayRow(pop, "\uE722", "Quick Screenshot", hasDev, false, delegate { QuickScreenshot(); }));
        list.Children.Add(new Border { Height = 1, Background = _theme.Divider, Margin = new Thickness(4, 6, 4, 6) });
        list.Children.Add(BuildTrayRow(pop, "\uE7E8", "Exit aecast", true, true, delegate { ExitApp(); }));

        shell.Child = list;
        pop.Child = shell;

        pop.Opened += delegate
        {
            try
            {
                HwndSource hs = PresentationSource.FromVisual(shell) as HwndSource;
                if (hs != null && hs.Handle != IntPtr.Zero) SetForegroundWindow(hs.Handle);
            }
            catch { }
        };
        pop.Closed += delegate { if (object.ReferenceEquals(_wpfTrayMenu, pop)) _wpfTrayMenu = null; };
        _wpfTrayMenu = pop;
        pop.IsOpen = true;
    }

    Border BuildTrayRow(Popup pop, string glyph, string text, bool enabled, bool danger, Action onClick)
    {
        Border row = new Border { CornerRadius = new CornerRadius(9), Padding = new Thickness(10, 8, 12, 8), Margin = new Thickness(0, 1, 0, 1), Background = Brushes.Transparent, Cursor = enabled ? Cursors.Hand : Cursors.Arrow, Opacity = enabled ? 1.0 : 0.40 };
        StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        TextBlock ic = Glyph(glyph, 14, danger ? _theme.Error : _theme.Primary);
        ic.Width = 20;
        ic.Margin = new Thickness(0, 0, 10, 0);
        TextBlock lb = new TextBlock { Text = text, FontSize = 13, FontWeight = FontWeights.Medium, Foreground = danger ? _theme.Error : _theme.Text, VerticalAlignment = VerticalAlignment.Center };
        sp.Children.Add(ic);
        sp.Children.Add(lb);
        row.Child = sp;
        if (enabled)
        {
            row.MouseEnter += delegate { row.Background = danger ? _theme.ErrorBg : _theme.PrimarySoft; };
            row.MouseLeave += delegate { row.Background = Brushes.Transparent; };
            row.MouseLeftButtonUp += delegate
            {
                pop.IsOpen = false;
                Dispatcher.BeginInvoke(new Action(onClick), DispatcherPriority.Background);
            };
        }
        return row;
    }

    void UpdateTrayMenu()
    {
        if (_miStart == null) return;
        _miStop.Enabled = _running;
        _miStart.Enabled = !_running && _scrcpyFound && !string.IsNullOrEmpty(GetSelectedSerial());
    }

    void ToggleWindowFromTray()
    {
        if (IsVisible) Hide();
        else ShowWindowFromTray();
    }

    void ShowWindowFromTray()
    {
        Show();
        if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
        Activate();
        Focus();
        try { SetForegroundWindow(new WindowInteropHelper(this).Handle); } catch { }
    }

    [DllImport("user32.dll")]
    static extern bool SetForegroundWindow(IntPtr h);

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        if (!_exitConfirmed)
        {
            e.Cancel = true;
            Hide();
            if (!_balloonShown)
            {
                _balloonShown = true;
                try { _tray.ShowBalloonTip(3000, "aecast", "Running in the background. Double-click the tray icon to restore.", Forms.ToolTipIcon.Info); } catch { }
            }
            return;
        }
        base.OnClosing(e);
    }

    void OnClosedWindow(object sender, EventArgs e)
    {
        SaveSettings();
        if (_proc != null)
        {
            try { if (!_proc.HasExited) _proc.Kill(); } catch { }
            try { _proc.Dispose(); } catch { }
            _proc = null;
        }
        try { if (_tray != null) { _tray.Visible = false; _tray.Dispose(); } } catch { }
        if (_elapsedTimer != null) _elapsedTimer.Stop();
        if (_pulseTimer != null) _pulseTimer.Stop();
        if (_saveTimer != null) _saveTimer.Stop();
        if (_refreshTimer != null) _refreshTimer.Stop();
        if (_quitTimer != null) _quitTimer.Stop();
    }

    void ExitApp()
    {
        _exitConfirmed = true;
        Close();
    }

    // ---------- Settings ----------
    public static string ConfigDir()
    {
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "aecast");
    }
    string ConfigPath() { return Path.Combine(ConfigDir(), "config.json"); }

    void LoadSettings()
    {
        try
        {
            Directory.CreateDirectory(ConfigDir());
            string legacy = Path.Combine(_exeDir, "config.json");
            if (!File.Exists(ConfigPath()) && File.Exists(legacy))
            {
                try { File.Copy(legacy, ConfigPath(), false); } catch { }
            }
            if (File.Exists(ConfigPath()))
            {
                string rawJson = File.ReadAllText(ConfigPath(), Encoding.UTF8);
                using (MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(rawJson)))
                {
                    DataContractJsonSerializer ser = new DataContractJsonSerializer(typeof(AppSettings));
                    AppSettings loaded = ser.ReadObject(ms) as AppSettings;
                    if (loaded != null)
                    {
                        _s = loaded;
                        if (_s.configVersion < 2 || rawJson.IndexOf("\"glassTray\"", StringComparison.OrdinalIgnoreCase) < 0)
                        {
                            _s.glassTray = true;
                            _s.configVersion = 2;
                        }
                    }
                }
            }
        }
        catch { }
        if (string.IsNullOrEmpty(_s.recordDir)) _s.recordDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "aecast");
        if (string.IsNullOrEmpty(_s.screenshotDir)) _s.screenshotDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "aecast");
        if (_s.screenshotTimeoutSec < 5 || _s.screenshotTimeoutSec > 60) _s.screenshotTimeoutSec = 15;
        if (string.IsNullOrEmpty(_s.wifiPort)) _s.wifiPort = "5555";
        if (string.IsNullOrEmpty(_s.theme)) _s.theme = "dark";
    }

    void SaveSettings()
    {
        try
        {
            Directory.CreateDirectory(ConfigDir());
            DataContractJsonSerializer ser = new DataContractJsonSerializer(typeof(AppSettings));
            string tmp = ConfigPath() + ".tmp";
            using (FileStream fs = File.Create(tmp))
                ser.WriteObject(fs, _s);
            if (File.Exists(ConfigPath())) File.Replace(tmp, ConfigPath(), null);
            else File.Move(tmp, ConfigPath());
        }
        catch { }
    }

    void DebounceSave()
    {
        if (_saveTimer == null) return;
        _saveTimer.Stop();
        _saveTimer.Start();
    }

    bool GetSettingBool(string key)
    {
        switch (key)
        {
            case "audioOn": return _s.audioOn;
            case "onTop": return _s.onTop;
            case "fullscreen": return _s.fullscreen;
            case "borderless": return _s.borderless;
            case "stayAwake": return _s.stayAwake;
            case "touches": return _s.touches;
            case "fpsCounter": return _s.fpsCounter;
            case "screensaver": return _s.screensaver;
            case "clipboard": return _s.clipboard;
            case "powerOff": return _s.powerOff;
            case "screenOff": return _s.screenOff;
            case "record": return _s.record;
            case "glassTray": return _s.glassTray;
            case "startWithWindows": return IsStartupEnabled();
            default: return false;
        }
    }

    void SetSettingBool(string key, bool v)
    {
        switch (key)
        {
            case "audioOn": _s.audioOn = v; break;
            case "onTop": _s.onTop = v; break;
            case "fullscreen": _s.fullscreen = v; break;
            case "borderless": _s.borderless = v; break;
            case "stayAwake": _s.stayAwake = v; break;
            case "touches": _s.touches = v; break;
            case "fpsCounter": _s.fpsCounter = v; break;
            case "screensaver": _s.screensaver = v; break;
            case "clipboard": _s.clipboard = v; break;
            case "powerOff": _s.powerOff = v; break;
            case "screenOff": _s.screenOff = v; break;
            case "record": _s.record = v; break;
            case "glassTray": _s.glassTray = v; break;
            case "startWithWindows": SetStartupEnabled(v); break;
        }
    }

    string GetSettingStr(string key)
    {
        switch (key)
        {
            case "size": return _s.size;
            case "fps": return _s.fps;
            case "audioSrc": return _s.audioSrc;
            case "orient": return _s.orient;
            case "hwdec": return _s.hwdec;
            case "codec": return _s.codec;
            case "control": return _s.control;
            case "recordFmt": return _s.recordFmt;
            default: return "";
        }
    }

    void SetSettingStr(string key, string v)
    {
        switch (key)
        {
            case "size": _s.size = v; break;
            case "fps": _s.fps = v; break;
            case "audioSrc": _s.audioSrc = v; break;
            case "orient": _s.orient = v; break;
            case "hwdec": _s.hwdec = v; break;
            case "codec": _s.codec = v; break;
            case "control": _s.control = v; break;
            case "recordFmt": _s.recordFmt = v; break;
        }
    }

    void OnSettingChanged()
    {
        if (_suppress) return;
        if (!_applyingPreset) SetActivePreset(null);
        UpdatePreview();
        DebounceSave();
    }

    void RefreshControls(bool animate)
    {
        _suppress = true;
        foreach (KeyValuePair<string, SegmentedControl> kv in _segs)
            kv.Value.SelectValue(GetSettingStr(kv.Key), animate);
        foreach (KeyValuePair<string, ToggleSwitch> kv in _toggles)
            kv.Value.SetOn(GetSettingBool(kv.Key), animate);
        if (_bitrate != null) _bitrate.SetValue(_s.bitrate, animate);
        if (_bitrateCaption != null) _bitrateCaption.Text = BitrateCaption(_s.bitrate);
        if (_recordDirBox != null && !object.ReferenceEquals(Keyboard.FocusedElement, _recordDirBox)) _recordDirBox.Text = _s.recordDir;
        if (_startAppBox != null && !object.ReferenceEquals(Keyboard.FocusedElement, _startAppBox)) _startAppBox.Text = _s.startApp;
        _suppress = false;
    }

    void UpdateSummary()
    {
        if (_sumTitle == null) return;
        _sumTitle.Text = _activePresetLabel != null ? _activePresetLabel : "Custom Profile";
        string size = (string.IsNullOrEmpty(_s.size) || _s.size == "0") ? "Native" : _s.size + "px";
        string fps = (string.IsNullOrEmpty(_s.fps) || _s.fps == "0") ? "Max FPS" : _s.fps + " FPS";
        _sumLine1.Text = size + " · " + fps + " · " + _s.bitrate + "M";
        _sumLine2.Text = (_s.audioOn ? "Audio on" : "Audio off") + " · " + (_s.control == "-n" ? "View only" : "Full control");
    }

    string BitrateCaption(int v)
    {
        if (v <= 2) return "Lightweight — best for weak Wi-Fi and lowest latency.";
        if (v <= 6) return "Balanced — great for everyday USB or fast Wi-Fi use.";
        if (v <= 14) return "High — sharper image with higher bandwidth usage.";
        return "Maximum — best possible quality (USB recommended).";
    }

    // ---------- Presets ----------
    void SetActivePreset(string name)
    {
        _activePreset = name;
        _activePresetLabel = (name != null && _presetLabels.ContainsKey(name)) ? _presetLabels[name] : null;
        UpdateSummary();

        foreach (KeyValuePair<string, Button> kv in _presetBtns)
        {
            bool active = (kv.Key == name);
            kv.Value.SetResourceReference(FrameworkElement.StyleProperty, active ? "BtnPresetActive" : "BtnPreset");
            _presetTitles[kv.Key].SetResourceReference(TextBlock.ForegroundProperty, active ? "Primary" : "Txt");
            _presetIcons[kv.Key].Text = active ? "\uE73E" : _presetBaseIcons[kv.Key];
            _presetIcons[kv.Key].Foreground = active ? _theme.Primary : _theme.Text3;
        }
    }

    void ApplyPreset(string name)
    {
        _applyingPreset = true;
        _s.size = "1280"; _s.bitrate = 4; _s.fps = "60"; _s.audioOn = true; _s.audioSrc = "output";
        _s.orient = ""; _s.hwdec = ""; _s.control = "";
        _s.onTop = false; _s.fullscreen = false; _s.borderless = false; _s.stayAwake = false;
        _s.touches = false; _s.fpsCounter = false; _s.screensaver = true; _s.clipboard = true;
        _s.powerOff = false; _s.screenOff = false; _s.record = false; _s.recordFmt = "mp4";

        switch (name)
        {
            case "quality":
                _s.size = "0"; _s.bitrate = 16; _s.fps = "120";
                break;
            case "light":
                _s.size = "800"; _s.bitrate = 1; _s.fps = "30"; _s.clipboard = false;
                break;
            case "screenoff":
                _s.size = "1024"; _s.bitrate = 8; _s.screenOff = true;
                break;
            case "recordp":
                _s.bitrate = 8; _s.record = true;
                break;
            case "readonly":
                _s.control = "-n";
                break;
        }

        RefreshControls(true);
        _applyingPreset = false;
        SetActivePreset(name);
        UpdatePreview();
        DebounceSave();
        AppendLog("Applied preset: " + (_presetLabels.ContainsKey(name) ? _presetLabels[name] : name));
    }

    // ---------- scrcpy / adb Discovery ----------
    void FindTools()
    {
        string[] cands = new string[] { Path.Combine(_exeDir, "scrcpy", "scrcpy.exe"), Path.Combine(_exeDir, "scrcpy.exe") };
        foreach (string c in cands) if (File.Exists(c)) { _scrcpyPath = c; break; }

        if (string.IsNullOrEmpty(_scrcpyPath))
        {
            string baseDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Microsoft\WinGet\Packages");
            try
            {
                if (Directory.Exists(baseDir))
                {
                    string[] dirs = Directory.GetDirectories(baseDir, "Genymobile.scrcpy_*");
                    Array.Sort(dirs);
                    for (int i = dirs.Length - 1; i >= 0; i--)
                    {
                        string[] exes = Directory.GetFiles(dirs[i], "scrcpy.exe", SearchOption.AllDirectories);
                        if (exes.Length > 0) { _scrcpyPath = exes[0]; break; }
                    }
                }
            }
            catch { }
        }

        if (string.IsNullOrEmpty(_scrcpyPath))
        {
            string pathEnv = Environment.GetEnvironmentVariable("PATH");
            if (pathEnv != null)
            {
                foreach (string d in pathEnv.Split(';'))
                {
                    if (string.IsNullOrEmpty(d)) continue;
                    string c = Path.Combine(d, "scrcpy.exe");
                    if (File.Exists(c)) { _scrcpyPath = c; break; }
                }
            }
        }

        _scrcpyFound = !string.IsNullOrEmpty(_scrcpyPath) && File.Exists(_scrcpyPath);
        if (_scrcpyFound)
        {
            string adbNext = Path.Combine(Path.GetDirectoryName(_scrcpyPath), "adb.exe");
            _adbPath = File.Exists(adbNext) ? adbNext : "adb";
        }
    }

    void UpdateCheckScrcpyButton(string label, bool enabled)
    {
        if (_checkScrcpyBtn == null) return;
        _checkScrcpyBtn.IsEnabled = enabled;
        StackPanel sp = _checkScrcpyBtn.Content as StackPanel;
        if (sp != null && sp.Children.Count >= 2 && sp.Children[1] is TextBlock)
            ((TextBlock)sp.Children[1]).Text = label;
    }

    void CheckOrInstallScrcpy()
    {
        if (_installingScrcpy) return;
        FindTools();
        if (_scrcpyFound)
        {
            AppendLog("scrcpy found: " + _scrcpyPath);
            SetStatus("scrcpy ready", "ok");
            UpdateCheckScrcpyButton("scrcpy Ready", true);
            RefreshDevicesAsync();
            DispatcherTimer resetT = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2.5) };
            resetT.Tick += delegate
            {
                resetT.Stop();
                if (!_installingScrcpy) UpdateCheckScrcpyButton("Check scrcpy", true);
            };
            resetT.Start();
            return;
        }

        _installingScrcpy = true;
        UpdateCheckScrcpyButton("Installing...", false);
        SetStatus("Installing scrcpy...", "warn");
        AppendLog("scrcpy not found — starting auto-install via WinGet...");

        ThreadPool.QueueUserWorkItem(delegate
        {
            int exitCode = -1;
            string errorMsg = "";
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = "winget";
                psi.Arguments = "install --id Genymobile.scrcpy -e --source winget --accept-source-agreements --accept-package-agreements";
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;

                using (Process p = Process.Start(psi))
                {
                    if (p == null) throw new InvalidOperationException("Failed to start winget.");
                    p.OutputDataReceived += delegate(object s, DataReceivedEventArgs ev) { if (ev.Data != null) AppendLog(ev.Data); };
                    p.ErrorDataReceived += delegate(object s, DataReceivedEventArgs ev) { if (ev.Data != null) AppendLog(ev.Data); };
                    p.BeginOutputReadLine();
                    p.BeginErrorReadLine();
                    if (!p.WaitForExit(180000))
                    {
                        try { p.Kill(); } catch { }
                        errorMsg = "WinGet installation timed out.";
                    }
                    else
                    {
                        p.WaitForExit(1000);
                        exitCode = p.ExitCode;
                    }
                }
            }
            catch (Exception ex)
            {
                errorMsg = ex.Message;
            }

            Dispatcher.BeginInvoke(new Action(delegate
            {
                _installingScrcpy = false;
                FindTools();
                if (_scrcpyFound)
                {
                    AppendLog("Saved/installed scrcpy successfully: " + _scrcpyPath);
                    SetStatus("scrcpy installed", "ok");
                    UpdateCheckScrcpyButton("Check scrcpy", true);
                    UpdateStartEnabled();
                    UpdateTrayMenu();
                    RefreshDevicesAsync();
                }
                else
                {
                    string reason = !string.IsNullOrEmpty(errorMsg) ? errorMsg : ("winget exited with code " + exitCode);
                    AppendLog("ERROR: Auto-install failed (" + reason + "). Install manually from https://github.com/Genymobile/scrcpy/releases");
                    SetStatus("scrcpy install failed", "err");
                    UpdateCheckScrcpyButton("Install scrcpy", true);
                }
            }));
        });
    }

    string RunAdbCollect(string args)
    {
        StringBuilder sb = new StringBuilder();
        try
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = _adbPath;
            psi.Arguments = args;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            if (_scrcpyFound) psi.EnvironmentVariables["ADB"] = _adbPath;

            using (Process p = Process.Start(psi))
            {
                if (p == null) return "";
                p.OutputDataReceived += delegate(object s, DataReceivedEventArgs ev)
                {
                    if (ev.Data != null) lock (sb) { sb.AppendLine(ev.Data); }
                };
                p.ErrorDataReceived += delegate(object s, DataReceivedEventArgs ev)
                {
                    if (ev.Data != null) lock (sb) { sb.AppendLine(ev.Data); }
                };
                p.BeginOutputReadLine();
                p.BeginErrorReadLine();
                if (!p.WaitForExit(12000))
                {
                    try { p.Kill(); } catch { }
                }
                else
                {
                    p.WaitForExit(1000);
                }
            }
        }
        catch (Exception ex) { return "ERROR: " + ex.Message; }
        lock (sb) { return sb.ToString(); }
    }

    string GetSelectedSerial()
    {
        foreach (DeviceInfo d in _devices) if (d.Serial == _selectedSerial) return d.Serial;
        return _devices.Count > 0 ? _devices[0].Serial : "";
    }

    DeviceInfo GetSelectedDevice()
    {
        foreach (DeviceInfo d in _devices) if (d.Serial == _selectedSerial) return d;
        return _devices.Count > 0 ? _devices[0] : null;
    }

    void RefreshDevicesAsync()
    {
        if (!_scrcpyFound) { AppendLog("WARN: scrcpy.exe not found."); return; }
        if (_refreshing) return;
        _refreshing = true;
        ThreadPool.QueueUserWorkItem(delegate
        {
            string outp = RunAdbCollect("devices -l");
            List<DeviceInfo> list = new List<DeviceInfo>();
            foreach (string rawLine in outp.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string line = rawLine.Trim();
                if (line.StartsWith("List of devices") || line.StartsWith("* daemon")) continue;
                string[] parts = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 2) continue;
                DeviceInfo d = new DeviceInfo { Serial = parts[0], State = parts[1] };
                Match m = Regex.Match(line, @"model:(\S+)");
                d.Model = m.Success ? m.Groups[1].Value.Replace('_', ' ') : d.Serial;
                if (d.State == "device") list.Add(d);
            }
            Dispatcher.BeginInvoke(new Action(delegate { _refreshing = false; ApplyDevices(list); }));
        });
    }

    void ApplyDevices(List<DeviceInfo> list)
    {
        _devices = list;
        bool hadSelection = false;
        foreach (DeviceInfo d in list) if (d.Serial == _selectedSerial) hadSelection = true;
        if (!hadSelection && list.Count > 0) _selectedSerial = list[0].Serial;

        RenderDevicePills();
        if (list.Count == 0)
        {
            _lastAndroid = ""; _lastResolution = ""; _lastBatteryText = ""; _lastBatteryLvl = "";
            UpdateSpecsGrid(null);
            if (!_running) SetStatus("No device connected", "err");
        }
        else
        {
            DeviceInfo cur = GetSelectedDevice();
            if (cur != null && cur.IsWifi)
            {
                string[] sp = cur.Serial.Split(':');
                if (sp.Length == 2)
                {
                    if (!object.ReferenceEquals(Keyboard.FocusedElement, _ipBox)) _ipBox.Text = sp[0];
                    if (!object.ReferenceEquals(Keyboard.FocusedElement, _portBox)) _portBox.Text = sp[1];
                    _s.wifiIp = sp[0]; _s.wifiPort = sp[1];
                }
            }
            UpdateSpecsGrid(cur);
            if (!_running && cur != null) SetStatus((cur.IsWifi ? "Wi-Fi · " : "USB · ") + cur.Model, "ok");
            FetchDetailsAsync(cur != null ? cur.Serial : "");
        }

        UpdatePreview();
        UpdateStartEnabled();
        UpdateTrayMenu();

        if (_autostart && !_running && list.Count > 0)
        {
            _autostart = false;
            StartMirroring();
        }
    }

    void RenderDevicePills()
    {
        if (_devicePills == null) return;
        _devicePills.Children.Clear();
        foreach (DeviceInfo d in _devices)
        {
            bool active = (d.Serial == _selectedSerial);
            Button b = MakeIconBtn(d.IsWifi ? "\uE701" : "\uE88E", d.Model, active ? "BtnDeviceActive" : "BtnDevice", 34);
            b.FontSize = 12;
            b.Margin = new Thickness(0, 0, 6, 0);
            b.ToolTip = d.Serial + " (" + (d.IsWifi ? "Wi-Fi" : "USB") + ")";
            string captured = d.Serial;
            b.Click += delegate
            {
                _selectedSerial = captured;
                _detailsFetchedFor = "";
                RenderDevicePills();
                UpdateSpecsGrid(GetSelectedDevice());
                FetchDetailsAsync(captured);
                UpdatePreview();
                UpdateStartEnabled();
            };
            _devicePills.Children.Add(b);
        }
    }

    void UpdateSpecsGrid(DeviceInfo d)
    {
        if (_specDevice == null) return;
        if (d == null)
        {
            _specDevice.Text = "Disconnected";
            _specConn.Text = "—";
            _specAndroid.Text = "—";
            _specRes.Text = "—";
            _specBat.Text = "—";
            _batBarFill.Width = 0;
        }
        else
        {
            _specDevice.Text = d.Model;
            if (d.IsWifi)
            {
                string[] sp = d.Serial.Split(':');
                _specConn.Text = "Wi-Fi · " + (sp.Length > 0 ? sp[0] : d.Serial);
            }
            else
            {
                string shortSerial = d.Serial.Length > 10 ? d.Serial.Substring(0, 8) + "…" : d.Serial;
                _specConn.Text = "USB · " + shortSerial;
            }
            _specAndroid.Text = string.IsNullOrEmpty(_lastAndroid) ? "…" : "Android " + _lastAndroid;
            _specRes.Text = string.IsNullOrEmpty(_lastResolution) ? "…" : _lastResolution;
            _specBat.Text = string.IsNullOrEmpty(_lastBatteryText) ? "…" : _lastBatteryText;
            double pct = 0;
            double.TryParse(_lastBatteryLvl, out pct);
            _batBarFill.Width = 32.0 * Math.Max(0, Math.Min(100, pct)) / 100.0;
            UpdateBatteryColor();
        }
        if (_specStatus != null)
        {
            _specStatus.Text = _running ? ElapsedText() : "Stopped";
            _specStatus.Foreground = _running ? _theme.Success : _theme.Text3;
        }
    }

    void FetchDetailsAsync(string serial)
    {
        if (string.IsNullOrEmpty(serial) || _detailsFetchedFor == serial) return;
        _detailsFetchedFor = serial;
        ThreadPool.QueueUserWorkItem(delegate
        {
            string q = QuoteArg(serial);
            string ver = RunAdbCollect("-s " + q + " shell getprop ro.build.version.release").Trim();
            string bat = RunAdbCollect("-s " + q + " shell dumpsys battery");
            string lvl = "";
            Match m = Regex.Match(bat, @"level:\s*(\d+)");
            if (m.Success) lvl = m.Groups[1].Value;
            string wm = RunAdbCollect("-s " + q + " shell wm size");
            string res = "";
            Match mm = Regex.Match(wm, @"(\d+x\d+)");
            if (mm.Success) res = mm.Groups[1].Value;

            Dispatcher.BeginInvoke(new Action(delegate
            {
                if (GetSelectedSerial() != serial) return;
                _lastAndroid = ver.StartsWith("ERROR:") ? "" : ver;
                _lastResolution = res;
                _lastBatteryLvl = lvl;
                _lastBatteryText = string.IsNullOrEmpty(lvl) ? "" : lvl + "%";
                UpdateSpecsGrid(GetSelectedDevice());
            }));
        });
    }

    // ---------- Wi-Fi ADB ----------
    void ConnectWifi()
    {
        string ip = _ipBox.Text.Trim();
        string port = _portBox.Text.Trim();
        if (string.IsNullOrEmpty(ip)) { AppendLog("Enter the phone IP address first."); return; }
        if (string.IsNullOrEmpty(port)) port = "5555";
        if (!Regex.IsMatch(ip, @"^[A-Za-z0-9.\-]+$") || !Regex.IsMatch(port, @"^\d{1,5}$"))
        {
            AppendLog("ERROR: Invalid IP address or port.");
            return;
        }
        string target = ip + ":" + port;
        AppendLog("Connecting to " + target + " ...");
        ThreadPool.QueueUserWorkItem(delegate
        {
            string outp = RunAdbCollect("connect " + target);
            AppendLog(outp.Trim());
            Thread.Sleep(400);
            Dispatcher.BeginInvoke(new Action(delegate { RefreshDevicesAsync(); }));
        });
    }

    void DisconnectWifi()
    {
        string serial = GetSelectedSerial();
        AppendLog("Disconnecting...");
        ThreadPool.QueueUserWorkItem(delegate
        {
            string outp = string.IsNullOrEmpty(serial) ? RunAdbCollect("disconnect") : RunAdbCollect("disconnect " + QuoteArg(serial));
            AppendLog(outp.Trim());
            Thread.Sleep(400);
            Dispatcher.BeginInvoke(new Action(delegate { RefreshDevicesAsync(); }));
        });
    }

    void ConvertToWifi()
    {
        string serial = GetSelectedSerial();
        if (string.IsNullOrEmpty(serial) || serial.IndexOf(':') >= 0)
        {
            AppendLog("Select a USB device first, then click Switch USB to Wi-Fi.");
            return;
        }
        AppendLog("Switching " + serial + " to TCP/IP mode...");
        ThreadPool.QueueUserWorkItem(delegate
        {
            string q = QuoteArg(serial);
            string o1 = RunAdbCollect("-s " + q + " tcpip 5555");
            AppendLog(o1.Trim());
            Thread.Sleep(1200);
            string ipOut = RunAdbCollect("-s " + q + " shell ip -f inet addr show wlan0");
            Match m = Regex.Match(ipOut, @"inet\s+(\d+\.\d+\.\d+\.\d+)");
            if (!m.Success) { AppendLog("Could not detect phone Wi-Fi IP — make sure Wi-Fi is enabled."); return; }
            string ip = m.Groups[1].Value;
            string o2 = RunAdbCollect("connect " + ip + ":5555");
            AppendLog(o2.Trim());
            Dispatcher.BeginInvoke(new Action(delegate
            {
                _ipBox.Text = ip;
                _portBox.Text = "5555";
                RefreshDevicesAsync();
            }));
        });
    }

    // ---------- Build scrcpy command ----------
    string QuoteArg(string a)
    {
        if (string.IsNullOrEmpty(a)) return "\"\"";
        if (a.IndexOf(' ') >= 0 || a.IndexOf('"') >= 0)
            return "\"" + a.Replace("\"", "\\\"") + "\"";
        return a;
    }

    List<string> BuildArgsList()
    {
        List<string> args = new List<string>();
        string serial = GetSelectedSerial();
        if (!string.IsNullOrEmpty(serial)) { args.Add("-s"); args.Add(serial); }

        if (!string.IsNullOrEmpty(_s.size) && _s.size != "0") args.Add("--max-size=" + _s.size);
        args.Add("--video-bit-rate=" + _s.bitrate + "M");
        if (!string.IsNullOrEmpty(_s.fps) && _s.fps != "0") args.Add("--max-fps=" + _s.fps);

        if (!_s.audioOn) args.Add("--no-audio");
        else if (!string.IsNullOrEmpty(_s.audioSrc) && _s.audioSrc != "output") args.Add("--audio-source=" + _s.audioSrc);

        if (!string.IsNullOrEmpty(_s.orient)) args.Add("--capture-orientation=" + _s.orient);
        if (!string.IsNullOrEmpty(_s.codec)) args.Add("--video-codec=" + _s.codec);

        if (_s.onTop) args.Add("--always-on-top");
        if (_s.fullscreen) args.Add("--fullscreen");
        if (_s.borderless) args.Add("--window-borderless");
        if (_s.stayAwake) args.Add("--stay-awake");
        if (_s.touches) args.Add("--show-touches");
        if (_s.fpsCounter) args.Add("--print-fps");
        if (_s.screensaver) args.Add("--disable-screensaver");
        if (!_s.clipboard) args.Add("--no-clipboard-autosync");
        if (_s.powerOff) args.Add("--power-off-on-close");
        if (_s.screenOff) args.Add("--turn-screen-off");

        if (!string.IsNullOrEmpty(_s.control)) args.Add(_s.control);

        string startApp = (_s.startApp ?? "").Trim();
        if (!string.IsNullOrEmpty(startApp)) args.Add("--start-app=" + startApp);

        if (_s.record)
        {
            string dir = (_s.recordDir ?? "").Trim();
            if (!string.IsNullOrEmpty(dir))
            {
                string fmt = string.IsNullOrEmpty(_s.recordFmt) ? "mp4" : _s.recordFmt;
                string fname = "scr_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + "." + fmt;
                args.Add("--record=" + Path.Combine(dir, fname));
                if (fmt != "mp4") args.Add("--record-format=" + fmt);
            }
        }
        return args;
    }

    string BuildCommandString()
    {
        List<string> args = BuildArgsList();
        StringBuilder sb = new StringBuilder("scrcpy");
        foreach (string a in args) { sb.Append(' '); sb.Append(QuoteArg(a)); }
        return sb.ToString();
    }

    void UpdatePreview()
    {
        UpdateSummary();
        if (_previewBox != null) _previewBox.Text = BuildCommandString();
    }

    void UpdateStartEnabled()
    {
        if (_btnStart != null) _btnStart.IsEnabled = _scrcpyFound && !_running && !string.IsNullOrEmpty(GetSelectedSerial());
        if (_btnStop != null) _btnStop.IsEnabled = _running;
    }

    string ElapsedText()
    {
        return (DateTime.Now - _startTime).ToString(@"hh\:mm\:ss");
    }

    // ---------- Start / Stop ----------
    void StartMirroring()
    {
        if (_running) return;
        if (!_scrcpyFound) { AppendLog("ERROR: scrcpy.exe not found on this machine."); return; }
        string serial = GetSelectedSerial();
        if (string.IsNullOrEmpty(serial))
        {
            AppendLog("No device selected — connect your phone and click Refresh.");
            SetStatus("No device connected", "err");
            return;
        }
        if (_s.record)
        {
            string dir = (_s.recordDir ?? "").Trim();
            if (!string.IsNullOrEmpty(dir)) { try { Directory.CreateDirectory(dir); } catch { } }
        }
        SaveSettings();

        List<string> args = BuildArgsList();
        StringBuilder argStr = new StringBuilder();
        foreach (string a in args) { if (argStr.Length > 0) argStr.Append(' '); argStr.Append(QuoteArg(a)); }

        AppendLog("Starting: scrcpy " + argStr.ToString());
        try
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = _scrcpyPath;
            psi.Arguments = argStr.ToString();
            psi.WorkingDirectory = Path.GetDirectoryName(_scrcpyPath);
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.EnvironmentVariables["ADB"] = _adbPath;
            psi.EnvironmentVariables["ANDROID_SERIAL"] = serial;

            _proc = Process.Start(psi);
            _proc.EnableRaisingEvents = true;
            _proc.OutputDataReceived += delegate(object s, DataReceivedEventArgs ev) { if (ev.Data != null) AppendLog(ev.Data); };
            _proc.ErrorDataReceived += delegate(object s, DataReceivedEventArgs ev) { if (ev.Data != null) AppendLog(ev.Data); };
            _proc.BeginOutputReadLine();
            _proc.BeginErrorReadLine();
            _proc.Exited += OnScrcpyExited;

            _running = true;
            _startTime = DateTime.Now;
            _pulseHigh = false;
            _elapsedTimer.Start();
            _pulseTimer.Start();
            ApplyRunningVisual();
        }
        catch (Exception ex)
        {
            AppendLog("ERROR starting scrcpy: " + ex.Message);
            SetStatus("Failed to start", "err");
        }
        UpdateStartEnabled();
        UpdateTrayMenu();
    }

    void OnScrcpyExited(object sender, EventArgs e)
    {
        Process exited = sender as Process;
        int code = -1;
        try { if (exited != null) code = exited.ExitCode; } catch { }
        string hint = "";
        if (code == 1) hint = " (start failed — try lowering resolution or bitrate)";
        else if (code == 2) hint = " (device disconnected — check USB or Wi-Fi)";
        AppendLog("scrcpy exited with code " + code + hint);

        Dispatcher.BeginInvoke(new Action(delegate
        {
            if (exited != null && _proc != null && !object.ReferenceEquals(_proc, exited)) return;
            _running = false;
            _elapsedTimer.Stop();
            _pulseTimer.Stop();
            if (_statusDot != null) _statusDot.Opacity = 1.0;
            try { if (_proc != null) _proc.Dispose(); } catch { }
            _proc = null;
            ApplyRunningVisual();
            UpdateStartEnabled();
            UpdateTrayMenu();
        }));
    }

    void StopMirroring()
    {
        if (_proc != null)
        {
            AppendLog("Stopping scrcpy...");
            try { if (!_proc.HasExited) _proc.Kill(); } catch { }
        }
    }

    void ApplyRunningVisual()
    {
        if (_running)
        {
            if (_startHost != null) _startHost.Visibility = Visibility.Collapsed;
            if (_btnStop != null) { _btnStop.Visibility = Visibility.Visible; _btnStop.IsEnabled = true; }
            SetStatus("Mirroring", "run");
            if (_runIndicator != null) _runIndicator.Text = "Mirroring active";
            if (_specStatus != null) { _specStatus.Text = ElapsedText(); _specStatus.Foreground = _theme.Success; }
        }
        else
        {
            if (_startHost != null) _startHost.Visibility = Visibility.Visible;
            if (_btnStop != null) { _btnStop.Visibility = Visibility.Collapsed; _btnStop.IsEnabled = false; }
            if (_runIndicator != null) _runIndicator.Text = "";
            if (_specStatus != null) { _specStatus.Text = "Stopped"; _specStatus.Foreground = _theme.Text3; }
            DeviceInfo d = GetSelectedDevice();
            if (_scrcpyFound && d != null) SetStatus((d.IsWifi ? "Wi-Fi · " : "USB · ") + d.Model, "ok");
            else if (!_scrcpyFound) SetStatus("scrcpy not found", "warn");
            else SetStatus("No device connected", "err");
        }
    }

    void OnElapsedTick(object sender, EventArgs e)
    {
        if (!_running) return;
        DeviceInfo d = GetSelectedDevice();
        string el = ElapsedText();
        if (_statusText != null) _statusText.Text = "Mirroring · " + el + (d != null ? " · " + d.Model : "");
        if (_specStatus != null) _specStatus.Text = el;
    }

    void SetStatus(string text, string kind)
    {
        _statusKind = kind;
        if (_statusText != null) _statusText.Text = text;
        ApplyStatusDotColor();
    }

    void ApplyStatusDotColor()
    {
        if (_statusDot == null) return;
        if (_statusKind == "ok" || _statusKind == "run") _statusDot.Fill = _theme.Success;
        else if (_statusKind == "err") _statusDot.Fill = _theme.Error;
        else if (_statusKind == "warn") _statusDot.Fill = _theme.Warning;
        else _statusDot.Fill = _theme.Text3;
    }

    // ---------- Log ----------
    void AppendLog(string line)
    {
        if (string.IsNullOrEmpty(line)) return;
        if (!Dispatcher.CheckAccess())
        {
            Dispatcher.BeginInvoke(new Action(delegate { AppendLog(line); }));
            return;
        }
        SolidColorBrush br = _theme.LogDef;
        if (Regex.IsMatch(line, "ERROR|error|failed|Exception|FAIL")) br = _theme.LogErr;
        else if (Regex.IsMatch(line, "WARN|warning")) br = _theme.LogWarn;
        else if (Regex.IsMatch(line, "^Starting:|INFO|server:|SDL|codec|Renderer|Texture")) br = _theme.LogInfo;
        else if (Regex.IsMatch(line, "^Saved|^Sent|^Pulled|^Copied|^Applied")) br = _theme.LogOk;

        Paragraph p = new Paragraph { Margin = new Thickness(0, 1, 0, 1) };
        Run ts = new Run("[" + DateTime.Now.ToString("HH:mm:ss") + "] ") { Foreground = _theme.Text3 };
        Run r = new Run(line) { Foreground = br };
        p.Inlines.Add(ts);
        p.Inlines.Add(r);
        _log.Document.Blocks.Add(p);
        while (_log.Document.Blocks.Count > 400) _log.Document.Blocks.Remove(_log.Document.Blocks.FirstBlock);
        _log.ScrollToEnd();
    }

    // ---------- Quick Actions ----------
    void QuickScreenshot()
    {
        string serial = GetSelectedSerial();
        if (string.IsNullOrEmpty(serial)) { AppendLog("Select a device first."); return; }
        AppendLog("Capturing screenshot...");
        ThreadPool.QueueUserWorkItem(delegate
        {
            try
            {
                string dir = string.IsNullOrEmpty(_s.screenshotDir)
                    ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "aecast")
                    : _s.screenshotDir.Trim();
                Directory.CreateDirectory(dir);
                string file = Path.Combine(dir, "shot_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png");
                int timeoutMs = Math.Max(5, _s.screenshotTimeoutSec) * 1000;
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = _adbPath;
                psi.Arguments = "-s " + QuoteArg(serial) + " exec-out screencap -p";
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                using (Process p = Process.Start(psi))
                {
                    if (p == null) throw new InvalidOperationException("Failed to start adb.");
                    using (Timer killer = new Timer(delegate { try { if (!p.HasExited) p.Kill(); } catch { } }, null, timeoutMs, Timeout.Infinite))
                    using (FileStream fs = new FileStream(file, FileMode.Create, FileAccess.Write))
                    {
                        p.StandardOutput.BaseStream.CopyTo(fs);
                    }
                    p.WaitForExit(1000);
                }
                if (!File.Exists(file) || new FileInfo(file).Length < 100)
                {
                    try { File.Delete(file); } catch { }
                    AppendLog("ERROR: Screenshot failed — make sure the phone is connected and unlocked.");
                }
                else AppendLog("Saved screenshot: " + file);
            }
            catch (Exception ex) { AppendLog("ERROR: Screenshot failed: " + ex.Message); }
        });
    }

    void QuickPush()
    {
        string serial = GetSelectedSerial();
        if (string.IsNullOrEmpty(serial)) { AppendLog("Select a device first."); return; }
        Forms.OpenFileDialog dlg = new Forms.OpenFileDialog();
        dlg.Multiselect = true;
        dlg.Title = "Select files to push to phone (/sdcard/Download/)";
        if (dlg.ShowDialog() != Forms.DialogResult.OK) return;
        string[] files = dlg.FileNames;
        ThreadPool.QueueUserWorkItem(delegate
        {
            string q = QuoteArg(serial);
            foreach (string f in files)
            {
                string name = Path.GetFileName(f);
                AppendLog("Pushing: " + name);
                string outp = RunAdbCollect("-s " + q + " push " + QuoteArg(f) + " /sdcard/Download/");
                AppendLog(outp.Trim());
                RunAdbCollect("-s " + q + " shell am broadcast -a android.intent.action.MEDIA_SCANNER_SCAN_FILE -d " + QuoteArg("file:///sdcard/Download/" + name));
            }
            AppendLog("Sent files to /sdcard/Download/ on phone.");
        });
    }

    void QuickPull()
    {
        string serial = GetSelectedSerial();
        if (string.IsNullOrEmpty(serial)) { AppendLog("Select a device first."); return; }
        PullWindow pw = new PullWindow(this, _theme);
        if (pw.ShowDialog() != true) return;
        string remote = pw.RemotePath;
        string dest = pw.DestDir;
        ThreadPool.QueueUserWorkItem(delegate
        {
            AppendLog("Pulling: " + remote);
            string outp = RunAdbCollect("-s " + QuoteArg(serial) + " pull " + QuoteArg(remote) + " " + QuoteArg(dest));
            AppendLog(outp.Trim());
            AppendLog("Pulled to: " + dest);
        });
    }

    public string PickFolder(string title, string initial)
    {
        Forms.FolderBrowserDialog dlg = new Forms.FolderBrowserDialog { Description = title };
        if (!string.IsNullOrEmpty(initial) && Directory.Exists(initial)) dlg.SelectedPath = initial;
        return dlg.ShowDialog() == Forms.DialogResult.OK ? dlg.SelectedPath : "";
    }

    void BrowseRecordFolder()
    {
        string picked = PickFolder("Select recordings output folder", _recordDirBox.Text);
        if (!string.IsNullOrEmpty(picked)) _recordDirBox.Text = picked;
    }

    void OpenRecordings()
    {
        string dir = _recordDirBox.Text.Trim();
        if (string.IsNullOrEmpty(dir)) dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "aecast");
        try
        {
            Directory.CreateDirectory(dir);
            Process.Start("explorer.exe", "\"" + dir + "\"");
        }
        catch (Exception ex) { AppendLog("ERROR: " + ex.Message); }
    }

    void CopyCommand()
    {
        try { Clipboard.SetText(BuildCommandString()); AppendLog("Copied scrcpy command to clipboard."); }
        catch { }
    }

    // ---------- Startup ----------
    void OnLoaded(object sender, RoutedEventArgs e)
    {
        RefreshControls(false);
        UpdatePreview();
        if (!_scrcpyFound) SetStatus("scrcpy not found", "warn");
        AppendLog("Ready. scrcpy: " + (_scrcpyFound ? _scrcpyPath : "NOT FOUND"));
        RefreshDevicesAsync();
        _refreshTimer.Start();
        StartEntrance();
        if (_quitAfterSec > 0)
        {
            _quitTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(_quitAfterSec) };
            _quitTimer.Tick += delegate { _quitTimer.Stop(); ExitApp(); };
            _quitTimer.Start();
        }
    }

    void StartEntrance()
    {
        for (int i = 0; i < _entranceCards.Count; i++)
        {
            Border card = _entranceCards[i];
            if (card == null) continue;
            TranslateTransform tt = new TranslateTransform { Y = 12 };
            card.RenderTransform = tt;
            card.Opacity = 0;
            TimeSpan delay = TimeSpan.FromMilliseconds(40 + i * 50);
            CubicEase ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            card.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(1.0, TimeSpan.FromMilliseconds(320)) { BeginTime = delay, EasingFunction = ease });
            tt.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0.0, TimeSpan.FromMilliseconds(380)) { BeginTime = delay, EasingFunction = ease });
        }
    }
}

// Pull file dialog (Glacial Frost)
public class PullWindow : Window
{
    public string RemotePath = "";
    public string DestDir = "";
    private readonly TextBox _remoteBox;
    private readonly TextBlock _destLabel;
    private readonly MainWindow _ownerWin;

    public PullWindow(MainWindow ownerWin, GlacialTheme theme)
    {
        _ownerWin = ownerWin;
        Title = "Pull File from Phone";
        Width = 490;
        SizeToContent = SizeToContent.Height;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Owner = ownerWin;
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        FlowDirection = FlowDirection.LeftToRight;
        FontFamily = new FontFamily("Segoe UI");
        ResizeMode = ResizeMode.NoResize;
        KeyDown += delegate(object s, KeyEventArgs e) { if (e.Key == Key.Escape) { DialogResult = false; Close(); } };

        Border shell = new Border();
        shell.Background = theme.ModalBg;
        shell.BorderBrush = theme.TileBorder;
        shell.BorderThickness = new Thickness(1);
        shell.CornerRadius = new CornerRadius(18);
        shell.Padding = new Thickness(24);
        shell.Effect = new DropShadowEffect { BlurRadius = 22, ShadowDepth = 6, Opacity = 0.35, Color = Colors.Black };

        StackPanel body = new StackPanel();
        body.Children.Add(new TextBlock { Text = "Pull File from Phone", FontSize = 16.5, FontWeight = FontWeights.Bold, Foreground = theme.Text, Margin = new Thickness(0, 0, 0, 14) });
        body.Children.Add(new TextBlock { Text = "Remote path on phone:", FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = theme.Text2, Margin = new Thickness(0, 0, 0, 6) });

        _remoteBox = new TextBox();
        _remoteBox.Text = "/sdcard/Download/";
        _remoteBox.Height = 38;
        _remoteBox.FontFamily = new FontFamily("Consolas");
        _remoteBox.VerticalContentAlignment = VerticalAlignment.Center;
        _remoteBox.Style = (Style)ownerWin.Resources["TxMono"];
        body.Children.Add(_remoteBox);

        body.Children.Add(new TextBlock { Text = "Local destination folder:", FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = theme.Text2, Margin = new Thickness(0, 14, 0, 6) });

        Grid destRow = new Grid();
        destRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        destRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        _destLabel = new TextBlock { Text = "Not selected yet — choose a folder", FontSize = 12.5, Foreground = theme.Text3, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
        Grid.SetColumn(_destLabel, 0);
        destRow.Children.Add(_destLabel);
        Button pickBtn = new Button { Content = "Browse", Height = 36, Margin = new Thickness(8, 0, 0, 0) };
        pickBtn.Style = (Style)ownerWin.Resources["BtnBase"];
        pickBtn.Click += delegate
        {
            string picked = _ownerWin.PickFolder("Select destination folder on PC", DestDir);
            if (!string.IsNullOrEmpty(picked))
            {
                DestDir = picked;
                _destLabel.Text = picked;
                _destLabel.Foreground = theme.Text;
            }
        };
        Grid.SetColumn(pickBtn, 1);
        destRow.Children.Add(pickBtn);
        body.Children.Add(destRow);

        StackPanel btns = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 20, 0, 0) };
        Button cancelBtn = new Button { Content = "Cancel", Height = 38, MinWidth = 96 };
        cancelBtn.Style = (Style)ownerWin.Resources["BtnBase"];
        cancelBtn.Click += delegate { DialogResult = false; Close(); };
        btns.Children.Add(cancelBtn);

        Button okBtn = new Button { Content = "Pull File", Height = 38, MinWidth = 112, Margin = new Thickness(10, 0, 0, 0) };
        okBtn.Style = (Style)ownerWin.Resources["BtnPrimary"];
        okBtn.Click += delegate
        {
            RemotePath = _remoteBox.Text.Trim();
            if (string.IsNullOrEmpty(RemotePath)) return;
            if (string.IsNullOrEmpty(DestDir))
            {
                string picked = _ownerWin.PickFolder("Select destination folder on PC", "");
                if (string.IsNullOrEmpty(picked)) return;
                DestDir = picked;
            }
            DialogResult = true;
            Close();
        };
        btns.Children.Add(okBtn);
        body.Children.Add(btns);

        shell.Child = body;
        Content = shell;
    }
}

public static class Program
{
    static void WriteCrashLog(Exception ex)
    {
        try
        {
            string dir = MainWindow.ConfigDir();
            Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, "crash.log");
            File.AppendAllText(path, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + Environment.NewLine + ex.ToString() + Environment.NewLine + "----" + Environment.NewLine, Encoding.UTF8);
        }
        catch { }
    }

    [DllImport("user32.dll")]
    static extern bool ShowWindow(IntPtr h, int nCmd);
    [DllImport("user32.dll")]
    static extern bool SetForegroundWindow(IntPtr h);

    [STAThread]
    public static void Main(string[] args)
    {
        bool createdNew;
        Mutex mutex = new Mutex(true, "ScrcpyMirror_SingleInstance_v2", out createdNew);
        if (!createdNew)
        {
            string procName = Process.GetCurrentProcess().ProcessName;
            int myId = Process.GetCurrentProcess().Id;
            foreach (Process p in Process.GetProcessesByName(procName))
            {
                try
                {
                    if (p.Id != myId && p.MainWindowHandle != IntPtr.Zero)
                    {
                        ShowWindow(p.MainWindowHandle, 9);
                        SetForegroundWindow(p.MainWindowHandle);
                        break;
                    }
                }
                catch { }
            }
            mutex.Close();
            return;
        }

        try
        {
            Application app = new Application();
            app.DispatcherUnhandledException += delegate(object s, DispatcherUnhandledExceptionEventArgs e)
            {
                WriteCrashLog(e.Exception);
                e.Handled = true;
            };
            MainWindow win = new MainWindow(args);
            app.Run(win);
        }
        catch (Exception ex)
        {
            WriteCrashLog(ex);
        }
        finally
        {
            try { mutex.ReleaseMutex(); } catch { }
            try { mutex.Close(); } catch { }
        }
    }
}