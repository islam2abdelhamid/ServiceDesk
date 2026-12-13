using System.Reflection;

namespace ServiceDesk.Api.Common;

public static class PermissionCodes
{
    public const string CreateTicket = "CreateTicket";
    public const string ViewTicket = "ViewTicket";
    public const string ListTickets = "ListTickets";
    public const string UpdateTicket = "UpdateTicket";
    public const string DeleteTicket = "DeleteTicket";


    public static IEnumerable<string> GetAll()
    {
        return typeof(PermissionCodes)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue()!);
    }
}