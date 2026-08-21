namespace TaskFlowApi.Util;

// Mirrors src/util/validate.ts. Request bodies are deserialized into DTOs whose
// fields are nullable (string?/double?), so "missing/wrong type" from the TS
// version becomes "null" here; these helpers still enforce the same rules and
// produce the same INVALID_FIELD error envelope.

public record ErrorDetail(string Code, string Message, object? Details);

public record ErrorEnvelope(ErrorDetail Error);

public class ValidationException : Exception
{
    public string Code { get; }
    public object? Details { get; }

    public ValidationException(string code, string message, object? details = null) : base(message)
    {
        Code = code;
        Details = details;
    }
}

public static class Validate
{
    public static ErrorEnvelope ErrorEnvelope(string code, string message, object? details = null)
        => new(new ErrorDetail(code, message, details));

    public static string RequireString(string? value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ValidationException("INVALID_FIELD", $"{field} must be a non-empty string", new { field });
        }
        return value;
    }

    public static string? OptionalString(string? value, string field) => value;

    public static double RequireNumber(double? value, string field)
    {
        if (value is null || double.IsNaN(value.Value))
        {
            throw new ValidationException("INVALID_FIELD", $"{field} must be a number", new { field });
        }
        return value.Value;
    }

    public static string RequireOneOf(string? value, string field, IReadOnlyList<string> allowed)
    {
        if (value is null || !allowed.Contains(value))
        {
            throw new ValidationException(
                "INVALID_FIELD",
                $"{field} must be one of: {string.Join(", ", allowed)}",
                new { field, allowed });
        }
        return value;
    }

    public static string RequireISODate(string? value, string field)
    {
        var str = RequireString(value, field);
        if (!DateTime.TryParse(str, System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.RoundtripKind, out _))
        {
            throw new ValidationException("INVALID_FIELD", $"{field} must be a valid ISO date string", new { field });
        }
        return str;
    }
}
