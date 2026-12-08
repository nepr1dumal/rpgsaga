using System.Text.Json.Serialization;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "Type")]
[JsonDerivedType(typeof(Knight), "Knight")]
[JsonDerivedType(typeof(Archer), "Archer")]
[JsonDerivedType(typeof(Wizard), "Wizard")]
[JsonDerivedType(typeof(Peasant), "Peasant")]
abstract class Hero {
    
    public string Name { get; }

    [JsonInclude]
    public int Hp {get; private set;}
    [JsonInclude]
    public int MaxHp {get; private set;}
    [JsonInclude]
    public int Damage {get; private set;}
    [JsonInclude]
    public double DefencePoint {get; private set;}
    

    public Hero(int maxHp, string name, int damage, double defencePoint)
    {
        if (maxHp <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxHp), "Максимальное здоровье должно быть больше 0!");
        }
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя не должно быть пустым!", nameof(name));
        }
        if (damage < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(damage), "Урон должен быть неотрицательным!");
        }
        if (defencePoint < 0 || defencePoint > 1 || !double.IsFinite(defencePoint))
        {
            throw new ArgumentOutOfRangeException(nameof(defencePoint), "Защита должна быть больше 0!");
        }
        MaxHp = maxHp;
        Hp = maxHp;
        Name = name;
        Damage = damage;
        DefencePoint = defencePoint;
    }

    public bool IsAlive() => Hp > 0;

    public virtual string Attack(Hero target)
    {
        return $"{Name} -> {target.Name} | Обычная атака | {target.TakeDamage(target.ReceiveAttack(Damage))} | HP: {target.Hp}/{target.MaxHp}";
    }

    public int TakeDamage(int damage)
    {
        if (damage > 0)
        {
            int finalDamage = Math.Max((int)(damage * (1 - DefencePoint)), 1);
            Hp = Math.Max(Hp - finalDamage, 0);
            return finalDamage;
        }
        return 0;
    }

    public virtual void Refresh()
    {
        Hp = MaxHp;
    }

    public override string ToString()
    {
        return $"{GetType().Name} {Name} | HP: {Hp}/{MaxHp} | Damage: {Damage} | Defence: {(int)(DefencePoint * 100)}%";
    }

    public virtual int ReceiveAttack(int damage)
    {
        return damage;
    }
}