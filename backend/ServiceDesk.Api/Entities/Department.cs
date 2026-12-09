namespace ServiceDesk.Api.Entities;

public class Department : BaseEntity
{

    /// <summary>Required, unique, max 100 characters.</summary>
    public required string Name { get; set; }

    /// <summary>Optional, max 256.</summary>
    public string? Description { get; set; }

    /// <summary>Defaults to false.</summary>
    public bool IsActive { get; set; }

    public ICollection<User> Users { get; set; } = [];
}
