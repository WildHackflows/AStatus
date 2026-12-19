using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AStatus.Models;
using AStatus.Services;
using AStatus.ViewModels;
using Ellipse = Avalonia.Controls.Shapes.Ellipse;

namespace AStatus;

/// <summary>
/// 状态条窗口。职责仅限于：把控件事件接到协调逻辑，把各模块的输出应用到控件。
/// 几何计算在 <see cref="Placement"/>，穿透在 <see cref="HoverPassThrough"/>，轮询在 <see cref="StatusPoller"/>。
/// </summary>
public partial class MainWindow : Window
{
    private readonly StatusViewModel _viewModel;
    private readonly StatusPoller _poller;
    private readonly HoverPassThrough _hover;
    private readonly DispatcherTimer _animationTimer = new() { Interval = TimeSpan.FromMilliseconds(80) };

    private Border? _shell;
    private Panel? _dotHost;
    private Ellipse? _dot;
    private Ellipse? _ring;
    private Ellipse? _pulse;
    private Border? _accentLine;
    private StackPanel? _controls;

    private bool _dragging;
    private PixelPoint _dragStartPointer;
    private PixelPoint _dragStartWindow;
    private int _breathTick;
    private bool _animating;
    private SettingsWindow? _settingsWindow;

    public MainWindow()
    {
        InitializeComponent();
        ResolveControls();

        _hover = new HoverPassThrough(this);
        _viewModel = new StatusViewModel(ToggleDock, Close, OpenSettings, SettingsService.Settings.ShowTime);
        DataContext = _viewModel;
        _poller = new StatusPoller(SettingsService.Settings.PollIntervalMs, ApplySnapshot);

        Opened += OnOpened;
        Closed += (_, _) => _poller.Dispose();
        PointerPressed += OnPointerPressed;
        PointerMoved += OnPointerMoved;
        PointerReleased += OnPointerReleased;
        PointerEntered += (_, _) => RevealControls(true);
        PointerExited += (_, _) => RevealControls(_dragging);
        SettingsService.Changed += OnSettingsChanged;
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    private void ResolveControls()
    {
        _shell = this.FindControl<Border>("Shell");
        _dotHost = this.FindControl<Panel>("StatusDotHost");
        _dot = this.FindControl<Ellipse>("StatusDot");
        _ring = this.FindControl<Ellipse>("StatusRing");
        _pulse = this.FindControl<Ellipse>("StatusPulse");
        _accentLine = this.FindControl<Border>("AccentLine");
        _controls = this.FindControl<StackPanel>("Controls");
    }

    private void OnOpened(object? sender, EventArgs e)
    {
        ApplySettings();
        ApplySnapshot();
        _poller.Start();

        _animationTimer.Tick += (_, _) =>
        {
            AnimateFrame();
            if (_shell is not null)
                _shell.Opacity = _hover.Update(
                    SettingsService.Settings.HoverTransparency && !_dragging,
                    SettingsService.Settings.BackgroundOpacity);
        };
        _animationTimer.Start();
    }

    // ---------------- 状态应用 ----------------

    private void ApplySnapshot()
    {
        var snap = _poller.Snapshot;
        _viewModel.Snapshot = snap;

        var brush = new SolidColorBrush(snap.Color);
        if (_dot is not null)
        {
            _dot.Fill = brush;
            if (_dot.Effect is DropShadowEffect effect) effect.Color = snap.Color;
        }
        if (_ring is not null) _ring.Stroke = brush;
        if (_pulse is not null) _pulse.Stroke = brush;
        if (_accentLine is not null)
        {
            _accentLine.Background = brush;
            _accentLine.IsVisible = snap.Kind != StatusKind.Idle;
        }

        _animating = snap.Kind == StatusKind.Working && SettingsService.Settings.BreathingDot;
        if (!_animating && _dot is not null) _dot.Opacity = 1.0;
        if (!_animating && _pulse is not null) _pulse.Opacity = 0;
    }

    private void AnimateFrame()
    {
        if (!_animating) return;
        _breathTick++;
        if (_dot is not null) _dot.Opacity = PulseAnimation.DotOpacity(_breathTick);
        if (_pulse is not null)
        {
            var d = PulseAnimation.PulseDiameter(_breathTick);
            _pulse.Width = _pulse.Height = d;
            _pulse.Opacity = PulseAnimation.PulseOpacity(_breathTick);
        }
    }

    // ---------------- 设置 ----------------

    private void ApplySettings()
    {
        var s = SettingsService.Settings;
        if (_shell is not null)
        {
            _shell.CornerRadius = new CornerRadius(s.CornerRadius);
            _shell.Opacity = s.BackgroundOpacity;
        }
        var showDot = s.ShowStatusDot;
        if (_dotHost is not null) _dotHost.IsVisible = showDot;
        if (_dot is not null) _dot.IsVisible = showDot;
        if (_ring is not null) _ring.IsVisible = showDot;
        if (_pulse is not null) _pulse.IsVisible = showDot;

        _viewModel.ShowTime = s.ShowTime;
        _poller.IntervalMs = s.PollIntervalMs;
        ApplyDock(s.DockMode);
        ApplySnapshot();
    }

    private void OnSettingsChanged(AppSettings settings) => ApplySettings();

    private void ApplyDock(DockMode dock)
    {
        var screen = CurrentScreen();
        if (screen is null) return;

        var rect = Placement.Resolve(screen.Value, SettingsService.Settings, dock);
        Position = new PixelPoint(rect.X, rect.Y);
        Width = rect.Width / screen.Value.Scaling;
        Height = rect.Height / screen.Value.Scaling;

        _viewModel.DockText = dock switch
        {
            DockMode.Top => "自由位置",
            DockMode.Bottom => "置顶",
            _ => "置底"
        };
    }

    private ScreenInfo? CurrentScreen()
    {
        var screen = Screens.Primary ?? Screens.All.FirstOrDefault();
        return screen is null
            ? null
            : new ScreenInfo(
                new WorkArea(screen.WorkingArea.X, screen.WorkingArea.Y, screen.WorkingArea.Width, screen.WorkingArea.Height),
                screen.Scaling);
    }

    private void ToggleDock()
    {
        var next = SettingsService.Settings.DockMode switch
        {
            DockMode.Top => DockMode.Bottom,
            DockMode.Bottom => DockMode.Free,
            _ => DockMode.Top
        };
        SettingsService.Update(s => s.DockMode = next);
    }

    private void OpenSettings()
    {
        if (_settingsWindow is { IsVisible: true })
        {
            _settingsWindow.Activate();
            return;
        }
        _settingsWindow = new SettingsWindow();
        _settingsWindow.Closed += (_, _) => _settingsWindow = null;
        _settingsWindow.Show();
        _settingsWindow.Activate();
    }

    // ---------------- 拖动 ----------------

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        if (e.Source is Control source && source.FindAncestorOfType<Button>() is not null) return;
        _dragging = true;
        // 用屏幕坐标作为拖动基准：窗口移动不会影响屏幕坐标，位移计算稳定。
        _dragStartPointer = TopLevel.GetTopLevel(this)!.PointToScreen(e.GetPosition(this));
        _dragStartWindow = Position;
        RevealControls(true);
    }

    private void OnPointerMoved(object? sender, PointerEventArgs e)
    {
        if (!_dragging) return;
        var pointer = TopLevel.GetTopLevel(this)!.PointToScreen(e.GetPosition(this));
        Position = new PixelPoint(
            _dragStartWindow.X + (pointer.X - _dragStartPointer.X),
            _dragStartWindow.Y + (pointer.Y - _dragStartPointer.Y));
    }

    private void OnPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (!_dragging) return;
        _dragging = false;
        RevealControls(false);

        var screen = CurrentScreen();
        if (screen is null) return;

        var dock = Placement.SnapDecision(screen.Value, SettingsService.Settings, Position.Y);
        SettingsService.Update(s =>
        {
            s.DockMode = dock;
            if (dock == DockMode.Free)
            {
                s.FreeX = Position.X;
                s.FreeY = Position.Y;
            }
        });
    }


    private void RevealControls(bool visible)
    {
        _controls?.Classes.Set("reveal", visible);
    }
}
