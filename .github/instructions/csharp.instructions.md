---
applyTo: '**/*.cs'
---
# C# rules
- Business rules live in `TaskService`. Endpoints only turn an HTTP call into a service call.
- Endpoints return `TypedResults`, for example `Results<Ok<TaskView>, NotFound>`.
- Bad input returns a `ValidationProblem` (HTTP 400), never an exception.
- Use records for data shapes. Nullable reference types stay on.
- Get today's date from the injected `TimeProvider`, never from `DateTime.Now`.
- Test names describe the behaviour, for example `Get_unknown_task_returns_404`.
