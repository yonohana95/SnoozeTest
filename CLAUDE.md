# SnoozeTest — project rules

Unity 6000.3.26f1 test project: a Daily Tasks system. The build plan, the ground rules every session
follows and the folder layout are in `docs/TASKS.md` — read it first.

- One task from `docs/TASKS.md` per session; finish with a commit and a push to `origin main`.
- Use Unity's official skills (through `unity:using-unity`) and the kit skills each task names.
- uGUI (Canvas) with TextMeshPro. Game logic is plain C# with no screen code, in `SnoozeTest.DailyTasks`.
- Commit every `.cs` and asset with its `.meta`. Never commit `Library/`, `Temp/`, `Logs/`,
  `UserSettings/`, `*.csproj`, `*.sln`.
- Keep `docs/AI_USAGE.md` up to date: one line per script.
- Before calling anything done: no console errors in the Editor (`unity command console status`).
