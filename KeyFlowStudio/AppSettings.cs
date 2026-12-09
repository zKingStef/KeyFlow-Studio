using System.IO;
using System.Text.Json;

namespace KeyFlowStudio;

public sealed class AppSettings
{
    public string Language { get; set; } = "en";
    public int DelayBetweenMessages { get; set; } = 60;
    public int DelayAfterSheet { get; set; } = 120;
    public bool AutoClick { get; set; } = false;
    public bool Repeat { get; set; } = true;
    public int RepeatCount { get; set; } = 0;
    public int TypingSpeedMs { get; set; } = 300;
    public string StartHotkey { get; set; } = "F6";
    public string StopHotkey { get; set; } = "F7";
    public string SheetName { get; set; } = "Untitled";
    public string SheetContent { get; set; } = string.Empty;
    public int StartDelay { get; set; } = 3;
    public bool AlwaysOnTop { get; set; }
    public bool CompactMode { get; set; }
    public bool StartMinimized { get; set; } = false;
}

internal static class SettingsService
{
    private static readonly string FolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "KeyFlowStudio");
    private static readonly string FilePath = Path.Combine(FolderPath, "settings.json");

    public static AppSettings Load()
    {
        try
        {
            var legacy = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DarkAutoTyper", "settings.json");
            var source = File.Exists(FilePath) ? FilePath : legacy;
            if (!File.Exists(source)) return new AppSettings();
            var json = File.ReadAllText(source);
            return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
        }
        catch
        {
            return new AppSettings();
        }
    }

    public static void Save(AppSettings settings)
    {
        Directory.CreateDirectory(FolderPath);
        var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
        var temp = FilePath + ".tmp";
        File.WriteAllText(temp, json);
        File.Move(temp, FilePath, true);
    }
}
