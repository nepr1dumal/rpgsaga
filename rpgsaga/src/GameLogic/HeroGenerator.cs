using System.Text.Json;
using Serilog;

class HeroGenerator
{
    public static (List<Hero>, Dictionary<Hero, HeroStatistic>)
    Generate(LaunchOptions options)
    {
        List<Hero> heroes;

        if (options.InputDir != null)
        {
            heroes = FileConfig.LoadFromDirectory(options.InputDir)
                ?? throw new InvalidOperationException("Не удалось загрузить героев!");

            if (heroes.Count == 0)
            {
                throw new InvalidOperationException("Список героев пуст!");
            }

            Log.Information("Загружено {HeroCount} героев", heroes.Count);
        }
        else if (options.ManualMode)
        {
            heroes = NewHeroes();
        }
        else
        {
            heroes = GenerateRandomHeroes(options.HeroCount);

            Log.Information("Создано {HeroCount} героев", heroes.Count);
        }

        if (options.OutputDir != null)
        {
            FileConfig.SaveToDirectory(options.OutputDir, heroes);
        }

        return (heroes, heroes.ToDictionary(
            hero => hero,
            hero => new HeroStatistic()));
    }

    private static List<Hero> NewHeroes()
    {
        List<Hero> heroes = new();
        Console.Write("Введите количество героев: ");
        bool flag = false;
        int number = 0;
        while (!flag)
        {
            if (int.TryParse(Console.ReadLine(), out number) && number > 0)
            {
                Console.WriteLine($"Будет создан турнир на {number} героев");
                flag = true;
            }
            else
            {
                Console.WriteLine("Ввод должен быть положительным числом");
            }
        }
        for (int i = 1; i <= number; i++)
        {
            Console.WriteLine($"Выберите класс героя №{i}:\n1. Knight\n2. Archer\n3. Wizard");
            switch (Console.ReadKey(true).Key)
            {
                case ConsoleKey.D1:
                    {
                        try
                        {
                            var (name, maxHp, damage, defencePoint) = ReadBaseStats();
                            Knight knight = new(name, maxHp, damage, defencePoint);
                            Log.Information("Успешно создан герой {@Hero}", knight);
                            heroes.Add(knight);
                        }
                        catch (ArgumentException e)
                        {
                            i--;
                            Log.Error(e, "Ошибка создания героя");
                        }
                        break;
                    }
                case ConsoleKey.D2:
                    {
                        try
                        {
                            var (name, maxHp, damage, defencePoint) = ReadBaseStats();
                            Console.Write("Шанс уклонения (дробное, рекомендуемое 0.15): ");
                            if (!double.TryParse(Console.ReadLine(), out double chanceOfEvasion))
                            {
                                throw new ArgumentException("Уклонение должно быть дробным числом!");
                            }
                            Archer archer = new(name, maxHp, damage, defencePoint, chanceOfEvasion);
                            Log.Information("Успешно создан герой {@Hero}", archer);
                            heroes.Add(archer);
                        }
                        catch (ArgumentException e)
                        {
                            i--;
                            Log.Error(e, "Ошибка создания героя");
                        }
                        break;
                    }
                case ConsoleKey.D3:
                    {
                        try
                        {
                            var (name, maxHp, damage, defencePoint) = ReadBaseStats();
                            Console.Write("Количество маны (рекомендуемое 100): ");
                            if (!int.TryParse(Console.ReadLine(), out int maxMana))
                            {
                                throw new ArgumentException("Мана должна быть числом!");
                            }
                            Wizard wizard = new(name, maxHp, damage, defencePoint, maxMana);
                            Log.Information("Успешно создан герой {@Hero}", wizard);
                            heroes.Add(wizard);
                        }
                        catch (ArgumentException e)
                        {
                            i--;
                            Log.Error(e, "Ошибка создания героя");
                        }
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Введен неверный тип!");
                        i--;
                        break;
                    }
            }
        }
        Log.Information("Создано {HeroCount} героев", heroes.Count);
        return heroes;
    }

    private static (string name, int maxHp, int damage, double defencePoint) ReadBaseStats()
    {
        Console.Write("Имя героя: ");
        string? name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя должно хотя бы 1 символ!");
        }
        Console.Write("ХП (Рекомендуемое: Рыцарь 140, Лучник 110, Маг 100): ");
        if (!int.TryParse(Console.ReadLine(), out int hp))
        {
            throw new ArgumentException("Хп должно быть числом!");
        }
        Console.Write("Урон (Рекомендуемое: Рыцарь 28, Лучник 9, Маг 15): ");
        if (!int.TryParse(Console.ReadLine(), out int damage))
        {
            throw new ArgumentException("Урон должнен быть числом!");
        }
        Console.Write("Защита (Рекомендуемое: Рыцарь 0.2, Лучник 0.1, Маг 0.05): ");
        if (!double.TryParse(Console.ReadLine(), out double defencePoint))
        {
            throw new ArgumentException("Защита должна быть дробным числом!");
        }
        return (name, hp, damage, defencePoint);
    }

    private static List<Hero> GenerateRandomHeroes(int heroCount)
    {
        List<Hero> heroes = new();
        Random random = Random.Shared;

        for (int i = 1; i <= heroCount; i++)
        {
            Hero hero = random.Next(3) switch
            {
                0 => new Knight(
                    $"Knight_{i}",
                    random.Next(130, 151),
                    random.Next(23, 31),
                    0.2),

                1 => new Archer(
                    $"Archer_{i}",
                    random.Next(100, 121),
                    random.Next(8, 12),
                    0.1,
                    0.15),

                _ => new Wizard(
                    $"Wizard_{i}",
                    random.Next(90, 111),
                    random.Next(13, 18),
                    0.05,
                    100)
            };

            heroes.Add(hero);

            Log.Information("Создан герой {@Hero}", hero);
        }

        return heroes;
    }
}