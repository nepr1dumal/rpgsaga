namespace RPGSaga.Tests;

public class RoundTests
{
    [Fact]
    public void Play_RecordsDuelResultsAndAdvancesUnpairedHero()
    {
        // Arrange
        FixedRandom random = new();
        Knight first = new("First", 140, 25, 0.2, random);
        Knight second = new("Second", 140, 25, 0.2, random);
        Knight unpaired = new("Unpaired", 140, 25, 0.2);
        second.TakeDamage(160);
        Round round = new([first, second, unpaired], random);

        // Act
        var (winners, statistics) = round.Play();

        // Assert
        Duel<Hero> duel = Assert.Single(round.Duels);
        Assert.Same(first, duel.First);
        Assert.Same(second, duel.Second);
        Assert.Equal(2, winners.Count);
        Assert.Contains(first, winners);
        Assert.Contains(unpaired, winners);
        Assert.Equal(1, statistics[first].Wins);
        Assert.Equal(1, statistics[second].Losses);
        Assert.Equal(0, statistics[unpaired].Duels);
    }
}
