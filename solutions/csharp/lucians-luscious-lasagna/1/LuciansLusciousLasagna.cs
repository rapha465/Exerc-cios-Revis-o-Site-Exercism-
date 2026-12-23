class Lasagna
{
      public int ExpectedMinutesInOven()
    {
        var expectedMinutes = 40;
        return expectedMinutes;
    }

  public int RemainingMinutesInOven(int actualMinutesInOven)
    {
        var remainingMinutes = ExpectedMinutesInOven() - actualMinutesInOven;
        return remainingMinutes;
    }

    public int PreparationTimeInMinutes(int numberOfLayers)
    {
        var preparationTime = numberOfLayers * 2;
        return preparationTime;
    }

    public int ElapsedTimeInMinutes(int numberOfLayers, int actualMinutesInOven)
    {
        var totalTime = PreparationTimeInMinutes(numberOfLayers) + actualMinutesInOven;
        return totalTime;
    }






}