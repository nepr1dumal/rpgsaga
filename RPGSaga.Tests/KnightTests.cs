namespace RPGSaga.Tests;

public class KnightTests
{
    [Fact]
    public void Attack_OnHeavyHit_DealsIncreasedDamage()
    {
        // Arrange
        Knight attacker = new("Attacker", 140, 25, 0.2, new FixedRandom(integer: 4));
        Knight target = new("Target", 140, 25, 0.2);

        // Act
        attacker.Attack(target);

        // Assert
        Assert.Equal(116, target.Hp);
    }
}
