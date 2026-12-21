// About this file:
// Start-up file: builds and runs the web API.
// 1. Registers two services: TimeProvider.System (the real clock) and TaskService (one shared
//    instance, so the tasks stay in memory while the API runs).
// 2. Maps the /api/tasks endpoints (see TaskEndpoints.cs).
// 3. Runs on http://localhost:5080 (set in Properties/launchSettings.json).
// Restarting the API resets the tasks to the sample data.

using TaskTracker.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<TaskService>();

var app = builder.Build();

app.MapTaskEndpoints();

app.Run();

// Lets the tests start the API in memory.
public partial class Program { }
