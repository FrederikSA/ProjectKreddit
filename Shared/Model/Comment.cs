namespace Shared.Model;

public class Comment
{
    public int CommentId { get; set; }
    public string? Text { get; set; }
    public string? Author { get; set; }
    public DateTime Date { get; set; }
    public int UpVotes { get; set; } = 0;
    public int DownVotes { get; set; } = 0;
    public Post? Post { get; set; }
    public int PostId { get; set; }
}