using Serilog;

class Duel<T> where T : Hero
{
    private readonly Random _random;
    public T First { get; private set; }
    public T Second { get; private set; }

    public List<String> BattleLog { get; } = new();
    public Duel(T first, T second) : this(first, second, Random.Shared)
    {
    }

    internal Duel(T first, T second, Random random)
    {
        _random = random;
        First = first;
        Second = second;
    }

    public T? Fight()
    {
        if (First.IsAlive() && Second.IsAlive())
        {
            while (First.IsAlive() && Second.IsAlive())
            {
                switch (_random.Next(2))
                {
                    case 0:
                        {
                            string action1 = First.Attack(Second);
                            BattleLog.Add(action1);
                            Log.Information("{Action}", action1);
                            if (Second.IsAlive())
                            {
                                string action2 = Second.Attack(First);
                                BattleLog.Add(action2);
                                Log.Information("{Action}", action2);
                            }
                        }
                        break;
                    case 1:
                        {
                            string action1 = Second.Attack(First);
                            BattleLog.Add(action1);
                            Log.Information("{Action}", action1);
                            if (First.IsAlive())
                            {
                                string action2 = First.Attack(Second);
                                BattleLog.Add(action2);
                                Log.Information("{Action}", action2);
                            }
                        }
                        break;
                }
            }

            if (First.IsAlive())
            {
                BattleLog.Add($"{Second.Name} повержен!");
                Log.Information("Победитель дуэли: {HeroName}", First.Name);
                BattleLog.Add("");
                return First;
            }
            else
            {
                BattleLog.Add($"{First.Name} повержен!");
                Log.Information("Победитель дуэли: {HeroName}", Second.Name);
                BattleLog.Add("");
                return Second;
            }
        }
        else if (First.IsAlive())
        {
            Log.Information("Победитель дуэли: {HeroName}", First.Name);
            return First;
        }
        else if (Second.IsAlive())
        {
            Log.Information("Победитель дуэли: {HeroName}", Second.Name);
            return Second;
        }
        else
        {
            return null;
        }
    }

    public override string ToString()
    {
        return $"{First.GetType().Name} {First.Name} vs {Second.GetType().Name} {Second.Name}";
    }
}
