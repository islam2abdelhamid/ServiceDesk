namespace ServiceDesk.Api.Interfaces;
public interface ICurrentUser
{
    int? Id { get; }
    int? DepartmentId { get; }
    string? Email { get; }
    string? Role { get; }
    bool IsAuthenticated { get; }
    bool IsAdmin { get; }
    IEnumerable<string> Permissions { get; }

    bool HasPermission(string permission);
}