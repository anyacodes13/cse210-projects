namespace Foundation1;

public class Program
{
    public static void Main()
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video(
            "Introduction to Product Awareness",
            "Example Channel",
            245);

        video1.AddComment(new Comment("Jordan", "This was a helpful introduction."));
        video1.AddComment(new Comment("Taylor", "I liked the explanation of the product."));
        video1.AddComment(new Comment("Morgan", "The examples were easy to understand."));

        videos.Add(video1);

        
        Video video2 = new Video(
            "Introdution to YouTube",
            "Youtube",
            300);

        video2.AddComment(new Comment("Jason", "First"));
        video2.AddComment(new Comment("Megan", "Thanks Youtube!"));
        video2.AddComment(new Comment("Name", "FIRST!"));

        videos.Add(video2);
        
        Video video3 = new Video(
            "How to Write a Program in C#",
            "coder13",
            500);

        video3.AddComment(new Comment("Cody", "Thank you for this! Can you do C next?"));
        video3.AddComment(new Comment("Innovater", "Could you make a video about how to code a goal app in C#"));
        video3.AddComment(new Comment("Gamer", "What a lame game."));

        videos.Add(video3);

        
        foreach (Video video in videos)
        {
            Console.WriteLine($"Title: {video._title}");
            Console.WriteLine($"Author: {video._author}");
            Console.WriteLine($"Length: {video._length} seconds");
            Console.WriteLine($"Number of comments: {video.GetCommentCount()}");
            Console.WriteLine("Comments:");

            foreach (Comment comment in video._comments)
            {
                Console.WriteLine($"- {comment.Username}: {comment.Text}");
            }

            Console.WriteLine();
        }
    }
}

