namespace RPGSaga.Tests;

public class HeroTests
{
    [Fact]
    public void TakeDamage_WithLethalDamage_StopsAtZeroHp()
    {
        // Arrange
        Hero hero = new Knight("Knight");

        // Act
        hero.TakeDamage(1_000);

        // Assert
        Assert.Equal(0, hero.Hp);
        Assert.False(hero.IsAlive());
    }

    [Fact]
    public void Refresh_RestoresHealth()
    {
        // Arrange
        Hero hero = new Knight("Knight");
        hero.TakeDamage(20);

        // Act
        hero.Refresh();

        // Assert
        Assert.Equal(hero.MaxHp, hero.Hp);
    }
}
