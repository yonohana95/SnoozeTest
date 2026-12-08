# SnoozeTest — project rules

Unity 6000.3.26f1 test project: a Daily Tasks system. The build plan, the ground rules every session
follows and the folder layout are in `docs/TASKS.md` — read it first.

- One task from `docs/TASKS.md` per session. Build and check the task, then stop with everything uncommitted and
  list the changed files; commit and push only when the owner says so.
- Use Unity's official skills (through `unity:using-unity`) and the kit skills each task names.
- uGUI (Canvas) with TextMeshPro. Game logic is plain C# with no screen code, in `SnoozeTest.DailyTasks`.
- Commit every `.cs` and asset with its `.meta`. Never commit `Library/`, `Temp/`, `Logs/`,
  `UserSettings/`, `*.csproj`, `*.sln`.
- Keep `docs/AI_USAGE.md` up to date: one line per script.
- Before calling anything done: no console errors in the Editor (`unity command console status`).

## Code rules (owner)

- Public methods read as a short story of small, well-named private methods.
- Never throw errors; log one clear line and keep a safe state.
- Pass objects, not numbers plus `nameof` text.
- Nothing in game code exists or is public or internal just for tests.
- Name things by what the player does ("collect reward").
