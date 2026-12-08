public class Swimming : Activity
{
    private int _laps;
    
    public Swimming(string date, double lengthMinutes, int laps)
        : base(date, lengthMinutes)
    {
        if (laps < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(laps), "Swimming laps cannot be negative.");
        }

        _laps = laps;
    }

    public override double GetDistance()
    {
        return _laps * 50.0 / 1000.0 * 0.62;
    }

    public override double GetSpeed()
    {
        if (LengthMinutes == 0)
        {
            return 0;
        }

        return (GetDistance() / LengthMinutes) * 60;
    }

    public override double GetPace()
    {
        if (GetDistance() == 0)
        {
            return 0;
        }

        return LengthMinutes / GetDistance();
    }
}
