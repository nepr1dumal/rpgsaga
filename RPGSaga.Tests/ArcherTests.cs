namespace RPGSaga.Tests;

public class ArcherTests
{
    [Fact]
    public void TakeDamage_ReducesHpAfterDefence()
    {
        // Arrange
        Archer archer = new("TestArcher");

        // Act
        archer.TakeDamage(20);

        // Assert
        Assert.Equal(92, archer.Hp);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-20)]
    public void TakeDamage_WithNonPositiveDamage_KeepsHp(int damage)
    {
        // Arrange
        Archer archer = new("TestArcher");
        archer.TakeDamage(20);
        int hpBefore = archer.Hp;

        // Act
        int damageTaken = archer.TakeDamage(damage);

        // Assert
        Assert.Equal(0, damageTaken);
        Assert.Equal(hpBefore, archer.Hp);
    }

    [Theory]
    [InlineData(0.14, 110)]
    [InlineData(0.15, 88)]
    public void ReceiveAttack_WhenAttackedByKnight_RespectsEvasionChance(double roll, int expectedHp)
    {
        // Arrange
        Knight attacker = new("Knight", new FixedRandom());
        Archer archer = new("Archer", new FixedRandom(fraction: roll));

        // Act
        attacker.Attack(archer);

        // Assert
        Assert.Equal(expectedHp, archer.Hp);
    }

    [Theory]
    [InlineData(0, 116)]
    [InlineData(2, 107)]
    public void Attack_FiresThreeArrowsWithExpectedDamage(int roll, int expectedHp)
    {
        // Arrange
        Archer archer = new("Archer", new FixedRandom(integer: roll));
        Knight target = new("Knight");

        // Act
        archer.Attack(target);

        // Assert
        Assert.Equal(expectedHp, target.Hp);
    }

    [Fact]
    public void Attack_StopsFiringAfterTargetFalls()
    {
        // Arrange
        Archer archer = new("Archer", new FixedRandom());
        Knight target = new("Knight");
        target.TakeDamage(170);

        // Act
        string attack = archer.Attack(target);

        // Assert
        Assert.Equal(0, target.Hp);
        Assert.Contains("= 8 |", attack);
    }
}
