using System.IO;
using System.Text.Json;

namespace Net10.Avalonia.Grpc.IssueBoard.Services;

public static class LocalSettings
{
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "Net10.Avalonia.Grpc.IssueBoard",
        "settings.json");

    private static Dictionary<string, string> _settings = Load();

    private static Dictionary<string, string> Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                return JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? [];
            }
        }
        catch { }
        return [];
    }

    private static void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(_settings));
        }
        catch { }
    }

    public static string? Get(string key)
    {
        return _settings.TryGetValue(key, out var value) ? value : null;
    }

    public static void Set(string key, string value)
    {
        _settings[key] = value;
        Save();
    }
}
