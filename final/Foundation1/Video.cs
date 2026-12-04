namespace Foundation1;

public class Video
{
    private string _title;
    private string _author;
    private int _length;
    private List<Comment> _comments;

    public Video(string title, string author, int length)
    {
        _title = title;
        _author = author;
        _length = length;
        _comments = new List<Comment>();
    }

    public int Length
    {
        get => _length;
        set => _length = value;
    }

    public string Title
    {
        get => _title;
    }

    public string Author
    {
        get => _author;
    }

    public List<Comment> Comments
    {
        get => _comments;
    }

    public void AddComment(Comment comment)
    {
        _comments.Add(comment);
    }

    public int GetCommentCount()
    {
        return _comments.Count;
    }
}
