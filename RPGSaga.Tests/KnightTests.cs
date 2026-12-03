namespace RPGSaga.Tests;

public class KnightTests
{
    [Fact]
    public void Attack_OnHeavyHit_DealsIncreasedDamage()
    {
        // Arrange
        Knight attacker = new("Attacker", new FixedRandom(integer: 4));
        Knight target = new("Target");

        // Act
        attacker.Attack(target);

        // Assert
        Assert.Equal(116, target.Hp);
    }
}
