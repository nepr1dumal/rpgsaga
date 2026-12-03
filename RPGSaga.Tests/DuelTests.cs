namespace RPGSaga.Tests;

public class DuelTests
{
    [Fact]
    public void Fight_ReturnsWinnerAfterDecisiveFirstAttack()
    {
        // Arrange
        FixedRandom random = new();
        Knight first = new("First", random);
        Knight second = new("Second", random);
        second.TakeDamage(160);
        Duel<Knight> duel = new(first, second, random);

        // Act
        Knight? winner = duel.Fight();

        // Assert
        Assert.Same(first, winner);
        Assert.Equal(first.MaxHp, first.Hp);
        Assert.False(second.IsAlive());
    }
}
