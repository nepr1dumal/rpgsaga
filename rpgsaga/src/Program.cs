using System.Text.Json;
using Serilog;

class Program
{
    public static void Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
        .MinimumLevel.Debug()
        .WriteTo.Console()
        .CreateLogger();
        Game game = new();
        game.Run();
    }
}