// About this file:
// Unit tests: they call TaskService directly, with a fixed clock (today = 10 March 2026),
// so the results don't depend on the day the tests run.

using TaskTracker.Api;

namespace TaskTracker.Tests;

// Written by the test-writer agent in step 4, then checked by a person.
public sealed class TaskServiceTests
{
    // In these tests "today" is always 10 March 2026.
    private static readonly DateOnly Today = new(2026, 3, 10);
    private readonly TaskService _service = new(new FixedTime(new DateTimeOffset(2026, 3, 10, 12, 0, 0, TimeSpan.Zero)));

    [Fact]
    public void Add_gives_the_new_task_the_next_id()
    {
        var task = _service.Add("Write release notes", Today.AddDays(5));

        Assert.Equal(7, task.Id);
    }

    [Fact]
    public void Task_due_yesterday_and_not_done_is_overdue()
    {
        var task = new TaskItem(1, "Review pull request", Today.AddDays(-1), Done: false);

        Assert.True(_service.IsOverdue(task));
    }

    [Fact]
    public void Done_task_is_never_overdue()
    {
        var task = new TaskItem(1, "Fix login timeout", Today.AddDays(-5), Done: true);

        Assert.False(_service.IsOverdue(task));
    }

    [Fact]
    public void Summary_counts_the_done_tasks()
    {
        Assert.Equal(1, _service.GetSummary().Done);
    }

    [Fact]
    public void GetById_returns_null_for_an_unknown_id()
    {
        Assert.Null(_service.GetById(999));
    }

    // Added for specs/fix-overdue, task T1. It failed until IsOverdue was fixed in task T2.
    [Fact]
    public void Task_due_today_is_not_overdue()
    {
        var task = new TaskItem(3, "Update onboarding guide", Today, Done: false);

        Assert.False(_service.IsOverdue(task));
    }
}
