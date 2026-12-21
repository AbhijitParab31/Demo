<!-- About this file: Repo-wide instructions. Copilot adds this text to every chat request in this repo. Keep it short: rules, plus pointers to example files to copy. -->

# Copilot instructions: Task tracker demo

A training app with made-up data. A .NET 10 minimal API in `src/TaskTracker.Api`
and a React + TypeScript page in `web/` that calls it.

## Rules for every change
- Keep changes small. Change only what the task needs.
- Every change comes with tests: xUnit for .NET, Vitest and Testing Library for React.
- Run `dotnet test TaskTracker.slnx` for .NET changes and `npm test` in `web/` for React changes.
- No new NuGet or npm packages without asking first.
- No secrets, keys or personal data in code, settings, prompts or logs.
- Never commit, push or merge. A person reviews every change.

## Files to copy
- .NET endpoint: `src/TaskTracker.Api/TaskEndpoints.cs`, tests in `tests/TaskTracker.Tests/TaskApiTests.cs`
- React component: `web/src/components/TaskList.tsx`, test in `web/src/__tests__/TaskList.test.tsx`
