using System.Text.Json;

static class FileConfig
{
    private static string Serialize(List<Hero> heroes) => JsonSerializer.Serialize(heroes, new JsonSerializerOptions { WriteIndented = true });

    private static List<Hero>? Deserialize(string heroesInfo)
    {
        if (string.IsNullOrWhiteSpace(heroesInfo))
        {
            return null;
        }
        else
        {
            return JsonSerializer.Deserialize<List<Hero>>(heroesInfo);
        }
    }

    private static void Save(string filePath, string json)
    {
        File.WriteAllText(filePath, json);
    }

    private static string Load(string filePath) => File.ReadAllText(filePath);

    public static void SaveHeroes(string filePath, List<Hero> heroes)
    {
        Save(filePath, Serialize(heroes));
    }

    public static List<Hero>? LoadHeroes(string filePath) => Deserialize(Load(filePath));
}
