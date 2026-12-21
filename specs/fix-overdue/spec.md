<!-- About this file: A spec for a change to existing code (brownfield): what the code does today, what changes, and what must not change. /implement-task reads it. -->

# Spec: a task due today is not overdue

A change to existing code (brownfield), so it starts with what the code does today.

## Today (as-is)
- `TaskService.IsOverdue` says a task is overdue when it is not done and `DueDate <= today`.
- So a task due **today** shows as Overdue, and the summary counts it.
- With the sample tasks the page shows **Overdue 3**. It should show **2**.

## The change
- MODIFIED: a task is overdue only when it is not done and its due date is **before** today.

## Acceptance criteria
- WHEN a task is due today, it SHALL NOT be overdue.
- WHEN a task was due yesterday and is not done, it SHALL be overdue.
- WHEN a task is done, it SHALL NOT be overdue, whatever its due date.

## Must not change
- The API routes and the fields they return.
- Every existing test.
- No new packages.
