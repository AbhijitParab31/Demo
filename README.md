# GitHub Copilot demo: Task tracker

A small app for showing GitHub Copilot step by step: a **.NET 10 API** and a **React page** that list tasks with due dates.

The app has one bug on purpose. A task that is due **today** shows as **Overdue**, so the page says **Overdue 3** when the right answer is **2**. The demo finds this bug with Copilot and fixes it.

Each step of the demo is a **branch** (`step-1` to `step-7`). You switch steps with two clicks in VS Code: no scripts, no command line needed.

---

## 1. One-time setup (about 10 minutes)

**You need:** VS Code with GitHub Copilot Chat (signed in), Git, the .NET 10 SDK and Node.js 20 or newer.

1. **Get the code.** In VS Code press **Ctrl+Shift+P**, type **Git: Clone**, and paste:
   `https://github.com/AbhijitParab31/Demo.git`
   Pick a folder (for example `C:\demo`), then click **Open**. If VS Code asks you to sign in to GitHub, do so.
2. If VS Code asks **Do you trust the authors?**, click **Yes**.
3. **Install the page's packages.** Menu **Terminal > Run Task > Install web packages (first time only)**. Wait for it to finish (1 to 3 minutes).

> Terminals in this folder open as **Command Prompt**, not PowerShell, because many office PCs block PowerShell scripts.

## 2. Run the app

1. Menu **Terminal > Run Task > Start demo (API + page)**.
2. Two terminals open: one for the API, one for the page. Your browser opens **http://localhost:5173**.
3. If the page says *Can't load the tasks*, the API is still starting. Wait 10 seconds and click **Try again**.

To stop: click the bin icon on each of the two terminals.

To run every test: **Terminal > Run Task > Run all tests**.

## 3. Switch to a step

1. **Throw away demo edits** (if you made any): open **Source Control** (Ctrl+Shift+G), point at **Changes**, click the **Discard All Changes** arrow, and confirm.
2. **Click the branch name** at the bottom-left of VS Code (it shows `main` at first).
3. Pick the step:
   - the first time, pick **origin/step-3** (under *remote branches*);
   - after that, pick **step-3**.
4. **Restart the API:** **Terminal > Run Task > Start the API**, then click **Restart Task**. Reload the browser page.

`main` is the finished app, the same as `step-7`.

## 4. The seven steps

| Branch | What's new | The page shows | .NET tests | React tests |
| --- | --- | --- | --- | --- |
| `step-1` | The app, with the bug | **Overdue 3**; "Update onboarding guide" (due today) is Overdue | 3 | 6 |
| `step-2` | Instructions files and `AGENTS.md` | Same | 3 | 6 |
| `step-3` | Prompt files, and the result of step 2 (`GET /api/tasks/{id}`) | Same | 5 | 6 |
| `step-4` | Custom agents and a hook, and the result of step 3 (**Mark done** button) | A **Mark done** button on each open task | 7 | 7 |
| `step-5` | An MCP server in C#, and the tests written in step 4 | Same as step 4 | 12 | 7 |
| `step-6` | A spec to fix the bug | Same as step 4 | 12 | 7 |
| `step-7` | The bug fixed (the result of step 6) | **Overdue 2**; "Update onboarding guide" is Open | 13 | 7 |

Each step already holds the **result** of the previous step's live demo. If a live demo goes wrong, switch to the next step and show the result.

## 5. What to do in each step

Copilot Chat has a picker at the bottom of the chat box: **Ask**, **Agent**, and your custom agents. Copy the prompts below as they are.

### Step 1 · The app

Show the page. Point at **Overdue 3** and at "Update onboarding guide": it is due **today**, yet it says Overdue. Ask the audience: *is that right?*

### Step 2 · Instructions

Open `.github/copilot-instructions.md`, then the two files in `.github/instructions/`, then `AGENTS.md`.
The first file always applies. A file with `applyTo` applies only to matching files (`**/*.cs`, `web/**`).

In **Ask** mode:

```
What are the coding rules in this repo? Answer in five bullets.
```

Click **References** under the answer: it used your files. Now open `src/TaskTracker.Api/TaskEndpoints.cs` and ask:

```
Which coding rules apply when I change this file? Answer in five bullets.
```

The C# rules appear too (TypedResults, ValidationProblem, TimeProvider).

