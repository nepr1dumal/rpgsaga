namespace RPGSaga.Tests;

public class PeasantTests
{
    [Fact]
    public void Attack_ThrowsInvalidOperationExceptionWithoutDamagingTarget()
    {
        // Arrange
        Peasant peasant = new("Peasant", 50, 5, 0.0);
        Knight target = new("Knight", 140, 25, 0.2);
        int targetHp = target.Hp;

        // Act
        Exception? error = Record.Exception(() => { peasant.Attack(target); });

        // Assert
        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(targetHp, target.Hp);
    }

    [Fact]
    public void WhenAttackedByKnight_TakesDamage()
    {
        // Arrange
        Peasant peasant = new("Peasant", 50, 5, 0.0);
        Knight knight = new("Knight", 140, 25, 0.2, new FixedRandom());

        // Act
        knight.Attack(peasant);

        // Assert
        Assert.Equal(25, peasant.Hp);
        Assert.True(peasant.IsAlive());
    }

    [Fact]
    public void Fight_WhenPeasantIsDefeatedBeforeHisTurn_ReturnsOpponentAsWinner()
    {
        // Arrange
        FixedRandom random = new();
        Knight knight = new("Knight", 140, 25, 0.2, random);
        Peasant peasant = new("Peasant", 50, 5, 0.0);
        peasant.TakeDamage(30);
        Duel<Hero> duel = new(knight, peasant, random);

        // Act
        Hero? winner = duel.Fight();

        // Assert
        Assert.Same(knight, winner);
        Assert.False(peasant.IsAlive());
    }
}
