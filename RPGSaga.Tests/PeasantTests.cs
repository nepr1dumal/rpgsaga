namespace RPGSaga.Tests;

public class PeasantTests
{
    [Fact]
    public void Attack_ThrowsInvalidOperationExceptionWithoutDamagingTarget()
    {
        // Arrange
        Peasant peasant = new("Peasant");
        Knight target = new("Knight");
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
        Peasant peasant = new("Peasant");
        Knight knight = new("Knight", new FixedRandom());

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
        Knight knight = new("Knight", random);
        Peasant peasant = new("Peasant");
        peasant.TakeDamage(30);
        Duel<Hero> duel = new(knight, peasant, random);

        // Act
        Hero? winner = duel.Fight();

        // Assert
        Assert.Same(knight, winner);
        Assert.False(peasant.IsAlive());
    }
}
