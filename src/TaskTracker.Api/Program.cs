using TaskTracker.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<TaskService>();

var app = builder.Build();

app.MapTaskEndpoints();

app.Run();

// Lets the tests start the API in memory.
public partial class Program { }
