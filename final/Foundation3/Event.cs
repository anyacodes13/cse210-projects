// Base class for all event types.
// Shared event information and shared message behavior belong here.
public class Event
{
    private string _title;
    private string _description;
    private string _date;
    private string _time;
    private Address _address;

    public Event(string title, string description, string date, string time, Address address)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Event title cannot be empty.", nameof(title));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Event description cannot be empty.", nameof(description));
        }

        if (string.IsNullOrWhiteSpace(date))
        {
            throw new ArgumentException("Event date cannot be empty.", nameof(date));
        }

        if (string.IsNullOrWhiteSpace(time))
        {
            throw new ArgumentException("Event time cannot be empty.", nameof(time));
        }

        ArgumentNullException.ThrowIfNull(address);

        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }

    public string Title
    {
        get { return _title; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Event title cannot be empty.", nameof(value));
            }

            _title = value;
        }
    }

    public string Description
    {
        get { return _description; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Event description cannot be empty.", nameof(value));
            }

            _description = value;
        }
    }

    public string Date
    {
        get { return _date; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Event date cannot be empty.", nameof(value));
            }

            _date = value;
        }
    }

    public string Time
    {
        get { return _time; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Event time cannot be empty.", nameof(value));
            }

            _time = value;
        }
    }

    public Address Address
    {
        get { return _address; }
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _address = value;
        }
    }

    public virtual string GetStandardDetails()
    {
        return $"Title: {_title}\n"
            + $"Description: {_description}\n"
            + $"Date: {_date}\n"
            + $"Time: {_time}\n"
            + $"Address:\n{_address.GetFullAddress()}";
    }

    
    public virtual string GetFullDetails()
    {
        return $"Event Type: {GetType().Name}\n{GetStandardDetails()}";
    }

    public virtual string GetShortDescription()
    {
        return $"{GetType().Name}: {_title} on {_date}";
    }
}
