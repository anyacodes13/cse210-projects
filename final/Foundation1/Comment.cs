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

    public string Username
    {
        get { return _username; }
    }


    public string Text
    {
        get { return _text; }
    }
}
