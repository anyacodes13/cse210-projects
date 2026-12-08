public class Activity
{
    private string _date;
    private double _lengthMinutes;
    public Activity(string date, double lengthMinutes)
    {
        if (string.IsNullOrWhiteSpace(date))
        {
            throw new ArgumentException("Activity date cannot be empty.", nameof(date));
        }

        if (lengthMinutes < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(lengthMinutes), "Activity length cannot be negative.");
        }

        _date = date;
        _lengthMinutes = lengthMinutes;
    }
    
    public string Date
    {
        get { return _date; }
    }

    public double LengthMinutes
    {
        get { return _lengthMinutes; }
    }


    public virtual double GetDistance()
    {
        return 0;
    }

    public virtual double GetSpeed()
    {
        return 0;
    }

    public virtual double GetPace()
    {
        return 0;
    }
    
    public virtual string GetSummary()
    {
        return $"{_date} {GetType().Name} ({_lengthMinutes:0} min) - "
            + $"Distance {GetDistance():0.0} miles, "
            + $"Speed {GetSpeed():0.0} mph, "
            + $"Pace: {GetPace():0.0} min per mile";
    }
}
