class Archer : Hero, IEvasive
{
    private readonly Random _random;
    public double ChanceOfEvasion { get; private set; }

    public Archer(string name) : this(name, Random.Shared)
    {
    }

    internal Archer(string name, Random random) : base(110, name, 10, 0.1)
    {
        _random = random;
        ChanceOfEvasion = 0.15;
    }

    private int CriticalHit()
    {
        return (int)Math.Round(Damage * 1.4);
    }

    public override string Attack(Hero target)
    {
        List<string> allAttacks = new();
        int totalDamage = 0;
        for (int i = 0; i < 3 && target.IsAlive(); i++)
        {
            int chance = _random.Next(3);
            if (chance == 2)
            {
                int damage = target.TakeDamage(target.ReceiveAttack(CriticalHit()));
                totalDamage += damage;
                allAttacks.Add($" {damage} (крит) ");
            }
            else
            {
                int damage = target.TakeDamage(target.ReceiveAttack(Damage));
                totalDamage += damage;
                allAttacks.Add($" {damage} ");
            }
        }

        return $"{Name} -> {target.Name} | Град стрел | {string.Join("+", allAttacks)} = {totalDamage} | HP: {target.Hp}/{target.MaxHp}";
    }

    public bool Dodge()
    {
        double chance = _random.NextDouble();

        return chance < ChanceOfEvasion;
    }

    public override int ReceiveAttack(int damage)
    {
        if (Dodge())
        {
            return 0;
        }

        return damage;
    }

    public override string ToString()
    {
        return base.ToString() + $" | Evasion: {(int)(ChanceOfEvasion * 100)}%";
    }
}
