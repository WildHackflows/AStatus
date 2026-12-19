using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AStatus.Models;
using AStatus.Services;

namespace AStatus;

/// <summary>
/// 设置窗口。每个控件事件只做一件事：把新值通过 <see cref="SettingsService.Update"/> 写入。
/// 加载期间用 <c>_loading</c> 抑制事件回写，避免控件初始化触发保存。
/// </summary>
public partial class SettingsWindow : Window
{
    private bool _loading = true;

    public SettingsWindow()
    {
        InitializeComponent();
        PointerPressed += OnTitleBarPressed;
        Opened += (_, _) =>
        {
            LoadValues();
            _loading = false;
        };
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    // ---------------- 标题栏 ----------------

    private void OnTitleBarPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        if (e.Source is Control source && source.FindAncestorOfType<Button>() is not null) return;
        if (e.Source is Control c && c.FindAncestorOfType<ListBox>() is not null) return;
        if (e.GetPosition(this).Y > 52) return;

        if (e.ClickCount == 2)
        {
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
            return;
        }
        BeginMoveDrag(e);
    }

    // ---------------- 初始化 ----------------

    private void LoadValues()
    {
        var s = SettingsService.Settings;

        SetIndex("ThemeBox", s.ThemeMode switch
        {
            ThemeMode.Light => 1,
            ThemeMode.System => 2,
            _ => 0
        });
        SetIndex("DockBox", s.DockMode switch
        {
            DockMode.Bottom => 1,
            DockMode.Free => 2,
            _ => 0
        });

        SetValue("OpacitySlider", s.BackgroundOpacity);
        SetValue("RadiusSlider", s.CornerRadius);
        SetValue("WidthSlider", s.Width);
        SetValue("MarginSlider", s.EdgeMargin);
        SetValue("PollSlider", s.PollIntervalMs);

        SetChecked("HoverToggle", s.HoverTransparency);
        SetChecked("BreathToggle", s.BreathingDot);
        SetChecked("TimeToggle", s.ShowTime);
        SetChecked("AutoStartToggle", s.AutoStart);

        UpdateLabels();
        if (this.FindControl<TextBlock>("VersionText") is { } version) version.Text = "版本 2.2.0 · Fluent 2 · .NET 8 + Avalonia 11";
    }

    private void SetIndex(string name, int index)
    {
        if (this.FindControl<ComboBox>(name) is { } box) box.SelectedIndex = index;
    }

    private void SetValue(string name, double value)
    {
        if (this.FindControl<Slider>(name) is { } slider) slider.Value = value;
    }

    private void SetChecked(string name, bool value)
    {
        if (this.FindControl<ToggleSwitch>(name) is { } toggle) toggle.IsChecked = value;
    }

    private void UpdateLabels()
    {
        Label("OpacityLabel", $"{Value("OpacitySlider"):P0}");
        Label("RadiusLabel", $"{Value("RadiusSlider"):0} px");
        Label("WidthLabel", $"{Value("WidthSlider"):0} px");
        Label("MarginLabel", $"{Value("MarginSlider"):0} px");
        Label("PollLabel", $"{Value("PollSlider"):0} ms");
    }

    private double Value(string name) => this.FindControl<Slider>(name)?.Value ?? 0;

    private void Label(string name, string text)
    {
        if (this.FindControl<TextBlock>(name) is { } block) block.Text = text;
    }

    // ---------------- 导航 ----------------

    private void OnNavChanged(object? sender, SelectionChangedEventArgs e)
    {
        // XAML 初始化 SelectedIndex 时控件尚未进入名称作用域，此时忽略
        if (_loading) return;
        if (this.FindControl<ListBox>("Nav")?.SelectedItem is not ListBoxItem item || item.Tag is not string tag) return;

        ShowPage("PageAppearance", tag == "Appearance");
        ShowPage("PagePosition", tag == "Position");
        ShowPage("PageBehavior", tag == "Behavior");
        ShowPage("PageStatus", tag == "Status");
        ShowPage("PageAbout", tag == "About");
    }

