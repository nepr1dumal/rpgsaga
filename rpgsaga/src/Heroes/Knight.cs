class Knight : Hero
{
    private readonly Random _random;

    public Knight(string name, int maxHp, int damage, double defencePoint) : this(name, maxHp, damage, defencePoint, Random.Shared)
    {
    }

    internal Knight(string name, int maxHp, int damage, double defencePoint, Random random) : base(maxHp, name, damage, defencePoint)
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
