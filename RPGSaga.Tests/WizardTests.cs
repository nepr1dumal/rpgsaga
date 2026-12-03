namespace RPGSaga.Tests;

public class WizardTests
{
    [Fact]
    public void Attack_WithMagicArrow_DealsDamageAndUsesMana()
    {
        // Arrange
        Wizard wizard = new("Wizard", new FixedRandom());
        Knight target = new("Knight");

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
        Wizard wizard = new("Wizard", new FixedRandom());
        wizard.Attack(new Knight("Knight"));
        wizard.TakeDamage(20);

        // Act
        wizard.Refresh();

        // Assert
        Assert.Equal(wizard.MaxMana, wizard.Mana);
        Assert.Equal(wizard.MaxHp, wizard.Hp);
    }
}
