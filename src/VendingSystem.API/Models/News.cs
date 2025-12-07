namespace VendingSystem.API.Models;

public class News
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public DateTime CreatedDate { get; set; }
    public bool IsPublished { get; set; }

    public User? Author { get; set; }
}

