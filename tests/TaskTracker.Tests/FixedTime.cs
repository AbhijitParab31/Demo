// About this file:
// Test helper: a clock stopped at one moment. Tests pass it to TaskService instead of the
// real clock, so 'today' is always the same date.

namespace TaskTracker.Tests;

/// <summary>A clock that always says the same time, so tests about "today" give the same result every day.</summary>
public sealed class FixedTime(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;

    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}
