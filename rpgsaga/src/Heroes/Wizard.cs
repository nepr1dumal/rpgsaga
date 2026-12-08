using System.Text.Json.Serialization;

class Wizard : Hero, ISpellCaster
{
    private readonly Random _random;

    [JsonInclude]
    public int MaxMana { get; private set; }

    [JsonInclude]
    public int Mana { get; private set; }

    private bool _invisibilityFlag = false;

    private List<Spell> Spells { get; } = new();

    public Wizard(string name, int maxHp, int damage, double defencePoint, int maxMana) : this(name, maxHp, damage, defencePoint, maxMana, Random.Shared)
    {
    }

    internal Wizard(string name, int maxHp, int damage, double defencePoint, int maxMana, Random random) : base(maxHp, name, damage, defencePoint)
    {
        _random = random;
        MaxMana = maxMana;
        Mana = MaxMana;
        Spells.Add(new Spell("Cold Snap", 30, 20));
        Spells.Add(new Spell("Chaos Meteor", 50, 40));
        Spells.Add(new Spell("Sun Strike", 75, 65));
        Spells.Add(new Spell("Ghost Walk", 0, 15));
    }

    public override string Attack(Hero target)
    {
        Mana = Math.Min(Mana + 20, MaxMana);
        Spell? spell = SelectSpell();
        if (spell == null)
        {
            return base.Attack(target);
        }
        if (spell.Name == "Ghost Walk")
        {
            Mana -= spell.Cost;
            _invisibilityFlag = true;
            return $"{Name} | Ghost Walk";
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
        availableSpells = Spells.Where(spell => spell.Cost <= Mana).ToList();
        int chance = _random.Next(availableSpells.Count + 1);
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
        _invisibilityFlag = false;
        Mana = MaxMana;
    }

    public override string ToString()
    {
        return base.ToString() + $" | Mana: {Mana}/{MaxMana}";
    }

    public override int ReceiveAttack(int damage)
    {
        if (_invisibilityFlag)
        {
            _invisibilityFlag = false;
            return 0;
        }

        return damage;
    }
}
