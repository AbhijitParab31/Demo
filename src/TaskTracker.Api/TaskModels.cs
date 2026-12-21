// About this file:
// The data shapes, as C# records (small classes that hold values and compare by value).
// - TaskItem: a task as it is stored.
// - TaskView: a task as the API returns it, with IsOverdue worked out.
// - NewTask: what the page sends to add a task. Both fields can be null, so the endpoint
//   can report which one is missing instead of failing.
// - TaskSummary: the three numbers at the top of the page.

namespace TaskTracker.Api;

/// <summary>A task as it is stored. All data in this demo is made up.</summary>
public sealed record TaskItem(int Id, string Title, DateOnly DueDate, bool Done);

/// <summary>A task as the API returns it, with IsOverdue worked out.</summary>
public sealed record TaskView(int Id, string Title, DateOnly DueDate, bool Done, bool IsOverdue);

/// <summary>What the page sends to add a task.</summary>
public sealed record NewTask(string? Title, DateOnly? DueDate);

/// <summary>The three numbers at the top of the page.</summary>
public sealed record TaskSummary(int Total, int Done, int Overdue);
