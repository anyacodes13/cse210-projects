public class Address
{ 
    private string _streetAddress;
    private string _city;
    private string _stateOrProvince;
    private string _country;

    public Address(string streetAddress, string city, string stateOrProvince, string country)
    {
        if (string.IsNullOrWhiteSpace(streetAddress))
        {
            throw new ArgumentException("Street address cannot be empty.", nameof(streetAddress));
        }

        if (string.IsNullOrWhiteSpace(city))
        {
            throw new ArgumentException("City cannot be empty.", nameof(city));
        }

        if (string.IsNullOrWhiteSpace(stateOrProvince))
        {
            throw new ArgumentException("State or province cannot be empty.", nameof(stateOrProvince));
        }

        if (string.IsNullOrWhiteSpace(country))
        {
            throw new ArgumentException("Country cannot be empty.", nameof(country));
        }

        _streetAddress = streetAddress;
        _city = city;
        _stateOrProvince = stateOrProvince;
        _country = country;
    }

    public string StreetAddress
    {
        get { return _streetAddress; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Street address cannot be empty.", nameof(value));
            }

            _streetAddress = value;
        }
    }

    public string City
    {
        get { return _city; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("City cannot be empty.", nameof(value));
            }

            _city = value;
        }
    }

    public string StateOrProvince
    {
        get { return _stateOrProvince; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("State or province cannot be empty.", nameof(value));
            }

            _stateOrProvince = value;
        }
    }

    public string Country
    {
        get { return _country; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Country cannot be empty.", nameof(value));
            }

            _country = value;
        }
    }

    public string GetFullAddress()
    {
        return _streetAddress + "\n"
            + _city + ", " + _stateOrProvince + "\n"
            + _country;
    }
}
