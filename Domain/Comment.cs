namespace Domain;

public class Comment : Entity
{
    public int CardId { get; set; }
    public int AuthorId { get; set; }
    public string Text { get; set; }
    public DateTime CreatedAt { get; set; }
}