class Lasagna
{  
    public int ExpectedMinutesInOven(){
        return 40;
    }

    public int RemainingMinutesInOven(int dejaPassee){
        return Math.Max(0, (40-dejaPassee));
    }

    public int PreparationTimeInMinutes(int couches){
        return 2*couches;
    }

    public int ElapsedTimeInMinutes(int nbcouches, int nbTemps){
        return (nbcouches*2)+nbTemps;
    }
}
