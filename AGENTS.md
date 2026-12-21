<!-- About this file: How to build, test and run this repo, written for AI agents. Copilot and other AI tools read AGENTS.md. -->

# AGENTS.md

How to build, test and run this repository. Read by Copilot and other AI tools.

## Build and test
- .NET: `dotnet build TaskTracker.slnx`, then `dotnet test TaskTracker.slnx`
- React: `npm install` once inside `web/`, then `npm test`

## Run
- API: `dotnet run --project src/TaskTracker.Api` (http://localhost:5080)
- Page: `npm run dev` inside `web/` (http://localhost:5173)
- In VS Code: Terminal > Run Task > "Start demo (API + page)"

## Where things live
- `src/TaskTracker.Api`: `TaskEndpoints.cs` (HTTP), `TaskService.cs` (rules and data), `TaskModels.cs` (records)
- `tests/TaskTracker.Tests`: xUnit tests
- `web/src`: `api.ts` (API calls), `App.tsx`, `components/`, `__tests__/`
