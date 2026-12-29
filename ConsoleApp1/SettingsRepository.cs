using System.Text;
using System.Text.Json;

namespace ConsoleApp1;

internal sealed class SettingsRepository
{
    private readonly string _settingsFilePath;

    public SettingsRepository(string settingsFilePath)
    {
        _settingsFilePath = settingsFilePath;
    }

    public AppSettings? Load()
    {
        if (!File.Exists(_settingsFilePath))
            return null;

        return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(_settingsFilePath));
    }

    public void Save(AppSettings settings)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_settingsFilePath)!);
        File.WriteAllText(_settingsFilePath, JsonSerializer.Serialize(settings), new UTF8Encoding(false));
    }
}
