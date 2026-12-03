namespace RPGSaga.Tests;

public class SpellTests
{
    [Fact]
    public void Constructor_StoresSpellProperties()
    {
        // Arrange
        string name = "Fireball";
        int damage = 50;
        int cost = 40;

        // Act
        Spell spell = new(name, damage, cost);

        // Assert
        Assert.Equal(name, spell.Name);
        Assert.Equal(damage, spell.Damage);
        Assert.Equal(cost, spell.Cost);
    }
}
