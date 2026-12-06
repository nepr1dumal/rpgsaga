class Round
{
    private readonly Random _random;
    public List<Hero> Heroes { get; private set; } = new();
    public List<Duel<Hero>> Duels { get; private set; } = new();
    public List<Hero> Winners { get; private set; } = new();

    private readonly Dictionary<Hero, HeroStatistic> _statistic = new();
    public bool Finish { get; private set; }

    public Round(List<Hero> heroes) : this(heroes, Random.Shared)
    {
    }

    internal Round(List<Hero> heroes, Random random)
    {
        _random = random;
        Heroes = heroes.ToHashSet().ToList();
        foreach (Hero hero in Heroes)
        {
            HeroStatistic heroStatistic = new();
            _statistic.Add(hero, heroStatistic);
        }
        Duels = MakeListOfDuels();
        Finish = false;
    }

    private List<Duel<Hero>> MakeListOfDuels()
    {
        List<Hero> availableHeroes = new(Heroes);
        List<Duel<Hero>> duels = new();
        while (availableHeroes.Count > 0)
        {
            if (availableHeroes.Count == 1)
            {
                Winners.Add(availableHeroes[0]);
                Console.WriteLine($"Для бойца {availableHeroes[0].Name} не найдено пары, он автоматически проходит дальше.");
                availableHeroes.RemoveAt(0);
                break;
            }
            int index1 = _random.Next(availableHeroes.Count);
            Hero first = availableHeroes[index1];
            availableHeroes.RemoveAt(index1);
            int index2 = _random.Next(availableHeroes.Count);
            Hero second = availableHeroes[index2];
            availableHeroes.RemoveAt(index2);
            duels.Add(new Duel<Hero>(first, second, _random));
        }
        Console.WriteLine($"Создано {duels.Count} дуэлей:");
        return duels;
    }

    public (List<Hero> Winners, Dictionary<Hero, HeroStatistic> Statistic) Play()
    {
        if (!Finish)
        {
            int number = 1;
            foreach (Duel<Hero> duel in Duels)
            {
                try
                {
                    Console.WriteLine($"Дуэль {number}: {duel}");
                    Hero? winner = duel.Fight();
                    Console.WriteLine(string.Join("\n", duel.BattleLog));
                    if (winner != null)
                    {
                    Winners.Add(winner);
                    _statistic[winner].PlusWin();
                    if (winner.Equals(duel.First))
                    {
                        _statistic[duel.Second].PlusLoss();
                    }
                    else
                    {
                        _statistic[duel.First].PlusLoss();
                    }
                    }
                    else
                    {
                    Console.WriteLine("Оба героя мертвы, ошибочная дуэль");
                    }
                    number++;
                } catch (InvalidOperationException) 
                {
                    throw;
                }
            }
        }
        Finish = true;
        return (Winners, _statistic);
    }
}
