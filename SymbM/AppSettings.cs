using System.Text.Json;

namespace SymbM;

internal sealed class AppSettings
{
    public int WindowLeft { get; set; } = 80;
    public int WindowTop { get; set; } = 60;
    public int WindowWidth { get; set; } = 1200;
    public int WindowHeight { get; set; } = 760;
    public int SplitterDistance { get; set; } = 600;
    public int TreeDistance { get; set; } = 220;
    public bool ShowLog { get; set; }
    public bool ShowTarget { get; set; } = true;
    public bool MenuVisible { get; set; } = true;

    private static string SettingsPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "SymbM",
        "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(SettingsPath)) ?? new AppSettings();
        }
        catch
        {
            // 配置损坏时回退到默认值
        }
        return new AppSettings();
    }

    public void Save()
    {
        try
        {
            string directory = Path.GetDirectoryName(SettingsPath)!;
            Directory.CreateDirectory(directory);
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch
        {
            // 配置保存失败不影响主程序
        }
    }
}
