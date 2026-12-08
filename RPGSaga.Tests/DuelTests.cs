namespace RPGSaga.Tests;

public class DuelTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void Fight_ReturnsWinnerAfterDecisiveAttack(int startingFighter)
    {
        // Arrange
        FixedRandom random = new();
        Knight attacker = new("Attacker", 140, 25, 0.2, random);
        Knight defender = new("Defender", 140, 25, 0.2, random);
        defender.TakeDamage(160);
        FixedRandom initiative = new(startingFighter);
        Duel<Knight> duel = startingFighter == 0
            ? new(attacker, defender, initiative)
            : new(defender, attacker, initiative);

        // Act
        Knight? winner = duel.Fight();

        // Assert
        Assert.Same(attacker, winner);
        Assert.Equal(attacker.MaxHp, attacker.Hp);
        Assert.False(defender.IsAlive());
    }
}
