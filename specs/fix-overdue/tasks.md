<!-- About this file: The spec's work broken into small tasks. /implement-task does one at a time and ticks it. -->

# Tasks

Each task: test first, then the smallest change, then stop for a review.

- [ ] **T1 Test first.** Add `Task_due_today_is_not_overdue` to `TaskServiceTests.cs`.
      Run `dotnet test TaskTracker.slnx`: the new test fails, every other test passes.
- [ ] **T2 Fix.** Change only `TaskService.IsOverdue` until every test passes.
- [ ] **T3 Check.** Restart the API. The page shows Overdue 2, and "Update onboarding guide" is Open.
