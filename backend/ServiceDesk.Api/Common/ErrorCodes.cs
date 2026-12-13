namespace ServiceDesk.Api.Common;

public static class ErrorCodes
{
    public const string InvalidCredentials =
        "INVALID_CREDENTIALS";

    public const string EmailAlreadyExists =
        "EMAIL_ALREADY_EXISTS";

    public const string DepartmentNotFound =
        "DEPARTMENT_NOT_FOUND";

    public const string DepartmentInactive =
        "DEPARTMENT_INACTIVE";

    public const string UserNotFound = "USER_NOT_FOUND";

    public const string TicketNotFound = "TICKET_NOT_FOUND";
}