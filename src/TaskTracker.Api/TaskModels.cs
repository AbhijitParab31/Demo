namespace TaskTracker.Api;

/// <summary>A task as it is stored. All data in this demo is made up.</summary>
public sealed record TaskItem(int Id, string Title, DateOnly DueDate, bool Done);

/// <summary>A task as the API returns it, with IsOverdue worked out.</summary>
public sealed record TaskView(int Id, string Title, DateOnly DueDate, bool Done, bool IsOverdue);

/// <summary>What the page sends to add a task.</summary>
public sealed record NewTask(string? Title, DateOnly? DueDate);

/// <summary>The three numbers at the top of the page.</summary>
public sealed record TaskSummary(int Total, int Done, int Overdue);
