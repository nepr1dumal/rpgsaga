namespace RPGSaga.Tests;

public class ExceptionHandlingTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void HeroConstructor_WithBlankName_ThrowsArgumentException(string? name)
    {
        // Arrange
        FixedRandom random = new();

        // Act
        Action createHero = () => new Knight(name!, 140, 25, 0.2, random);

        // Assert
        Assert.Throws<ArgumentException>("name", createHero);
    }

    [Theory]
    [InlineData(0, 5, 0.1, "maxHp")]
    [InlineData(50, -1, 0.1, "damage")]
    [InlineData(50, 5, -0.01, "defencePoint")]
    [InlineData(50, 5, 1.01, "defencePoint")]
    [InlineData(50, 5, double.NaN, "defencePoint")]
    [InlineData(50, 5, double.PositiveInfinity, "defencePoint")]
    public void HeroConstructor_WithInvalidStats_ThrowsArgumentOutOfRangeException(
        int maxHp, int damage, double defencePoint, string parameter)
    {
        // Arrange
        string name = "TestHero";

        // Act
        Action createHero = () => new TestHero(maxHp, name, damage, defencePoint);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(parameter, createHero);
    }

    private sealed class TestHero(int maxHp, string name, int damage, double defencePoint)
        : Hero(maxHp, name, damage, defencePoint)
    {
    }
}
