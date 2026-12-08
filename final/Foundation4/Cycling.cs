public class Cycling : Activity
{
    private double _speedMph;

    public Cycling(string date, double lengthMinutes, double speedMph)
        : base(date, lengthMinutes)
    {
        if (speedMph < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(speedMph), "Cycling speed cannot be negative.");
        }

        _speedMph = speedMph;
    }

    public override double GetDistance()
    {
        return (_speedMph * LengthMinutes) / 60;
    }

    public override double GetSpeed()
    {
        return _speedMph;
    }

    public override double GetPace()
    {
        if (_speedMph == 0)
        {
            return 0;
        }

        return 60 / _speedMph;
    }
}
