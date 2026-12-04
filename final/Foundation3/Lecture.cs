public class Lecture : Event
{
    private string _speakerName;

    private int _capacity;

    public Lecture(
        string title,
        string description,
        string date,
        string time,
        Address address,
        string speakerName,
        int capacity)
        : base(title, description, date, time, address)
    {
        _speakerName = speakerName;
        _capacity = capacity;
    }

    public string SpeakerName
    {
        get { return _speakerName; }
        set { _speakerName = value; }
    }

    public int Capacity
    {
        get { return _capacity; }
        set { _capacity = value; }
    }

    public override string GetFullDetails()
    {
        return base.GetFullDetails() + $"\nSpeaker: {_speakerName}\nCapacity: {_capacity}";
    }
}
