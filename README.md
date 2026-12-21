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

## 2. The seven steps at a glance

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

The exact clicks and the expected results for every step are in section 3.

## 3. Run the demo, step by step

Every step below is complete on its own: **switch**, **restart**, **check**, **test**, then the **Copilot demo**. Do them in order.

### Before step 1 (once per session)

1. In VS Code, open the `Demo` folder.
2. Menu **Terminal > Run Task > Start demo (API + page)**.
3. Wait until the terminal named **Start the API** shows `Now listening on: http://localhost:5080`.
4. The browser opens **http://localhost:5173**. If it shows *Can't load the tasks*, click **Try again**.

The **Start the web page** terminal stays running for the whole session. You never restart it.

---

### Step 1 · The app with the bug

**Switch**
1. Click the branch name at the **bottom-left** of VS Code.
2. Pick **origin/step-1** (the first time) or **step-1** (after that).
3. If VS Code asks about changes, click **Discard** or **Force Checkout**.

**Restart the API**
1. Menu **Terminal > Run Task > Start the API**, then click **Restart Task**.
2. Wait for `Now listening on: http://localhost:5080`.
3. In the browser, press **F5**.

**Expect on the page**
- Today's date under the title.
- Boxes: **Total 6 · Done 1 · Overdue 3**.
- 6 rows. "Update onboarding guide" is due **today** and its status says **Overdue**. That is the bug: it should say Open.

**Run the tests**
1. Menu **Terminal > Run Task > Run all tests**.
2. Expect two results in that terminal:
   - .NET: a line starting `Passed!` that shows `Failed: 0` and `Passed: 3`
   - React: `Tests  6 passed (6)`

**Copilot demo**
- None. Ask the audience: *"Update onboarding guide is due today. Is it overdue?"*

---

### Step 2 · Instructions files

**Switch**
1. Click the branch name at the bottom-left.
2. Pick **origin/step-2** (first time) or **step-2**.
3. If asked about changes, click **Discard** or **Force Checkout**.

**Restart the API**
1. **Terminal > Run Task > Start the API > Restart Task**.
2. Wait for `Now listening on: http://localhost:5080`, then press **F5** in the browser.

**Expect on the page**
- Same as step 1: **Total 6 · Done 1 · Overdue 3**.

**Expect in the Explorer panel (new files)**
- `.github/copilot-instructions.md`
- `.github/instructions/csharp.instructions.md`
- `.github/instructions/react.instructions.md`
- `AGENTS.md`

**Run the tests**
- **Terminal > Run Task > Run all tests**. Expect .NET `Passed: 3` and React `Tests  6 passed (6)`.

**Copilot demo**
1. In the Copilot Chat box, set the picker at the bottom to **Ask**. Type:
   ```
   What are the coding rules in this repo? Answer in five bullets.
   ```
   **Expect:** five rules from your files (small changes, tests, no new packages, no secrets, never push). Click **References** under the answer: it lists `copilot-instructions.md`.
2. Open `src/TaskTracker.Api/TaskEndpoints.cs` in the editor. Still in **Ask**, type:
   ```
   Which coding rules apply when I change this file? Answer in five bullets.
   ```
   **Expect:** the C# rules now appear (TypedResults, ValidationProblem, TimeProvider). References lists `csharp.instructions.md`.
3. Set the picker to **Agent**. Type:
   ```
   Context: #file:src/TaskTracker.Api/TaskEndpoints.cs
   Goal: GET /api/tasks/{id} returns 200 with the task, or 404
   Limits: TypedResults, no new packages
   Example: follow GET /api/tasks and its tests
   Check: list your assumptions first, then write failing xUnit tests
   ```
   **Expect:** Copilot lists assumptions, adds a `GetById` endpoint and tests, then asks to run `dotnet test`. Click **Allow**. The tests pass.
   Step 3 contains this result, so it doesn't matter if the live run differs.

---

### Step 3 · Prompt files

