namespace Foundation1;

public class Video
{
    private string _title;
    private string _author;
    private int _length;
    private List<Comment> _comments;

    public Video(string title, string author, int length)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Video title cannot be empty.", nameof(title));
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            throw new ArgumentException("Video author cannot be empty.", nameof(author));
        }

        if (length < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length), "Video length cannot be negative.");
        }

        _title = title;
        _author = author;
        _length = length;
        _comments = new List<Comment>();
    }

    public int Length
    {
        get => _length;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Video length cannot be negative.");
            }

            _length = value;
        }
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
