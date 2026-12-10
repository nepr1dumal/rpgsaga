using Serilog;

class LaunchOptions
{
    public int HeroCount { get; private set; } = 10;
    public string? InputDir { get; private set; }
    public string? OutputDir { get; private set; }
    public bool ManualMode { get; private set; } = false;

    public static LaunchOptions? Parse(string[] args)
    {
        LaunchOptions options = new();
        bool countSpecified = false;
        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "-k":
                    if (i + 1 < args.Length &&
                        int.TryParse(args[i + 1], out int number) &&
                        number > 0)
                    {
                        countSpecified = true;
                        options.HeroCount = number;
                        i++;
                    }
                    else
                    {
                        Log.Error("Некорректное количество героев!");
                        return null;
                    }
                    break;
                case "-i":
                    if (i + 1 < args.Length &&
                        !string.IsNullOrWhiteSpace(args[i + 1]) &&
                        !args[i + 1].StartsWith("-"))
                    {
                        options.InputDir = args[i + 1];
                        i++;
                    }
                    else
                    {
                        Log.Error("Не указан каталог загрузки!");
                        return null;
                    }
                    break;
                case "-s":
                    if (i + 1 < args.Length &&
                        !string.IsNullOrWhiteSpace(args[i + 1]) &&
                        !args[i + 1].StartsWith("-"))
                    {
                        options.OutputDir = args[i + 1];
                        i++;
                    }
                    else
                    {
                        Log.Error("Не указан каталог сохранения!");
                        return null;
                    }
                    break;
                case "-m":
                    options.ManualMode = true;
                    break;
                default:
                    Log.Error("Неизвестный аргумент {Argument}", args[i]);
                    return null;
            }
        }
        if (options.InputDir != null && countSpecified)
        {
            Log.Error("Ключи -i и -k несовместимы!");
            return null;
        }
        if (options.ManualMode && (options.InputDir != null || countSpecified))
        {
            Log.Error("Ключ -m несовместим с -i и -k!");
            return null;
        }
        return options;
    }
}