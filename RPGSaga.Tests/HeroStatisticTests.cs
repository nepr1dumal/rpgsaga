namespace RPGSaga.Tests;

public class HeroStatisticTests
{
    [Fact]
    public void PlusLoss_RecordsLossAndIncrementsDuelCount()
    {
        // Arrange
        HeroStatistic statistics = new();
        statistics.PlusWin();

        // Act
        statistics.PlusLoss();

        // Assert
        Assert.Equal(1, statistics.Wins);
        Assert.Equal(1, statistics.Losses);
        Assert.Equal(2, statistics.Duels);
    }
}
