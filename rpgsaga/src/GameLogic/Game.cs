using Serilog;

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
    public void Run(LaunchOptions? options = null)
    {
        Log.Information("Запуск RPGSAGA!");
        options ??= new LaunchOptions();
        (HeroesAvailable, Statistics) = HeroGenerator.Generate(options);
        Log.Information("Участники турнира: {@Heroes}", HeroesAvailable);
        int number = 1;
        while (HeroesAvailable.Count > 1)
        {
            foreach (Hero hero in HeroesAvailable)
            {
                hero.Refresh();
            }
            try
            {
                Log.Information("Начат раунд {number}, героев на поле боя: {HeroCount}", number, HeroesAvailable.Count);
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
                Log.Information("Завершён раунд {number}", number);
                number++;
                if (HeroesAvailable.Count > 1)
                {
                    List<string> names = new();
                    foreach (Hero hero in HeroesAvailable)
                    {
                        names.Add(hero.Name);
                    }
                    Log.Information("В следующий раунд прошли {HeroCount} героев. Список {ListName}", HeroesAvailable.Count, names);

                }
            }
            catch (InvalidOperationException e)
            {
                Log.Fatal(e, "Найден недопустимый воин! Турнир завершен преждевременно");
                return;
            }
        }
        if (HeroesAvailable.Count == 1)
        {
            Log.Information("Турнир завершен! Победитель {HeroName}", HeroesAvailable[0].Name);
        }
        else if (HeroesAvailable.Count == 0)
        {
            Log.Information("Турнир закончился, победитель не определен");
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
}
