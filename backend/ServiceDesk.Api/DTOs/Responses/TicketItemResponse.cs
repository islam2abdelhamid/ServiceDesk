using ServiceDesk.Api.Enums;

namespace ServiceDesk.Api.DTOs.Responses;
public class TicketItemResponse
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public string Description { get; set; }
    public string DepartmentName { get; set; }
    public TicketStatus Status { get; set; }
    public int RequesterId { get; set; }
    public required string RequesterName { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}