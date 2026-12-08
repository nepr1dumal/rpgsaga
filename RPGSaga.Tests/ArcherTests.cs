namespace RPGSaga.Tests;

public class ArcherTests
{
    [Fact]
    public void TakeDamage_ReducesHpAfterDefence()
    {
        // Arrange
        Archer archer = new("TestArcher", 110, 10, 0.1, 0.15);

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
        Archer archer = new("TestArcher", 110, 10, 0.1, 0.15);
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
        Knight attacker = new("Knight", 140, 25, 0.2, new FixedRandom());
        Archer archer = new("Archer", 110, 10, 0.1, 0.15, new FixedRandom(fraction: roll));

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
        Archer archer = new("Archer", 110, 10, 0.1, 0.15, new AttackRandom(attack: 0, critical: roll));
        Knight target = new("Knight", 140, 25, 0.2);

        // Act
        archer.Attack(target);

        // Assert
        Assert.Equal(expectedHp, target.Hp);
    }

    [Fact]
    public void Attack_StopsFiringAfterTargetFalls()
    {
        // Arrange
        Archer archer = new("Archer", 110, 10, 0.1, 0.15, new FixedRandom());
        Knight target = new("Knight", 140, 25, 0.2);
        target.TakeDamage(170);

        // Act
        string attack = archer.Attack(target);

        // Assert
        Assert.Equal(0, target.Hp);
        Assert.Contains("= 8 |", attack);
    }

    [Fact]
    public void Attack_WhenPreparingFireArrows_LeavesTargetHealthUnchanged()
    {
        // Arrange
        Archer archer = new("Archer", 110, 10, 0.1, 0.15, new AttackRandom(attack: 1, critical: 0));
        Knight target = new("Knight", 140, 25, 0.2);

        // Act
        archer.Attack(target);

        // Assert
        Assert.Equal(target.MaxHp, target.Hp);
    }

    [Theory]
    [InlineData(0, 107)]
    [InlineData(2, 98)]
    public void Attack_WithFireArrows_DealsBonusDamage(int critical, int expectedHp)
    {
        // Arrange
        Archer archer = new("Archer", 110, 10, 0.1, 0.15, new AttackRandom(attack: 1, critical: critical));
        Knight target = new("Knight", 140, 25, 0.2);
        archer.Attack(target);

        // Act
        archer.Attack(target);

        // Assert
        Assert.Equal(expectedHp, target.Hp);
    }

    [Fact]
    public void Refresh_ClearsFireArrows()
    {
        // Arrange
        Archer archer = new("Archer", 110, 10, 0.1, 0.15, new AttackRandom(attack: 1, critical: 0));
        Knight target = new("Knight", 140, 25, 0.2);
        archer.Attack(target);

        // Act
        archer.Refresh();
        archer.Attack(target);

        // Assert
        Assert.Equal(target.MaxHp, target.Hp);
    }

    private sealed class AttackRandom(int attack, int critical) : Random
    {
        public override int Next(int maxValue) => maxValue switch
        {
            2 => attack,
            3 => critical,
            _ => throw new ArgumentOutOfRangeException(nameof(maxValue))
        };
    }
}
