namespace ServiceDesk.Api.Entities;

public class Permission : BaseEntity
{
    /// <summary>Required, unique, max 50</summary>
    public required string Code { get; set; }
    /// <summary>Optional, max 256 </summary>
    public string? Description { get; set; }
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
}