namespace TaskFlowApi.Models;

// Request bodies. Fields are nullable so a missing/wrong-type JSON value
// comes through as null and gets caught by the Validate.* helpers, mirroring
// the "unknown" body handling in the TS version.

public class CreateTaskRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? DueDate { get; set; }
    public double? Cost { get; set; }
}

public class UpdateTaskRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? DueDate { get; set; }
    public double? Cost { get; set; }
    public string? Status { get; set; }
}

public class CreateUserRequest
{
    public string? Name { get; set; }
    public string? Email { get; set; }
}

public class UpdateUserRequest
{
    public string? Name { get; set; }
    public string? Email { get; set; }
}
