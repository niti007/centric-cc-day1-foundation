using TaskFlowApi.Models;
using TaskFlowApi.Services;
using TaskFlowApi.Util;

namespace TaskFlowApi.Routes;

// Mirrors src/routes/users.ts. No auth required, matching the TS version.
public static class UsersRoutes
{
    public static void MapUsersRoutes(this WebApplication app)
    {
        var group = app.MapGroup("/users");

        group.MapGet("/", (UserService users) => Results.Ok(new { items = users.List() }));

        group.MapGet("/{id}", (UserService users, string id) =>
        {
            var user = users.GetById(id);
            return user is null
                ? Results.Json(Validate.ErrorEnvelope("NOT_FOUND", "User not found"), statusCode: 404)
                : Results.Ok(user);
        });

        group.MapPost("/", (UserService users, CreateUserRequest body) =>
        {
            var name = Validate.RequireString(body.Name, "name");
            var email = Validate.RequireString(body.Email, "email");
            var user = users.Create(name, email);
            return Results.Json(user, statusCode: 201);
        });

        group.MapPatch("/{id}", (UserService users, string id, UpdateUserRequest body) =>
        {
            var existing = users.GetById(id);
            if (existing is null)
            {
                return Results.Json(Validate.ErrorEnvelope("NOT_FOUND", "User not found"), statusCode: 404);
            }
            var name = body.Name is null ? null : Validate.RequireString(body.Name, "name");
            var email = body.Email is null ? null : Validate.RequireString(body.Email, "email");
            var updated = users.Update(id, name, email);
            return Results.Ok(updated);
        });

        group.MapDelete("/{id}", (UserService users, string id) =>
        {
            var existing = users.GetById(id);
            if (existing is null)
            {
                return Results.Json(Validate.ErrorEnvelope("NOT_FOUND", "User not found"), statusCode: 404);
            }
            users.Remove(id);
            return Results.NoContent();
        });
    }
}
