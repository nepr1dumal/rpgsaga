class Duel
{
    public Hero First { get; private set; }
    public Hero Second { get; private set; }

    public List<String> BattleLog {get;} = new();
    public Duel(Hero first, Hero second)
    {
        First = first;
        Second = second;
    }

    public Hero? Fight()
    {
        if (First.IsAlive() && Second.IsAlive())
        {
            while (First.IsAlive() && Second.IsAlive())
            {
                switch (Random.Shared.Next(2))
                {
                    case 0:
                    BattleLog.Add(First.Attack(Second));
                    if (Second.IsAlive())
                        {
                            BattleLog.Add(Second.Attack(First));
                        }
                    break;
                    case 1:
                    BattleLog.Add(Second.Attack(First));
                    if (First.IsAlive())
                        {
                            BattleLog.Add(First.Attack(Second));
                        }
                    break;
                }
            }
            if (First.IsAlive())
            {
                BattleLog.Add($"{Second.Name} повержен!");
                BattleLog.Add("");
                return First;
            }
            else
            {
                BattleLog.Add($"{First.Name} повержен!");
                BattleLog.Add("");
                return Second;
            }
        } else if (First.IsAlive())
        {
            return First;
        } else if (Second.IsAlive())
        {
            return Second;
        } else
        {
            return null;
        }
    }

    public override string ToString()
    {
        return $"{First.GetType()} {First.Name} vs {Second.GetType()} {Second.Name}";
    }
}