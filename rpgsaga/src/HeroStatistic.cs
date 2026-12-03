class HeroStatistic
{
    public int Wins {get; private set;}
    public int Losses {get; private set;}
    public int Duels {get; private set;}

    public void PlusWin()
    {
        Duels += 1;
        Wins += 1;
    }

    public void PlusLoss()
    {
        Losses += 1;
        Duels += 1;
    }
}