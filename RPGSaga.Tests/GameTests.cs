namespace RPGSaga.Tests;

public class GameTests
{
    [Fact]
    public void Run_FinishesTournamentAndAccumulatesStatistics()
    {
        // Arrange
        Game game = new(new FixedRandom());

        // Act
        game.Run();

        // Assert
        Hero winner = Assert.Single(game.HeroesAvailable);
        Assert.Equal(16, game.Statistics.Count);
        Assert.Equal(4, game.Statistics[winner].Wins);
        Assert.Equal(0, game.Statistics[winner].Losses);
        Assert.Equal(15, game.Statistics.Values.Sum(statistics => statistics.Wins));
        Assert.Equal(15, game.Statistics.Values.Sum(statistics => statistics.Losses));
    }
}
