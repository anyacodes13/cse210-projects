public class Running : Activity
{
    private double _distanceMiles;

    public Running(string date, double lengthMinutes, double distanceMiles)
        : base(date, lengthMinutes)
    {
        if (distanceMiles < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(distanceMiles), "Running distance cannot be negative.");
        }

        _distanceMiles = distanceMiles;
    }

    public override double GetDistance()
    {
        return _distanceMiles;
    }

    public override double GetSpeed()
    {
        if (LengthMinutes == 0)
        {
            return 0;
        }

        return (_distanceMiles / LengthMinutes) * 60;
    }

    public override double GetPace()
    {
        if (_distanceMiles == 0)
        {
            return 0;
        }

        return LengthMinutes / _distanceMiles;
    }
}
