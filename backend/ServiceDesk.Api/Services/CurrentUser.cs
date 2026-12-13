using System.Security.Claims;
using ServiceDesk.Api.Interfaces;

namespace ServiceDesk.Api.Services;

public class CurrentUser(
    IHttpContextAccessor httpContextAccessor
) : ICurrentUser
{
    private ClaimsPrincipal? User =>
        httpContextAccessor.HttpContext?.User;

    public int? Id =>
        int.TryParse(
            User?.FindFirstValue(ClaimTypes.NameIdentifier),
            out var id
        ) ? id : null;

    public int? DepartmentId =>
        int.TryParse(
            User?.FindFirstValue("department_id"),
            out var id
        ) ? id : null;

    public string? Email =>
        User?.FindFirstValue(ClaimTypes.Email);

    public string? Role =>
        User?.FindFirstValue(ClaimTypes.Role);

    public bool IsAuthenticated =>
        User?.Identity?.IsAuthenticated ?? false;

    public IEnumerable<string> Permissions =>
        User?.FindAll("permission")
            .Select(c => c.Value) ?? [];

    public bool IsAdmin => Role == "Admin";

    public bool HasPermission(string permission) =>
        User?.HasClaim("permission", permission) ?? false;
}