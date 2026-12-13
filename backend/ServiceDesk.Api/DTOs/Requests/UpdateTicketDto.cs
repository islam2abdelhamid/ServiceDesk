using System.ComponentModel.DataAnnotations;

namespace ServiceDesk.Api.DTOs.Requests;

/// <summary>
/// Partial update (PATCH): a field that is null or left out keeps its current value.
/// A field that is sent can't be blank.
/// </summary>
public class UpdateTicketDto : IValidatableObject
{
    [MaxLength(200)]
    public string? Title { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Title is not null && string.IsNullOrWhiteSpace(Title))
            yield return new ValidationResult("Title can't be empty.", [nameof(Title)]);

        if (Description is not null && string.IsNullOrWhiteSpace(Description))
            yield return new ValidationResult("Description can't be empty.", [nameof(Description)]);
    }
}
