namespace Foundation1;

public class Comment
{
    private string _username;

    private string _text;

    public Comment(string name, string text)
    {
        _username = name;
        _text = text;
    }

    // Allows other classes to read the username.
    public string Username
    {
        get { return _username; }
    }

    // Allows other classes to read the comment text.
    public string Text
    {
        get { return _text; }
    }
}
