using System.Text.Json.Serialization;

class Archer : Hero, IEvasive
{
    private readonly Random _random;

    [JsonInclude]
    public double ChanceOfEvasion { get; private set; }

    private bool _fireArrows = false;


    public Archer(string name, int maxHp, int damage, double defencePoint, double chanceOfEvasion) : this(name, maxHp, damage, defencePoint, chanceOfEvasion, Random.Shared)
    {
    }

    internal Archer(string name, int maxHp, int damage, double defencePoint, double chanceOfEvasion, Random random) : base(maxHp, name, damage, defencePoint)
    {
        _random = random;
        ChanceOfEvasion = chanceOfEvasion;
    }

    private int CriticalHit()
    {
        return (int)Math.Round(Damage * 1.4);
    }

    public override string Attack(Hero target)
    {
        int number;

        if (_fireArrows)
        {
            number = 0;
        }
        else
        {
            number = _random.Next(2);
        }

        switch (number)
        {
            case 0:
                {
                    List<string> allAttacks = new();
                    int totalDamage = 0;
                    for (int i = 0; i < 3 && target.IsAlive(); i++)
                    {
                        int chance = _random.Next(3);
                        if (chance == 2)
                        {
                            int damage;
                            if (_fireArrows)
                            {
                                damage = target.TakeDamage(target.ReceiveAttack(CriticalHit() + 4));
                                totalDamage += damage;
                            }
                            else
                            {
                                damage = target.TakeDamage(target.ReceiveAttack(CriticalHit()));
                                totalDamage += damage;
                            }
                            allAttacks.Add($" {damage} (крит) ");
                        }
                        else
                        {
                            int damage;
                            if (_fireArrows)
                            {
                                damage = target.TakeDamage(target.ReceiveAttack(Damage + 4));
                                totalDamage += damage;
                            }
                            else
                            {
                                damage = target.TakeDamage(target.ReceiveAttack(Damage));
                                totalDamage += damage;
                            }
                            allAttacks.Add($" {damage} ");
                        }
                    }
                    return $"{Name} -> {target.Name} | Град стрел | {string.Join("+", allAttacks)} = {totalDamage} | HP: {target.Hp}/{target.MaxHp}";
                }
            case 1:
                {
                    _fireArrows = true;
                    return $"{Name} | Burns arrows";
                }
            default:
                throw new InvalidOperationException("Неизвестный тип атаки!");
        }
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

    public override void Refresh()
    {
        base.Refresh();
        _fireArrows = false;
    }
}
