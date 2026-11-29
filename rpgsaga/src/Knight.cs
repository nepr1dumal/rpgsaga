class Knight : Hero
{
    public Knight(string name) : base(140, name, 25, 0.2)
    {
    }

    public override string Attack(Hero target)
    {
        int chance = Random.Shared.Next(5);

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