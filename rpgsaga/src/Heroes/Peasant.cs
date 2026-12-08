class Peasant : Hero
{
    public Peasant(string name, int maxHp, int damage, double defencePoint) : base(maxHp, name, damage, defencePoint)
    {
    }

    public override string Attack(Hero target)
    {
        throw new InvalidOperationException("Peasant не может атаковать!");
    }
}