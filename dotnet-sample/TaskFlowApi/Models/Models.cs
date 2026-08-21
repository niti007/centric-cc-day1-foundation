using System.Text.Json.Serialization;

namespace TaskFlowApi.Models;

public class TaskItem
{
    public required string Id { get; set; }
    public required string UserId { get; set; }
    public required string Title { get; set; }
    public string Description { get; set; } = "";
    public required string Status { get; set; } // open | in_progress | done
    public required string DueDate { get; set; }
    public double Cost { get; set; }
    public required string CreatedAt { get; set; }
}

public class User
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
}

public record Page<T>(
    IReadOnlyList<T> Items,
    [property: JsonPropertyName("page")] int PageNumber,
    int Size,
    int Total);
