// About this file:
// The business rules and the data, kept in memory (no database).
// - The constructor creates 6 sample tasks with due dates counted from today,
//   so the demo looks the same on any day.
// - Today() reads the date from the injected TimeProvider. Tests pass a fixed clock instead.
// - Methods that read or change the list use a lock, because web requests can arrive together.
// - IsOverdue holds the overdue rule; ToView adds IsOverdue to every task the API returns.
// - Added in later steps: GetById (step 3) and Complete (step 4).

namespace TaskTracker.Api;

/// <summary>Keeps the tasks in memory and holds the rules about them. No database needed.</summary>
public sealed class TaskService
{
    private readonly TimeProvider _time;
    private readonly List<TaskItem> _tasks;
    private readonly Lock _gate = new();

    public TaskService(TimeProvider time)
    {
        _time = time;
        var today = Today();
        _tasks =
        [
            new(1, "Prepare sprint demo", today.AddDays(-2), false),
            new(2, "Review pull request", today.AddDays(-1), false),
            new(3, "Update onboarding guide", today, false),
            new(4, "Book team lunch", today.AddDays(3), false),
            new(5, "Fix login timeout", today.AddDays(-5), true),
            new(6, "Plan next quarter", today.AddDays(10), false),
        ];
    }

    /// <summary>Today's date on this computer.</summary>
    public DateOnly Today() => DateOnly.FromDateTime(_time.GetLocalNow().DateTime);

    public IReadOnlyList<TaskView> GetAll()
    {
        lock (_gate)
        {
            return _tasks.OrderBy(t => t.DueDate).Select(ToView).ToList();
        }
    }

    /// <summary>Finds one task by its id. Returns null when there is none.</summary>
    public TaskView? GetById(int id)
    {
        lock (_gate)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            return task is null ? null : ToView(task);
        }
    }

    public TaskView Add(string title, DateOnly dueDate)
    {
        lock (_gate)
        {
            var task = new TaskItem(_tasks.Max(t => t.Id) + 1, title, dueDate, false);
            _tasks.Add(task);
            return ToView(task);
        }
    }

    /// <summary>Marks a task as done. Returns null when there is no such task.</summary>
    public TaskView? Complete(int id)
    {
        lock (_gate)
        {
            var index = _tasks.FindIndex(t => t.Id == id);
            if (index < 0)
            {
                return null;
            }

            _tasks[index] = _tasks[index] with { Done = true };
            return ToView(_tasks[index]);
        }
    }

    public TaskSummary GetSummary()
    {
        var all = GetAll();
        return new TaskSummary(all.Count, all.Count(t => t.Done), all.Count(t => t.IsOverdue));
    }

    /// <summary>A task is overdue when it is not done and its due date is before today.</summary>
    public bool IsOverdue(TaskItem task) => !task.Done && task.DueDate < Today();

    private TaskView ToView(TaskItem task) =>
        new(task.Id, task.Title, task.DueDate, task.Done, IsOverdue(task));
}
