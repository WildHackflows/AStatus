using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using AStatus.Models;
using AStatus.Services;

namespace AStatus;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        ApplyTheme(SettingsService.Settings.ThemeMode);
        if (ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (Program.Args is { Length: > 0 } args && args.Contains("--settings"))
            {
                desktop.ShutdownMode = Avalonia.Controls.ShutdownMode.OnMainWindowClose;
                var settings = new SettingsWindow();
                desktop.MainWindow = settings;
                if (args.Contains("--snapshot"))
                {
                    var path = Path.Combine(AppContext.BaseDirectory, "settings-preview.png");
                    DebugSnapshot.Capture(settings, path);
                }
            }
            else
            {
                var main = new MainWindow();
                desktop.MainWindow = main;
                if (Program.Args is { Length: > 0 } a2 && a2.Contains("--snapshot"))
                {
                    var path = Path.Combine(AppContext.BaseDirectory, "main-preview.png");
                    DebugSnapshot.Capture(main, path, 560, 46);
                }
            }
        }
        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>应用主题。System 模式跟随 Windows 的深浅色设置。</summary>
    public static void ApplyTheme(ThemeMode theme)
    {
        if (Current is null) return;

        var dark = theme switch
        {
            ThemeMode.Light => false,
            ThemeMode.System => IsSystemDark(),
            _ => true
        };

        Current.RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light;

        if (Current.TryGetResource("Theme." + (dark ? "Dark" : "Light"), out var dict)
            && dict is ResourceDictionary rd)
        {
            Current.Resources.MergedDictionaries.Clear();
            Current.Resources.MergedDictionaries.Add(rd);
        }
    }

    private static bool IsSystemDark()
    {
        try
        {
            var value = Microsoft.Win32.Registry.GetValue(
                @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
                "AppsUseLightTheme", 1);
            return value is int i && i == 0;
        }
        catch
        {
            return true;
        }
    }
}
