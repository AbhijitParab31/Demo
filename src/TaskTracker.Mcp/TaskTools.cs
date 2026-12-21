// About this file:
// The tools Copilot can call through MCP.
// - [McpServerToolType] marks the class that holds tools; each [McpServerTool] method is one tool.
// - [Description] text tells Copilot what the tool does and when to use it.
// - ReadOnly = true tells Copilot the tool changes nothing.
// - list_tasks reads the running API (start it first); get_today returns this PC's date.

using System.ComponentModel;
using ModelContextProtocol.Server;

namespace TaskTracker.Mcp;

/// <summary>
/// Read-only tools Copilot can call in Agent mode. They read the running Task tracker API,
/// so start the API first. Each description tells Copilot when to use the tool.
/// </summary>
[McpServerToolType]
public static class TaskTools
{
    private static readonly HttpClient Api = new() { BaseAddress = new Uri("http://localhost:5080") };

    [McpServerTool(Name = "list_tasks", ReadOnly = true)]
    [Description("Lists every task in the running Task tracker app, as JSON with id, title, dueDate, done and isOverdue.")]
    public static async Task<string> ListTasks()
    {
        try
        {
            return await Api.GetStringAsync("/api/tasks");
        }
        catch (HttpRequestException)
        {
            return "The Task tracker API is not running. Start it on http://localhost:5080 first.";
        }
    }

    [McpServerTool(Name = "get_today", ReadOnly = true)]
    [Description("Returns today's date on this computer, as YYYY-MM-DD.")]
    public static string GetToday() => DateOnly.FromDateTime(DateTime.Now).ToString("yyyy-MM-dd");
}
