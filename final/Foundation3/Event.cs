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
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }

    public string Title
    {
        get { return _title; }
        set { _title = value; }
    }

    public string Description
    {
        get { return _description; }
        set { _description = value; }
    }

    public string Date
    {
        get { return _date; }
        set { _date = value; }
    }

    public string Time
    {
        get { return _time; }
        set { _time = value; }
    }

    public Address Address
    {
        get { return _address; }
        set { _address = value; }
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
