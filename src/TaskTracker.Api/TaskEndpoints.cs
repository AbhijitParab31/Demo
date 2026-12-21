// About this file:
// The HTTP layer: maps the routes under /api/tasks to TaskService methods, and nothing more.
// - MapTaskEndpoints lists every route and the method that handles it.
// - Each method returns TypedResults, which fixes the HTTP status and body type and keeps tests simple.
// - Create checks the input: 400 ValidationProblem naming the missing fields,
//   or 201 Created with the new task.

using Microsoft.AspNetCore.Http.HttpResults;

namespace TaskTracker.Api;

/// <summary>The /api/tasks endpoints. Copy this file's shape for new endpoints.</summary>
public static class TaskEndpoints
{
    public static IEndpointRouteBuilder MapTaskEndpoints(this IEndpointRouteBuilder app)
    {
        var tasks = app.MapGroup("/api/tasks").WithTags("Tasks");
        tasks.MapGet("/", GetAll);
        tasks.MapGet("/summary", GetSummary);
        tasks.MapGet("/{id:int}", GetById);
        tasks.MapPost("/", Create);
        tasks.MapPost("/{id:int}/complete", Complete);
        return app;
    }

    internal static Ok<IReadOnlyList<TaskView>> GetAll(TaskService service) =>
        TypedResults.Ok(service.GetAll());

    internal static Ok<TaskSummary> GetSummary(TaskService service) =>
        TypedResults.Ok(service.GetSummary());

    internal static Results<Ok<TaskView>, NotFound> GetById(int id, TaskService service) =>
        service.GetById(id) is { } task ? TypedResults.Ok(task) : TypedResults.NotFound();

    internal static Results<Ok<TaskView>, NotFound> Complete(int id, TaskService service) =>
        service.Complete(id) is { } task ? TypedResults.Ok(task) : TypedResults.NotFound();

    internal static Results<Created<TaskView>, ValidationProblem> Create(NewTask input, TaskService service)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(input.Title))
        {
            errors["title"] = ["Title is required."];
        }

        if (input.DueDate is null)
        {
            errors["dueDate"] = ["Due date is required."];
        }

        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors);
        }

        var task = service.Add(input.Title!.Trim(), input.DueDate!.Value);
        return TypedResults.Created($"/api/tasks/{task.Id}", task);
    }
}
