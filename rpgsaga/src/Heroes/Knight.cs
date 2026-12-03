class Knight : Hero
{
    private readonly Random _random;

    public Knight(string name) : this(name, Random.Shared)
    {
    }

    internal Knight(string name, Random random) : base(140, name, 25, 0.2)
    {
        _random = random;
    }

    public override string Attack(Hero target)
    {
        int chance = _random.Next(5);

        if (chance == 4)
        {
            return $"{Name} -> {target.Name} | Сокрушительный удар | {target.TakeDamage(target.ReceiveAttack(HeavyAttack()))} | HP:{target.Hp}/{target.MaxHp}";
        }

        return base.Attack(target);
    }

    private int HeavyAttack()
    {
        return (int)Math.Round(Damage * 1.25);
    }
}
