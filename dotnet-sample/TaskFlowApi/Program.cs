using System.Text.Json.Serialization;
using TaskFlowApi.Repo;
using TaskFlowApi.Routes;
using TaskFlowApi.Services;
using TaskFlowApi.Util;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

builder.Services.AddSingleton<TaskRepo>();
builder.Services.AddScoped<TaskService>();
builder.Services.AddScoped<UserService>();

var app = builder.Build();

// Global error handling: ValidationException -> 400 with the shared error
// envelope, anything else -> 500. Mirrors the Express error-handling
// middleware at the bottom of src/index.ts.
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (ValidationException ex)
    {
        context.Response.StatusCode = 400;
        await context.Response.WriteAsJsonAsync(Validate.ErrorEnvelope(ex.Code, ex.Message, ex.Details));
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine(ex);
        context.Response.StatusCode = 500;
        await context.Response.WriteAsJsonAsync(Validate.ErrorEnvelope("INTERNAL_ERROR", "Something went wrong"));
    }
});

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapTasksRoutes();
app.MapUsersRoutes();

app.MapFallback(() => Results.Json(
    Validate.ErrorEnvelope("NOT_FOUND", "Route not found"),
    statusCode: 404));

app.Run();

// Exposed for WebApplicationFactory<Program> in the test project.
public partial class Program { }