    private void ShowPage(string name, bool show)
    {
        if (this.FindControl<StackPanel>(name) is not { } page) return;
        if (show && page.IsVisible) return;
        page.IsVisible = show;
        page.Classes.Set("visible", false);
        if (show)
            Dispatcher.UIThread.Post(() => page.Classes.Set("visible", true), DispatcherPriority.Loaded);
    }

    // ---------------- 外观 ----------------

    private void OnThemeChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_loading) return;
        var theme = this.FindControl<ComboBox>("ThemeBox")?.SelectedIndex switch
        {
            1 => ThemeMode.Light,
            2 => ThemeMode.System,
            _ => ThemeMode.Dark
        };
        SettingsService.Update(s => s.ThemeMode = theme);
        App.ApplyTheme(theme);
    }

    private void OnOpacityChanged(object? sender, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e)
    {
        if (_loading) return;
        SettingsService.Update(s => s.BackgroundOpacity = Value("OpacitySlider"));
        UpdateLabels();
    }

    private void OnRadiusChanged(object? sender, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e)
    {
        if (_loading) return;
        SettingsService.Update(s => s.CornerRadius = Value("RadiusSlider"));
        UpdateLabels();
    }

    // ---------------- 位置 ----------------

    private void OnDockChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_loading) return;
        var dock = this.FindControl<ComboBox>("DockBox")?.SelectedIndex switch
        {
            1 => DockMode.Bottom,
            2 => DockMode.Free,
            _ => DockMode.Top
        };
        SettingsService.Update(s => s.DockMode = dock);
    }

    private void OnWidthChanged(object? sender, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e)
    {
        if (_loading) return;
        SettingsService.Update(s => s.Width = Value("WidthSlider"));
        UpdateLabels();
    }

    private void OnMarginChanged(object? sender, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e)
    {
        if (_loading) return;
        SettingsService.Update(s => s.EdgeMargin = Value("MarginSlider"));
        UpdateLabels();
    }

    // ---------------- 行为 ----------------

    private void OnAutoStartToggled(object? sender, RoutedEventArgs e)
    {
        if (_loading) return;
        var enabled = this.FindControl<ToggleSwitch>("AutoStartToggle")?.IsChecked == true;
        SettingsService.Update(s => s.AutoStart = enabled);
        AutoStartService.Set(enabled);
    }

    private void OnHoverToggled(object? sender, RoutedEventArgs e)
    {
        if (_loading) return;
        SettingsService.Update(s => s.HoverTransparency = this.FindControl<ToggleSwitch>("HoverToggle")?.IsChecked == true);
    }

    private void OnBreathToggled(object? sender, RoutedEventArgs e)
    {
        if (_loading) return;
        SettingsService.Update(s => s.BreathingDot = this.FindControl<ToggleSwitch>("BreathToggle")?.IsChecked == true);
    }

    private void OnTimeToggled(object? sender, RoutedEventArgs e)
    {
        if (_loading) return;
        SettingsService.Update(s => s.ShowTime = this.FindControl<ToggleSwitch>("TimeToggle")?.IsChecked == true);
    }

    // ---------------- 状态 ----------------

    private void OnPollChanged(object? sender, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e)
    {
        if (_loading) return;
        SettingsService.Update(s => s.PollIntervalMs = (int)Value("PollSlider"));
        UpdateLabels();
    }

    // ---------------- 关于 ----------------

    private void OnOpenConfigClick(object? sender, RoutedEventArgs e)
    {
        Directory.CreateDirectory(SettingsService.DirectoryPath);
        try
        {
            Process.Start(new ProcessStartInfo("explorer.exe", $"\"{SettingsService.DirectoryPath}\"") { UseShellExecute = true });
        }
        catch
        {
            // 资源管理器启动失败时忽略
        }
    }

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        SettingsService.Reset();
        App.ApplyTheme(SettingsService.Settings.ThemeMode);
        _loading = true;
        LoadValues();
        _loading = false;
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e) => Close();
}
