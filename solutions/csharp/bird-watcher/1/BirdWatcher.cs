class BirdCount
{
    private int[] birdsPerDay;

    public BirdCount(int[] birdsPerDay)
    {
        this.birdsPerDay = birdsPerDay;
    }

    public static int[] LastWeek()
        => [0, 2, 5, 3, 7, 8, 4];

    public int Today()
        => birdsPerDay.Last();

    public void IncrementTodaysCount()
    {
       birdsPerDay[^1]++;
    }

    public bool HasDayWithoutBirds()
        => birdsPerDay.Contains(0);

    public int CountForFirstDays(int numberOfDays)
    {
        int somme = 0;

        for (int i = 0; i < numberOfDays; i++)
        {
            somme += birdsPerDay[i];
        }
    
        return somme;
    }

    public int BusyDays()
    {
        int charge = 0;
        foreach (int oiseaux in birdsPerDay)
        {
            if (oiseaux >= 5)
            {
                charge++;
            }
        }

        return charge;
    }
}