**Switch**
1. Click the branch name at the bottom-left.
2. Pick **origin/step-3** (first time) or **step-3**.
3. Click **Discard** or **Force Checkout** if asked (this throws away step 2's live edits).

**Restart the API**
1. **Terminal > Run Task > Start the API > Restart Task**.
2. Wait for `Now listening on: http://localhost:5080`, then press **F5**.

**Expect on the page**
- Same as step 1: **Total 6 · Done 1 · Overdue 3**.
- Open **http://localhost:5080/api/tasks/3** in a new browser tab: it shows one task, "Update onboarding guide". This is step 2's result.

**Expect in the Explorer panel (new files)**
- `.github/prompts/new-endpoint.prompt.md`
- `.github/prompts/explain-code.prompt.md`

**Run the tests**
- **Terminal > Run Task > Run all tests**. Expect .NET `Passed: 5` and React `Tests  6 passed (6)`.

**Copilot demo**
1. Open `.github/prompts/new-endpoint.prompt.md` and show the `${input:...}` lines: each becomes a question.
2. Set the picker to **Agent**. Type `/new-endpoint` and press Enter. Press Enter again to accept each default answer.
   **Expect:** Copilot adds `POST /api/tasks/{id}/complete` and tests, runs `dotnet test` (click **Allow**), and the tests pass.
3. Set the picker to **Ask**. Type `/explain-code` and accept the default.
   **Expect:** steps from `TaskEndpoints.GetSummary` to `TaskService.IsOverdue`, and under *Risks* it usually flags `<=` in `IsOverdue`.

---

### Step 4 · Custom agents and a hook

**Switch**
1. Click the branch name at the bottom-left.
2. Pick **origin/step-4** (first time) or **step-4**.
3. Click **Discard** or **Force Checkout** if asked.

**Restart the API**
1. **Terminal > Run Task > Start the API > Restart Task**.
2. Wait for `Now listening on: http://localhost:5080`, then press **F5**.

**Expect on the page**
- **Total 6 · Done 1 · Overdue 3**.
- A new **Action** column with a **Mark done** button on every task that isn't done (step 3's result).
- Click **Mark done** on "Prepare sprint demo": it changes to **Done**, and the boxes change to **Done 2 · Overdue 2**.

**Expect in the Explorer panel (new files)**
- `.github/agents/test-writer.agent.md`
- `.github/agents/reviewer.agent.md`
- `.github/hooks/safety.json`

**Run the tests**
- **Terminal > Run Task > Run all tests**. Expect .NET `Passed: 7` and React `Tests  7 passed (7)`.

**Copilot demo**
1. Open `.github/agents/test-writer.agent.md`. Show `tools`, the *Rules*, and `handoffs`.
2. In the chat picker, choose **test-writer**. Type:
   ```
   Write unit tests for TaskService.
   ```
   **Expect:** a list of behaviours first, then new tests, then a test run (click **Allow**). In its report it says that **a task due today is marked overdue**, and that it did not fix the code.
3. In the chat picker, choose **reviewer**. Type:
   ```
   Review src/TaskTracker.Api/TaskEndpoints.cs.
   ```
   **Expect:** a table of findings. No files change.
4. Open `.github/hooks/safety.json` and explain: one hook blocks `git push` and `git merge`, the other tidies C# formatting after edits. Hooks are a preview feature, so they may not run on every PC.

---

### Step 5 · MCP

**Switch**
1. Click the branch name at the bottom-left.
2. Pick **origin/step-5** (first time) or **step-5**.
3. Click **Discard** or **Force Checkout** if asked.

**Restart the API**
1. **Terminal > Run Task > Start the API > Restart Task**.
2. Wait for `Now listening on: http://localhost:5080`, then press **F5**.

**Expect on the page**
- **Total 6 · Done 1 · Overdue 3**, with **Mark done** buttons.

