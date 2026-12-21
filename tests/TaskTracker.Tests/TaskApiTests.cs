// About this file:
// API tests: each test sends a real HTTP request to the API running in memory
// (WebApplicationFactory) and checks one result, such as the status code or the data.
// IClassFixture shares one in-memory API between the tests in this class.

using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using TaskTracker.Api;

namespace TaskTracker.Tests;

// The "copy this" test style: call the API in memory, check one behaviour per test.
public sealed class TaskApiTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Get_tasks_returns_the_sample_tasks()
    {
        var tasks = await _client.GetFromJsonAsync<List<TaskView>>("/api/tasks");

        Assert.NotNull(tasks);
        Assert.Contains(tasks, t => t.Title == "Update onboarding guide");
    }

    [Fact]
    public async Task Post_task_returns_201_with_the_new_task()
    {
        var response = await _client.PostAsJsonAsync("/api/tasks", new { title = "Write release notes", dueDate = "2026-12-31" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var task = await response.Content.ReadFromJsonAsync<TaskView>();
        Assert.NotNull(task);
        Assert.Equal("Write release notes", task.Title);
    }

    [Fact]
    public async Task Post_task_without_title_returns_400()
    {
        var response = await _client.PostAsJsonAsync("/api/tasks", new { title = " ", dueDate = "2026-12-31" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_task_by_id_returns_the_task()
    {
        var task = await _client.GetFromJsonAsync<TaskView>("/api/tasks/3");

        Assert.NotNull(task);
        Assert.Equal("Update onboarding guide", task.Title);
    }

    [Fact]
    public async Task Get_unknown_task_returns_404()
    {
        var response = await _client.GetAsync("/api/tasks/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Complete_marks_the_task_done()
    {
        var response = await _client.PostAsync("/api/tasks/4/complete", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var task = await response.Content.ReadFromJsonAsync<TaskView>();
        Assert.NotNull(task);
        Assert.True(task.Done);
    }

    [Fact]
    public async Task Complete_unknown_task_returns_404()
    {
        var response = await _client.PostAsync("/api/tasks/999/complete", null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
