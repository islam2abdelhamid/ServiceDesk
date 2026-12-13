using ServiceDesk.Api.Enums;

namespace ServiceDesk.Api.DTOs.Responses;
public class TicketListItemResponse
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public TicketStatus Status { get; set; }

    public int RequesterId { get; set; }

    public required string RequesterName { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}