**Expect in the Explorer panel (new files)**
- `src/TaskTracker.Mcp/` (3 files: the MCP server)
- `.vscode/mcp.json`
- `tests/TaskTracker.Tests/TaskServiceTests.cs` and `FixedTime.cs` (step 4's result)

**Run the tests**
- **Terminal > Run Task > Run all tests**. Expect .NET `Passed: 12` and React `Tests  7 passed (7)`.

**Copilot demo**
1. Open `.vscode/mcp.json`. Click **Start** just above `"tasks"`.
   **Expect:** after a few seconds it shows **Running** and **2 tools**.
2. Set the chat picker to **Agent**. Type:
   ```
   Use the tasks tools. Get today's date and the list of tasks. Which tasks are really overdue? Compare with the isOverdue values the app returns.
   ```
   Click **Allow** each time Copilot asks to use a tool.
   **Expect:** Copilot says 2 tasks are really overdue, and that "Update onboarding guide" is due today, so it should not be marked overdue.
3. Before the next step, click **Stop** above `"tasks"` in `mcp.json`.

---

### Step 6 · A spec, then the fix

**Switch**
1. Click the branch name at the bottom-left.
2. Pick **origin/step-6** (first time) or **step-6**.
3. Click **Discard** or **Force Checkout** if asked.

**Restart the API**
1. **Terminal > Run Task > Start the API > Restart Task**.
2. Wait for `Now listening on: http://localhost:5080`, then press **F5**.

**Expect on the page**
- **Total 6 · Done 1 · Overdue 3**, with **Mark done** buttons.

**Expect in the Explorer panel (new files)**
- `specs/fix-overdue/spec.md`
- `specs/fix-overdue/tasks.md`
- `.github/prompts/implement-task.prompt.md`

**Run the tests**
- **Terminal > Run Task > Run all tests**. Expect .NET `Passed: 12` and React `Tests  7 passed (7)`.

**Copilot demo**
1. Open `specs/fix-overdue/spec.md`. Show *Today*, *The change*, and *Must not change*.
2. Set the chat picker to **Agent**. Type `/implement-task` and accept **T1**.
   **Expect:** Copilot adds the test `Task_due_today_is_not_overdue`, runs the tests (click **Allow**), and **one test fails**. It ticks T1 and stops.
3. Type `/implement-task` again and type **T2** as the answer.
   **Expect:** Copilot changes `<=` to `<` in `TaskService.IsOverdue`, runs the tests, and **all pass**. It ticks T2 and stops.
4. **Terminal > Run Task > Start the API > Restart Task**, then press **F5**.
   **Expect:** **Overdue 2**, and "Update onboarding guide" says **Open**.

---

### Step 7 · The finished app

**Switch**
1. Click the branch name at the bottom-left.
2. Pick **origin/step-7** (first time) or **step-7**.
3. Click **Discard** or **Force Checkout** if asked.

**Restart the API**
1. **Terminal > Run Task > Start the API > Restart Task**.
2. Wait for `Now listening on: http://localhost:5080`, then press **F5**.

**Expect on the page**
- **Total 6 · Done 1 · Overdue 2**.
- "Update onboarding guide" says **Open**.

**Run the tests**
- **Terminal > Run Task > Run all tests**. Expect .NET `Passed: 13` and React `Tests  7 passed (7)`.

**Copilot demo**
- None. Recap: the bug was **seen** on the page (step 1), **explained** by a prompt file (step 3), **reported** by an agent (step 4), **confirmed** with MCP (step 5), and **fixed** from a spec, test first (step 6).

---

### After the session

Click the bin icon on the **Start the API** and **Start the web page** terminals to stop them. Then switch back to **main** (the finished app, same as step 7).


## 4. If something goes wrong

| What you see | What to do |
| --- | --- |
| *npm.ps1 cannot be loaded* or *running scripts is disabled* | The terminal is PowerShell. Use **Terminal > Run Task** instead, or open a **Command Prompt** terminal (arrow next to **+** in the Terminal panel). |
| The page says *Can't load the tasks* | The API isn't running yet. Wait for `Now listening` in the **Start the API** terminal, then click **Try again**. |
| The page says *the API answered 404* | Another program, often an older demo's API, is using port 5080. Close old terminals and windows. Or run `netstat -ano \| findstr :5080` in Command Prompt, then `taskkill /PID <the last number> /F`, and restart the API. |
| *address already in use* for port 5080 | The API is already running in another terminal. Close the old terminal and start again. |
| NuGet or npm download errors | The PC can't reach nuget.org or the npm registry. Ask IT for the company package feed or proxy settings. |
| The branch picker doesn't show `origin/step-...` | Click **...** in Source Control, then **Fetch**. Try the picker again. |
| *Your local changes would be overwritten* when switching | Discard the changes first (section 3, point 1). |
| `/new-endpoint` or the custom agents don't appear | Press Ctrl+Shift+P and run **Developer: Reload Window**. |
| *Run all tests* fails with a "file is being used by another process" error | The `tasks` MCP server is running. Click **Stop** above `tasks` in `.vscode/mcp.json`, run the tests, then start it again. |
| The `tasks` MCP server won't start | Stop it, run **Terminal > Run Task > Run all tests** to see build errors, then start it again. If it says the API is not running, start the app first. |

All data in this repository is made up. No secrets are stored anywhere in it.
