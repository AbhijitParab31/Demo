---
agent: 'agent'
description: 'Do one task from a spec, test first, then stop'
---
Do task ${input:task:T1} from the spec folder ${input:spec:specs/fix-overdue}.

Read `spec.md` and `tasks.md` in that folder first.

1. Do only this task. Write the test before the code.
2. Make the smallest change that does it. Follow the repo instructions.
3. Run the tests (`dotnet test TaskTracker.slnx` or `npm test` in `web/`) and show the result.
4. Tick the task in `tasks.md`, then stop. Do not start the next task.

Respect the spec's "Must not change" list. If the spec is unclear, ask instead of guessing.
