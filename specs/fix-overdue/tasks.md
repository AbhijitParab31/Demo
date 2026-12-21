<!-- About this file: The spec's work broken into small tasks. /implement-task does one at a time and ticks it. -->

# Tasks

Each task: test first, then the smallest change, then stop for a review.

- [x] **T1 Test first.** `Task_due_today_is_not_overdue` added to `TaskServiceTests.cs`. It failed.
- [x] **T2 Fix.** `TaskService.IsOverdue` now uses `<` instead of `<=`. Every test passes.
- [x] **T3 Check.** The page shows Overdue 2, and "Update onboarding guide" is Open.
