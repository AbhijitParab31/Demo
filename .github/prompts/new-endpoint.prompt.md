---
agent: 'agent'
description: 'Add an API endpoint the way this repo does it, with tests'
---
Add this endpoint: ${input:endpoint:POST /api/tasks/:id/complete}

What it does: ${input:purpose:marks the task as done and returns it, or 404 if there is no such task}

Follow these files:
- [TaskEndpoints.cs](../../src/TaskTracker.Api/TaskEndpoints.cs)
- [TaskService.cs](../../src/TaskTracker.Api/TaskService.cs)
- [TaskApiTests.cs](../../tests/TaskTracker.Tests/TaskApiTests.cs)

1. List your assumptions first.
2. Write failing xUnit tests in TaskApiTests.cs.
3. Add the service method and the endpoint.
4. Run `dotnet test TaskTracker.slnx` and show the result.
