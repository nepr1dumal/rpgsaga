class Peasant : Hero
{
    public Peasant(string name) : base(50, name, 5, 0.0)
    {
    }

    public override string Attack(Hero target)
    {
        throw new InvalidOperationException("Peasant не может атаковать!");
    }
}