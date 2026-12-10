namespace ServiceDesk.Api.Common;

/// <summary>Helpers for keeping personal data out of logs.</summary>
public static class LogMasking
{
    /// <summary>
    /// Masks an email for logging, keeping enough to correlate entries:
    /// "john.doe@example.com" → "j***@example.com".
    /// </summary>
    public static string Email(string? email)
    {
        if (string.IsNullOrWhiteSpace(email)) return "(empty)";

        var trimmed = email.Trim();
        var at = trimmed.IndexOf('@');

        return at <= 0
            ? "***"
            : $"{trimmed[0]}***{trimmed[at..]}";
    }
}
