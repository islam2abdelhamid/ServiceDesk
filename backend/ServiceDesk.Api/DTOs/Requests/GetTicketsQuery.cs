using System.ComponentModel.DataAnnotations;
using ServiceDesk.Api.Enums;

namespace ServiceDesk.Api.DTOs.Requests;
public class GetTicketsQuery
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;

    public TicketStatus? Status { get; set; }

    [MaxLength(200)]
    public string? Search { get; set; }
}