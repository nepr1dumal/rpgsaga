class Game
{
    private readonly Random _random;

    public Game() : this(Random.Shared)
    {
    }

    internal Game(Random random)
    {
        _random = random;
    }

    public List<Hero> HeroesAvailable { get; private set; } = new List<Hero>();
    public Dictionary<Hero, HeroStatistic> Statistics { get; private set; } = new();
    public void Run()
    {
        Console.WriteLine("RPGSaga succecfully started!");
        Populate();
        int number = 1;
        while (HeroesAvailable.Count > 1)
        {
            foreach (Hero hero in HeroesAvailable)
            {
                hero.Refresh();
                if (number == 1)
                {
                    Console.WriteLine(hero);
                }
            }
            try
            {
                Console.WriteLine($"===== Раунд {number} =====\nВошло на ринг: {HeroesAvailable.Count}");
                Round round = new(HeroesAvailable, _random);
                (List<Hero> winners, Dictionary<Hero, HeroStatistic> statistic) = round.Play();
                foreach (KeyValuePair<Hero, HeroStatistic> stats in statistic)
                {
                    if (stats.Value.Losses == 1)
                    {
                        Statistics[stats.Key].PlusLoss();
                    }
                    else if (stats.Value.Wins == 1)
                    {
                        Statistics[stats.Key].PlusWin();
                    }
                }
                HeroesAvailable = winners;
                number++;
                if (HeroesAvailable.Count > 1)
                {
                    List<string> names = new();
                    foreach (Hero hero in HeroesAvailable)
                    {
                        names.Add(hero.Name);
                    }
                    Console.WriteLine($"В следующий раунд прошли: {HeroesAvailable.Count}\nСписок: {string.Join(", ", names)}");

                }
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("Найден недопустимый воин! Турнир завершен преждевременно");
                return;
            }
        }
        if (HeroesAvailable.Count == 1)
        {
            Console.WriteLine($"Турнир успешно завершен!\nПобедитель: {HeroesAvailable[0].Name}!");
        }
        else if (HeroesAvailable.Count == 0)
        {
            Console.WriteLine($"Все герои сражались стойко и погибли доказав свою упертость и силу воли. Победителей нет.");
        }
        Console.WriteLine("======================\nСтатистика турнира:");
        var sortedStatistic = Statistics.OrderByDescending(pair => pair.Value.Wins);
        var topThree = sortedStatistic.Take(3);
        foreach (KeyValuePair<Hero, HeroStatistic> pair in sortedStatistic)
        {
            Console.WriteLine($"{pair.Key.Name} | Победы: {pair.Value.Wins} | Поражения: {pair.Value.Losses} | Дуэлей: {pair.Value.Duels}");
        }
        Console.WriteLine("======================\nТоп 3:");
        foreach (KeyValuePair<Hero, HeroStatistic> pair in topThree)
        {
            Console.WriteLine($"{pair.Key.Name}: {pair.Value.Wins} побед");
        }
        var totalDuels = sortedStatistic.Select(pair => pair.Value.Duels).Sum() / 2;
        Console.WriteLine($"======================\nВсего сыграно дуэлей: {totalDuels}");
        var outsiders = sortedStatistic.Where(pair => pair.Value.Wins == 0).Select(pair => pair.Key.Name).ToList();
        Console.WriteLine($"======================\nАутсайдеры:");
        foreach (string name in outsiders)
        {
            Console.WriteLine(name);
        }
    }

    private void Populate()
    {
        for (int i = 1; i <= 15; i++)
        {
            try
            {
                int typeOfHero = _random.Next(3);
                switch (typeOfHero)
                {
                    case 0:
                        {
                            string name = $"Knight {i}";
                            Knight knight = new(name, _random);
                            HeroStatistic statistic = new();
                            HeroesAvailable.Add(knight);
                            Statistics.Add(knight, statistic);
                            break;
                        }
                    case 1:
                        {
                            string name = $"Archer {i}";
                            Archer archer = new(name, _random);
                            HeroStatistic statistic = new();
                            HeroesAvailable.Add(archer);
                            Statistics.Add(archer, statistic);
                            break;
                        }
                    case 2:
                        {
                            string name = $"Wizard {i}";
                            Wizard wizard = new(name, _random);
                            HeroStatistic statistic = new();
                            HeroesAvailable.Add(wizard);
                            Statistics.Add(wizard, statistic);
                            break;
                        }
                }
            } catch (ArgumentException e)
            {
                Console.Error.WriteLine(e.Message);
                Console.Error.WriteLine($"Неверно заполнена информация о герое, герой пропущен!");
            }
        }
    }
}