In **Agent** mode, a five-part prompt (context, goal, limits, example, check):

```
Context: #file:src/TaskTracker.Api/TaskEndpoints.cs
Goal: GET /api/tasks/{id} returns 200 with the task, or 404
Limits: TypedResults, no new packages
Example: follow GET /api/tasks and its tests
Check: list your assumptions first, then write failing xUnit tests
```

Click **Allow** when Copilot asks to run the tests. Step 3 holds this result.

### Step 3 · Prompt files

Open `.github/prompts/new-endpoint.prompt.md`. Each `${input:name:default}` becomes a question with a default answer.

In **Agent** mode type `/new-endpoint` and accept the defaults. Copilot adds `POST /api/tasks/:id/complete` with tests.

Then type `/explain-code` and accept the default. It explains `GET /api/tasks/summary` and usually lists `<=` in `IsOverdue` as a risk.

### Step 4 · Custom agents and a hook

Open `.github/agents/test-writer.agent.md`: its tools, its rules, and the **handoff** button to the reviewer.

Pick **test-writer** in the chat picker:

```
Write unit tests for TaskService.
```

It lists behaviours first, writes tests, runs them, and reports that **a task due today is marked overdue**. It does not fix the code: its rules forbid it.

Pick **reviewer**:

```
Review src/TaskTracker.Api/TaskEndpoints.cs.
```

It returns a table of findings and changes nothing.

Open `.github/hooks/safety.json`: one hook stops an agent from running `git push` or `git merge`, the other tidies C# formatting after each edit. Hooks are a preview feature; if they don't run on your PC, explaining the file is enough.

### Step 5 · MCP

1. Start the app (section 2). The MCP server reads the running API.
2. Open `.vscode/mcp.json` and click **Start** above `tasks`.
3. In **Agent** mode:

```
Use the tasks tools. Get today's date and the list of tasks. Which tasks are really overdue? Compare with the isOverdue values the app returns.
```

Click **Allow** for each tool call. Copilot finds that "Update onboarding guide" is due today, so it is not overdue, but the app says it is.

Optional: click **Start** above `microsoft-learn` and ask:

```
Using Microsoft Learn, what is TimeProvider in .NET and why use it in tests? Three bullets with links.
```

### Step 6 · A spec

Open `specs/fix-overdue/spec.md` (what changes, what must not) and `tasks.md` (small steps).

In **Agent** mode type `/implement-task` and accept **T1**. Copilot adds a failing test and stops. Run `/implement-task` again with **T2**: Copilot changes one character (`<=` to `<`) and all tests pass. Step 7 holds this result.

### Step 7 · Fixed

Restart the API and reload the page: **Overdue 2**, and "Update onboarding guide" is **Open**.

Recap: the bug was **seen** on the page (step 1), **explained** by a prompt file (step 3), **reported** by an agent (step 4), **confirmed** through MCP (step 5), and **fixed** from a spec, test first (steps 6 and 7).

## 6. If something goes wrong

| What you see | What to do |
| --- | --- |
| *npm.ps1 cannot be loaded* or *running scripts is disabled* | The terminal is PowerShell. Use **Terminal > Run Task** instead, or open a **Command Prompt** terminal (arrow next to **+** in the Terminal panel). |
| The page says *Can't load the tasks* | The API isn't running yet. Wait, then click **Try again**. |
| *address already in use* for port 5080 | The API is already running in another terminal. Close the old terminal and start again. |
| NuGet or npm download errors | The PC can't reach nuget.org or the npm registry. Ask IT for the company package feed or proxy settings. |
| The branch picker doesn't show `origin/step-...` | Click **...** in Source Control, then **Fetch**. Try the picker again. |
| *Your local changes would be overwritten* when switching | Discard the changes first (section 3, point 1). |
| `/new-endpoint` or the custom agents don't appear | Press Ctrl+Shift+P and run **Developer: Reload Window**. |
| *Run all tests* fails with a "file is being used by another process" error | The `tasks` MCP server is running. Click **Stop** above `tasks` in `.vscode/mcp.json`, run the tests, then start it again. |
| The `tasks` MCP server won't start | Stop it, run **Terminal > Run Task > Run all tests** to see build errors, then start it again. If it says the API is not running, start the app first. |

All data in this repository is made up. No secrets are stored anywhere in it.
