using System.ComponentModel.DataAnnotations;

namespace ServiceDesk.Api.DTOs.Requests;
public class UpdateTicketDto
{
    [MaxLength(200)]
    public string? Title { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }
}