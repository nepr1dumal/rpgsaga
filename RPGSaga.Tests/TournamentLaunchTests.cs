using System.Text.Json;

namespace RPGSaga.Tests;

public sealed class TournamentLaunchTests : IDisposable
{
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("rpgsaga-launch-tests-");

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void Generate_WithHeroCount_CreatesRequestedRosterAndEmptyStatistics(int heroCount)
    {
        // Arrange
        LaunchOptions? options = LaunchOptions.Parse(["-k", heroCount.ToString()]);
        Assert.NotNull(options);

        // Act
        var (heroes, statistics) = HeroGenerator.Generate(options);

        // Assert
        Assert.Equal(heroCount, heroes.Count);
        Assert.Equal(heroCount, heroes.Select(hero => hero.Name).Distinct().Count());
        Assert.Equal(heroCount, statistics.Count);
        Assert.All(heroes, hero =>
        {
            Assert.Equal(hero.MaxHp, hero.Hp);
            Assert.Equal(0, statistics[hero].Wins);
            Assert.Equal(0, statistics[hero].Losses);
            Assert.Equal(0, statistics[hero].Duels);
        });
    }

    [Fact]
    public void Generate_WithOutputDirectory_SavesRosterToNewNestedDirectory()
    {
        // Arrange
        string output = Path.Combine(_directory.FullName, "nested", "saved heroes");
        LaunchOptions? options = LaunchOptions.Parse(["-k", "2", "-s", output]);
        Assert.NotNull(options);

        // Act
        var (heroes, _) = HeroGenerator.Generate(options);

        // Assert
        string path = Path.Combine(output, "heroes.json");
        Assert.True(File.Exists(path));
        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path));
        Assert.Equal(
            heroes.Select(hero => hero.Name),
            document.RootElement.EnumerateArray().Select(hero => hero.GetProperty("Name").GetString()));
    }

    [Fact]
    public void Run_WithInputAndOutputDirectories_FightsWithLoadedHeroesAndSavesStartingRoster()
    {
        // Arrange
        string input = Path.Combine(_directory.FullName, "input heroes");
        string output = Path.Combine(_directory.FullName, "output heroes");
        FileConfig.SaveToDirectory(input, [new Knight("Champion", 120, 100, 0), new Knight("Challenger", 30, 0, 0)]);
        string inputPath = Path.Combine(input, "heroes.json");
        string inputJson = File.ReadAllText(inputPath);
        LaunchOptions? options = LaunchOptions.Parse(["-i", input, "-s", output]);
        Assert.NotNull(options);
        Game game = new(new FixedRandom());

        // Act
        game.Run(options);

        // Assert
        Hero winner = Assert.Single(game.HeroesAvailable);
        Assert.Equal("Champion", winner.Name);
        Assert.Equal(1, game.Statistics[winner].Wins);
        Assert.Equal(2, game.Statistics.Count);
        Hero loser = Assert.Single(game.Statistics.Keys, hero => hero.Name == "Challenger");
        Assert.Equal(1, game.Statistics[loser].Losses);
        Assert.False(loser.IsAlive());
        Assert.Equal(inputJson, File.ReadAllText(inputPath));
        List<Hero>? saved = FileConfig.LoadFromDirectory(output);
        Assert.NotNull(saved);
        Assert.Collection(saved,
            hero => Assert.Equal("Champion", hero.Name),
            hero =>
            {
                Assert.Equal("Challenger", hero.Name);
                Assert.Equal(30, hero.Hp);
            });
    }

    [Theory]
    [InlineData("")]
    [InlineData("[]")]
    public void Generate_WithNoHeroesInInputFile_ThrowsInvalidOperationException(string contents)
    {
        // Arrange
        string input = _directory.FullName;
        File.WriteAllText(Path.Combine(input, "heroes.json"), contents);
        LaunchOptions? options = LaunchOptions.Parse(["-i", input]);
        Assert.NotNull(options);

        // Act
        Exception? error = Record.Exception(() => { HeroGenerator.Generate(options); });

        // Assert
        Assert.IsType<InvalidOperationException>(error);
    }

    [Fact]
    public void Generate_WithMissingInputFile_ThrowsFileNotFoundException()
    {
        // Arrange
        LaunchOptions? options = LaunchOptions.Parse(["-i", _directory.FullName]);
        Assert.NotNull(options);

        // Act
        Exception? error = Record.Exception(() => { HeroGenerator.Generate(options); });

        // Assert
        Assert.IsType<FileNotFoundException>(error);
    }

    public void Dispose() => _directory.Delete(recursive: true);
}
