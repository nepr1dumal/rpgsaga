class Wizard : Hero, ISpellCaster
{
    public int MaxMana { get; private set; }
    public int Mana { get; private set; }

    private List<Spell> Spells { get; } = new();

    public Wizard(string name) : base(100, name, 15, 0.05)
    {
        MaxMana = 100;
        Mana = MaxMana;

        Spells.Add(new Spell("Magic Arrow", 30, 20));
        Spells.Add(new Spell("FireBall", 50, 40));
        Spells.Add(new Spell("Sun Strike", 75, 65));
    }

    public override string Attack(Hero target)
    {
        Mana = Math.Min(Mana + 20, MaxMana);
        Spell? spell = SelectSpell();
        if (spell == null)
        {
            return base.Attack(target);
        }
        int? damage = CastSpell(spell, target);
        if (damage == null)
        {
            return base.Attack(target);
        }
        return $"{Name} -> {target.Name} | {spell.Name} | {damage} | HP: {target.Hp}/{target.MaxHp}";
    }

    private Spell? SelectSpell()
    {
        List<Spell> availableSpells = new();
        foreach (Spell spell in Spells)
        {
            if (Mana >= spell.Cost)
            {
                availableSpells.Add(spell);
            }
        }
        int chance = Random.Shared.Next(availableSpells.Count + 1);
        if (chance == availableSpells.Count)
        {
            return null;
        }
        return availableSpells[chance];
    }

    public int? CastSpell(Spell spell, Hero target)
    {
        if (Mana >= spell.Cost && Spells.Contains(spell))
        {
            Mana -= spell.Cost;
            return target.TakeDamage(target.ReceiveAttack(spell.Damage));
        }

        return null;
    }

    public override void Refresh()
    {
        base.Refresh();
        Mana = MaxMana;
    }

    public override string ToString()
    {
        return base.ToString() + $" | Mana: {Mana}/{MaxMana}";
    }
}