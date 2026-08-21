using TaskFlowApi.Auth;
using TaskFlowApi.Models;
using TaskFlowApi.Services;
using TaskFlowApi.Util;

namespace TaskFlowApi.Routes;

// Mirrors src/routes/tasks.ts. Every route here requires auth.
public static class TasksRoutes
{
    public static void MapTasksRoutes(this WebApplication app)
    {
        var group = app.MapGroup("/tasks").AddEndpointFilter(RequireAuth.Filter);

        group.MapGet("/", (HttpContext http, TaskService tasks, string? page, string? size, string? userId) =>
        {
            var pageNum = ParseIntOrDefault(page, "page", 1);
            var sizeNum = ParseIntOrDefault(size, "size", 10);
            var result = tasks.List(pageNum, sizeNum, userId, null);
            return Results.Ok(result);
        });

        group.MapGet("/{id}", (HttpContext http, TaskService tasks, string id) =>
        {
            var task = tasks.GetById(id);
            if (task is null)
            {
                return Results.Json(Validate.ErrorEnvelope("NOT_FOUND", "Task not found"), statusCode: 404);
            }
            var userId = RequireAuth.GetUserId(http);
            if (task.UserId != userId)
            {
                return Results.Json(Validate.ErrorEnvelope("FORBIDDEN", "Not your task"), statusCode: 403);
            }
            return Results.Ok(task);
        });

        group.MapPost("/", (HttpContext http, TaskService tasks, CreateTaskRequest body) =>
        {
            var userId = RequireAuth.GetUserId(http);
            var title = Validate.RequireString(body.Title, "title");
            var description = Validate.OptionalString(body.Description, "description") ?? "";
            var dueDate = Validate.RequireISODate(body.DueDate, "dueDate");
            var cost = body.Cost is null ? 0 : Validate.RequireNumber(body.Cost, "cost");

            var task = tasks.Create(userId, title, description, dueDate, cost);
            return Results.Json(task, statusCode: 201);
        });

        group.MapPatch("/{id}", (TaskService tasks, string id, UpdateTaskRequest body) =>
        {
            var existing = tasks.GetById(id);
            if (existing is null)
            {
                return Results.Json(Validate.ErrorEnvelope("NOT_FOUND", "Task not found"), statusCode: 404);
            }

            var title = body.Title is null ? null : Validate.RequireString(body.Title, "title");
            var description = body.Description is null ? null : Validate.OptionalString(body.Description, "description");
            var dueDate = body.DueDate is null ? null : Validate.RequireISODate(body.DueDate, "dueDate");
            double? cost = body.Cost is null ? null : Validate.RequireNumber(body.Cost, "cost");
            var status = body.Status is null ? null : Validate.RequireOneOf(body.Status, "status", new[] { "open", "in_progress", "done" });

            var updated = tasks.Update(id, title, description, dueDate, cost, status);
            return Results.Ok(updated);
        });

        group.MapPost("/{id}/complete", (HttpContext http, TaskService tasks, string id) =>
        {
            var existing = tasks.GetById(id);
            if (existing is null)
            {
                return Results.Json(Validate.ErrorEnvelope("NOT_FOUND", "Task not found"), statusCode: 404);
            }
            var userId = RequireAuth.GetUserId(http);
            if (existing.UserId != userId)
            {
                return Results.Json(Validate.ErrorEnvelope("FORBIDDEN", "Not your task"), statusCode: 403);
            }
            var completed = tasks.Complete(id);
            return Results.Ok(completed);
        });
    }

    private static int ParseIntOrDefault(string? value, string field, int fallback)
    {
        if (value is null) return fallback;
        if (!int.TryParse(value, out var parsed))
        {
            throw new ValidationException("INVALID_FIELD", $"{field} must be a number", new { field });
        }
        return parsed;
    }
}
