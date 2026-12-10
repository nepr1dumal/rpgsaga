using System.Text.Json;
using Serilog;

static class FileConfig
{
    private static string Serialize(List<Hero> heroes)
    {
        string json = JsonSerializer.Serialize(heroes, new JsonSerializerOptions { WriteIndented = true });
        Log.Debug("Успешно сериализовано {HeroCount} героев", heroes.Count);
        return json;
    }

    private static List<Hero>? Deserialize(string heroesInfo)
    {
        if (string.IsNullOrWhiteSpace(heroesInfo))
        {
            Log.Warning("Файл не содержит данных");
            return null;
        }
        else
        {
            Log.Debug("Начата десериализация героев");
            return JsonSerializer.Deserialize<List<Hero>>(heroesInfo);
        }
    }

    private static void Save(string filePath, string json)
    {
        File.WriteAllText(filePath, json);
        Log.Information("Данные сохранены в файл {FilePath}", filePath);
    }

    private static string Load(string filePath)
    {
        string load = File.ReadAllText(filePath);
        Log.Information("Данные загружен из {FilePath}", filePath);
        return load;
    }

    public static void SaveHeroes(string filePath, List<Hero> heroes)
    {
        Save(filePath, Serialize(heroes));
    }

    public static List<Hero>? LoadHeroes(string filePath) => Deserialize(Load(filePath));

    public static void SaveToDirectory(string directory, List<Hero> heroes)
    {
        Directory.CreateDirectory(directory);

        string path = Path.Combine(directory, "heroes.json");

        SaveHeroes(path, heroes);
    }

    public static List<Hero>? LoadFromDirectory(string directory)
    {
        string path = Path.Combine(directory, "heroes.json");

        return LoadHeroes(path);
    }
}
