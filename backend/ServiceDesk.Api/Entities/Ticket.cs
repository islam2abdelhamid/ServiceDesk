namespace ServiceDesk.Api.Entities;
public class Ticket : BaseEntity
{
    public required string Title { get; set; }
    public required string Description { get; set; }
    public string Status { get; set; } = "Open";
    public int RequesterId { get; set; }
    public User Requester { get; set; } = null!;
}