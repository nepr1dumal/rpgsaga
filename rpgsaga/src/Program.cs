using Serilog;

class Program
{
    public static void Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.Console()
            .CreateLogger();
        LaunchOptions? options = LaunchOptions.Parse(args);
        if (options == null)
        {
            return;
        }
        Log.Information("Настройки запуска: {@Options}", options);
        try
        {
            Game game = new();
            game.Run(options);
        }
        catch (IOException e)
        {
            Log.Error(e, "Ошибка работы с файлами!");
        }
        catch (UnauthorizedAccessException e)
        {
            Log.Error(e, "Нет доступа к файлу или каталогу!");
        }
        catch (System.Text.Json.JsonException e)
        {
            Log.Error(e, "Некорректный формат JSON!");
        }
        catch (InvalidOperationException e)
        {
            Log.Error(e, "Ошибка выполнения программы!");
        }
    }
}