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
            try
            {
                while (First.IsAlive() && Second.IsAlive())
                {
                    switch (_random.Next(2))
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
            }
            catch (InvalidOperationException e)
            {
                Console.Error.WriteLine(e.Message);
                throw;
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
        }
        else if (First.IsAlive())
        {
            return First;
        }
        else if (Second.IsAlive())
        {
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
