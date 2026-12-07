namespace ServiceDesk.Api.Entities;

public class Department
{
    public Guid Id { get; set; }

    /// <summary>Required, unique, max 100 characters.</summary>
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    /// <summary>Defaults to false.</summary>
    public bool IsActive { get; set; }

    /// <summary>Set by the database when the row is inserted.</summary>
    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public DateTimeOffset? DeletedAt { get; set; }
}
