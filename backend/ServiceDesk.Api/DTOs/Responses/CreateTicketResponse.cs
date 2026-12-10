namespace ServiceDesk.Api.DTOs.Responses;
public class CreateTicketResponse
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public required string Description { get; set; }

    public required string Status { get; set; }

    public int RequesterId { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}
