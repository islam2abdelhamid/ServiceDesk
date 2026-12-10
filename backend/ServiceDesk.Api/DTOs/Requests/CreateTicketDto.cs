using System.ComponentModel.DataAnnotations;

namespace ServiceDesk.Api.DTOs.Requests;
public class CreateTicketDto
{
    [Required]
    [MaxLength(200)]
    public required string Title { get; set; }

    [Required]
    [MaxLength(500)]
    public required string Description { get; set; }
}