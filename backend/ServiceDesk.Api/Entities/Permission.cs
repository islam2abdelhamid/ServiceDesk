namespace ServiceDesk.Api.Entities;

public class Permission
{
    public int Id { set; get; }
    public string Code { get; set; }
    public string? Description { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int RoleId { get; set; }
    public Role Role { get; set; }
}