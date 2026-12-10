namespace RPGSaga.Tests;

public class LaunchOptionsTests
{
    [Fact]
    public void Parse_WithoutArguments_DefaultsToTenHeroes()
    {
        // Arrange
        string[] args = [];

        // Act
        LaunchOptions? options = LaunchOptions.Parse(args);

        // Assert
        Assert.NotNull(options);
        Assert.Equal(10, options.HeroCount);
        Assert.Null(options.InputDir);
        Assert.Null(options.OutputDir);
    }

    [Fact]
    public void Parse_WithHeroCountAndOutputDirectory_StoresBothOptions()
    {
        // Arrange
        string[] args = ["-s", "saved heroes", "-k", "3"];

        // Act
        LaunchOptions? options = LaunchOptions.Parse(args);

        // Assert
        Assert.NotNull(options);
        Assert.Equal(3, options.HeroCount);
        Assert.Null(options.InputDir);
        Assert.Equal("saved heroes", options.OutputDir);
    }

    [Fact]
    public void Parse_WithInputAndOutputDirectories_StoresBothPaths()
    {
        // Arrange
        string[] args = ["-i", "existing heroes", "-s", "saved heroes"];

        // Act
        LaunchOptions? options = LaunchOptions.Parse(args);

        // Assert
        Assert.NotNull(options);
        Assert.Equal("existing heroes", options.InputDir);
        Assert.Equal("saved heroes", options.OutputDir);
    }

    [Theory]
    [InlineData("-k")]
    [InlineData("-k", "0")]
    [InlineData("-k", "-1")]
    [InlineData("-k", "abc")]
    [InlineData("-k", "2147483648")]
    [InlineData("-i")]
    [InlineData("-i", " ")]
    [InlineData("-i", "-s", "out")]
    [InlineData("-s")]
    [InlineData("-s", " ")]
    [InlineData("-s", "-k", "2")]
    [InlineData("--unknown")]
    [InlineData("-i", "in", "-k", "10")]
    [InlineData("-k", "10", "-i", "in")]
    public void Parse_WithInvalidArguments_ReturnsNull(params string[] args)
    {
        // Act
        LaunchOptions? options = LaunchOptions.Parse(args);

        // Assert
        Assert.Null(options);
    }
}
