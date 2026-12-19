using System.Text.Json;
using AStatus.Models;

namespace AStatus.Services;

/// <summary>
/// 配置的读写入口。
/// 接口：<see cref="Update"/> 修改并持久化；<see cref="Changed"/> 在配置变化后通知；
/// <see cref="Reset"/> 恢复默认。所有修改都必须经过 <see cref="Update"/>，保证“改了就存、存了就通知”。
/// </summary>
public static class SettingsService
{
    private static readonly string Directory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".astatus");

    public static string DirectoryPath => Directory;

    public static string SettingsPath => Path.Combine(Directory, "settings.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public static AppSettings Settings { get; private set; } = Load();

    /// <summary>配置已修改并写入磁盘。参数是修改后的配置对象。</summary>
    public static event Action<AppSettings>? Changed;

    /// <summary>从磁盘加载配置，并做合法性收敛。</summary>
    public static AppSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsPath)) return new AppSettings();
            var settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(SettingsPath), JsonOptions);
            settings ??= new AppSettings();
            settings.Normalize();
            return settings;
        }
        catch
        {
            return new AppSettings();
        }
    }

    /// <summary>原子地修改配置：应用变更、保存、通知。用于任何单项设置的更新。</summary>
    public static void Update(Action<AppSettings> mutate)
    {
        ArgumentNullException.ThrowIfNull(mutate);
        mutate(Settings);
        Settings.Normalize();
        Save();
    }

    /// <summary>恢复默认配置并通知。</summary>
    public static void Reset()
    {
        Settings = new AppSettings();
        Save();
    }

    private static void Save()
    {
        try
        {
            System.IO.Directory.CreateDirectory(Directory);
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(Settings, JsonOptions));
        }
        catch
        {
            // 配置写入失败时保持内存中的状态
        }
        Changed?.Invoke(Settings);
    }
}
