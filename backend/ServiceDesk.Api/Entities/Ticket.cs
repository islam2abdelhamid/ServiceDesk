using ServiceDesk.Api.Enums;

namespace ServiceDesk.Api.Entities;
public class Ticket : BaseEntity
{
    public required string Title { get; set; }
    public required string Description { get; set; }
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public int RequesterId { get; set; }
    public User Requester { get; set; } = null!;
}