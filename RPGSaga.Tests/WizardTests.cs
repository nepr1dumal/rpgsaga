namespace RPGSaga.Tests;

public class WizardTests
{
    [Fact]
    public void Attack_WithColdSnap_DealsDamageAndUsesMana()
    {
        // Arrange
        Wizard wizard = new("Wizard", 100, 15, 0.05, 100, new FixedRandom());
        Knight target = new("Knight", 140, 25, 0.2);

        // Act
        wizard.Attack(target);

        // Assert
        Assert.Equal(116, target.Hp);
        Assert.Equal(80, wizard.Mana);
    }

    [Fact]
    public void Refresh_RestoresManaAndHealth()
    {
        // Arrange
        Wizard wizard = new("Wizard", 100, 15, 0.05, 100, new FixedRandom());
        wizard.Attack(new Knight("Knight", 140, 25, 0.2));
        wizard.TakeDamage(20);

        // Act
        wizard.Refresh();

        // Assert
        Assert.Equal(wizard.MaxMana, wizard.Mana);
        Assert.Equal(wizard.MaxHp, wizard.Hp);
    }

    [Fact]
    public void Attack_WithGhostWalk_SpendsManaAndBlocksOnlyTheNextHit()
    {
        // Arrange
        Wizard wizard = new("Wizard", 100, 15, 0.05, 100, new FixedRandom(integer: 3));
        Knight knight = new("Knight", 140, 25, 0.2, new FixedRandom());

        // Act
        wizard.Attack(knight);
        knight.Attack(wizard);
        int hpAfterFirstHit = wizard.Hp;
        knight.Attack(wizard);

        // Assert
        Assert.Equal(85, wizard.Mana);
        Assert.Equal(knight.MaxHp, knight.Hp);
        Assert.Equal(100, hpAfterFirstHit);
        Assert.Equal(77, wizard.Hp);
    }

    [Fact]
    public void Refresh_ClearsGhostWalk()
    {
        // Arrange
        Wizard wizard = new("Wizard", 100, 15, 0.05, 100, new FixedRandom(integer: 3));
        Knight knight = new("Knight", 140, 25, 0.2, new FixedRandom());
        wizard.Attack(knight);

        // Act
        wizard.Refresh();
        knight.Attack(wizard);

        // Assert
        Assert.Equal(77, wizard.Hp);
        Assert.Equal(100, wizard.Mana);
    }
}
