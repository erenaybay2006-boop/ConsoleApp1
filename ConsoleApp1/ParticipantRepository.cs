using System.Text;
using System.Text.Json;

namespace ConsoleApp1;

internal sealed class ParticipantRepository
{
    public string[] GetFolderNames(string storageRootPath)
    {
        return Directory.GetDirectories(storageRootPath)
            .Where(path => File.Exists(Path.Combine(path, "katilimcilar.json")))
            .Select(Path.GetFileName)
            .OfType<string>()
            .OrderBy(name => name, StringComparer.CurrentCultureIgnoreCase)
            .ToArray();
    }

    public bool HasParticipantFolders(string storageRootPath)
    {
        return Directory.GetDirectories(storageRootPath)
            .Any(path => File.Exists(Path.Combine(path, "katilimcilar.json")));
    }

    public void CreateFolder(string storageRootPath, string folderName)
    {
        var folderPath = Path.Combine(storageRootPath, folderName);
        Directory.CreateDirectory(folderPath);
        var dataPath = Path.Combine(folderPath, "katilimcilar.json");
        if (!File.Exists(dataPath))
            File.WriteAllText(dataPath, "[]", new UTF8Encoding(false));
    }

    public List<Participant> LoadFolder(string folderPath)
    {
        var dataPath = Path.Combine(folderPath, "katilimcilar.json");
        return JsonSerializer.Deserialize<List<Participant>>(File.ReadAllText(dataPath)) ?? new List<Participant>();
    }

    public void SaveFolder(string folderPath, List<Participant> participants)
    {
        var dataPath = Path.Combine(folderPath, "katilimcilar.json");
        var temporaryPath = dataPath + ".tmp";
        File.WriteAllText(temporaryPath, JsonSerializer.Serialize(participants), new UTF8Encoding(false));
        if (File.Exists(dataPath))
            File.Replace(temporaryPath, dataPath, null);
        else
            File.Move(temporaryPath, dataPath);
    }
}
