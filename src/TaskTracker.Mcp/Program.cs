// About this file:
// Start-up file of the MCP server. VS Code starts it when you click Start in .vscode/mcp.json.
// - WithStdioServerTransport: talk to Copilot over stdin/stdout.
// - WithToolsFromAssembly: publish every [McpServerTool] method in this project (see TaskTools.cs).

// A small MCP server in C#. Copilot starts this program and talks to it over
// stdin/stdout (the "stdio" transport), so all logging must go to stderr.
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace);

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();
