namespace Foundation1;

public class Comment
{
    private string _username;

    private string _text;

    public Comment(string name, string text)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Comment username cannot be empty.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Comment text cannot be empty.", nameof(text));
        }

        _username = name;
        _text = text;
    }

    public string Username
    {
        get { return _username; }
    }


    public string Text
    {
        get { return _text; }
    }
}
