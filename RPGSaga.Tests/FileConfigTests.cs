using System.Text.Json;

namespace RPGSaga.Tests;

public sealed class FileConfigTests : IDisposable
{
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("rpgsaga-tests-");
    private string ConfigPath => Path.Combine(_directory.FullName, "heroes.json");

    [Fact]
    public void SaveAndLoadHeroes_PreservesTypesCustomStatsAndCurrentState()
    {
        // Arrange
        Knight knight = new("Knight", 160, 28, 0.25);
        Archer archer = new("Archer", 120, 12, 0.15, 0.35);
        Wizard wizard = new("Wizard", 90, 17, 0.1, 80, new FixedRandom());
        Peasant peasant = new("Peasant", 45, 6, 0);
        wizard.Attack(knight);
        List<Hero> original = [knight, archer, wizard, peasant];

        // Act
        FileConfig.SaveHeroes(ConfigPath, original);
        List<Hero>? loaded = FileConfig.LoadHeroes(ConfigPath);

        // Assert
        Assert.NotNull(loaded);
        Assert.Equal(original.Count, loaded.Count);
        for (int i = 0; i < original.Count; i++)
        {
            Assert.IsType(original[i].GetType(), loaded[i]);
            Assert.Equal(original[i].Name, loaded[i].Name);
            Assert.Equal(original[i].MaxHp, loaded[i].MaxHp);
            Assert.Equal(original[i].Hp, loaded[i].Hp);
            Assert.Equal(original[i].Damage, loaded[i].Damage);
            Assert.Equal(original[i].DefencePoint, loaded[i].DefencePoint);
        }

        Assert.Equal(0.35, Assert.IsType<Archer>(loaded[1]).ChanceOfEvasion);
        Wizard loadedWizard = Assert.IsType<Wizard>(loaded[2]);
        Assert.Equal(80, loadedWizard.MaxMana);
        Assert.Equal(60, loadedWizard.Mana);
    }

    [Fact]
    public void LoadHeroes_WithEmptyJsonArray_ReturnsEmptyList()
    {
        // Arrange
        File.WriteAllText(ConfigPath, "[]");

        // Act
        List<Hero>? loaded = FileConfig.LoadHeroes(ConfigPath);

        // Assert
        Assert.NotNull(loaded);
        Assert.Empty(loaded);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  \n\t")]
    public void LoadHeroes_WithBlankFile_ReturnsNull(string content)
    {
        // Arrange
        File.WriteAllText(ConfigPath, content);

        // Act
        List<Hero>? loaded = FileConfig.LoadHeroes(ConfigPath);

        // Assert
        Assert.Null(loaded);
    }

    [Theory]
    [InlineData("[{")]
    [InlineData("""[{"Type":"UnknownHero"}]""")]
    public void LoadHeroes_WithInvalidHeroJson_ThrowsJsonException(string json)
    {
        // Arrange
        File.WriteAllText(ConfigPath, json);

        // Act
        Exception? error = Record.Exception(() => { FileConfig.LoadHeroes(ConfigPath); });

        // Assert
        Assert.IsAssignableFrom<JsonException>(error);
    }

    public void Dispose()
    {
        File.Delete(ConfigPath);
        _directory.Delete();
    }
}
