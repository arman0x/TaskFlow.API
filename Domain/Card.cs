namespace Domain;

public class Card : Entity
{
    public int ListId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime DueDate { get; set; }
}