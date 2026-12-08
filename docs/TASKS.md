# SnoozeTest — Daily Tasks: build plan

The brief: a Unity 6000.3.26 test project. A main screen with 5 buttons, a popup that shows 3 daily tasks
picked at random from a list, each with a reward (an amount of a reward type, such as 50 coins) the player
collects once the task is done, and a bonus (the "streak reward") once all 3 rewards are collected. The list of tasks and rewards lives in one settings
file that can be changed without touching code. Plain look is fine. A README must say how to run it and
which scripts AI wrote.

Each task below is one session. Each session builds and checks the task, then stops with everything
uncommitted and lists the changed files; commit and push to GitHub (`origin` =
github.com/yonohana95/SnoozeTest, branch `main`) only when the owner says so.

## Ground rules for every session

- Use Unity's official skills (via `unity:using-unity`) and our kit skills named in the task.
- Unity 6000.3.26, uGUI (Canvas) with TextMeshPro — Unity's `ui` skill picks uGUI for new game UI with no
  existing UI; it is what "basic Unity UI" means to a reviewer.
- Every `.cs` and asset is committed with its `.meta`. Never commit `Library/`, `Temp/`, `Logs/`,
  `UserSettings/`, `*.csproj`, `*.sln`.
- Game logic is plain C# with no Unity screen code in it, so it can be tested on its own. Screens only show
  state and forward clicks.
- Code reads as a short story of small, well-named private methods, named by what the player does
  ("collect reward"). Actions take the `DailyTask` itself, not an index.
- Never throw errors: log one clear console line and keep a safe state.
- Keep `docs/AI_USAGE.md` updated: one line per script, "written with AI assistance" or "written by hand".
- Folder layout (folders sit directly under `Assets/`):

```
Assets/
  Scenes/            DailyTasks.unity
  Scripts/
    DailyTasks/      logic: settings, rewards, task state, the service  -> SnoozeTest.DailyTasks.asmdef
    UI/              main screen, popup, task row, streak card          -> SnoozeTest.UI.asmdef
      Popups/        PopupBase, PopupLauncher, SheetSlide (shared by every popup)
  Config/            LiveOpsConfig.asset (the settings file), RewardTypes/Coins.asset
  Prefabs/UI/        DailyTasksPopup, TaskRow
  Art/UI/            rounded shapes, tick, placeholder reward icon
  Tests/EditMode/    logic tests                                        -> SnoozeTest.Tests.EditMode.asmdef
docs/                TASKS.md, AI_USAGE.md, UI_SPEC.md
README.md
```

---

## Task 1 — Git baseline and project skeleton (do first, alone)

Goal: the project is on GitHub, clean, and laid out so every later task just adds files.

1. Look at the 7 uncommitted changes (Unity rewrote URP/package settings on first open and removed
   `Assets/Editor/HubForceResolve.cs`). Confirm they come from opening the project in 6000.3.26 and commit
   them as "Project opened in Unity 6000.3.26".
2. Check `.gitignore` covers `*.csproj`, `*.sln`, `Logs/`, `UserSettings/` (the root `.csproj`/`.sln` are
   currently untracked — make sure they stay out).
3. Trim packages this test does not use (Visual Scripting, Multiplayer Center, Collab proxy, the 2D
   animation/aseprite/psd/spriteshape/tilemap extras). Use Unity's `unity-package-management` skill.
   Confirm the project still opens and compiles with no console errors (Unity's `unity-cli` /
   `unity-pipeline` skills).
4. Create the folder layout above and the three assembly definition files (`DailyTasks` has no
   references; `UI` references `DailyTasks` + `Unity.TextMeshPro`/`UnityEngine.UI`; tests reference
   `DailyTasks` + test framework, Editor-only).
5. Move/rename `SampleScene` to `Assets/Scenes/DailyTasks.unity` and set it as the only scene in
   Build Settings.
6. Add `README.md` (stub: what it is, Unity version, how to open), `docs/AI_USAGE.md` (empty table),
   and a short project `CLAUDE.md` pointing at this file and the ground rules.
7. Build and check the task, then stop with everything uncommitted and list the changed files; commit and
   push only when the owner says so.

Done when: a fresh clone opens in 6000.3.26 with no errors and shows the empty `DailyTasks` scene.

## Task 2 — The settings file (LiveOps config)

Goal: one ScriptableObject that holds the task pool and the streak reward, editable in the Inspector.

- `RewardType : ScriptableObject` (display name, optional icon), one asset per kind; `Config/RewardTypes/Coins.asset`.
- `Reward` (serializable): a `RewardType` plus an amount.
- `TaskDefinition` (serializable): `id` (string), `description` (string), `reward` (`Reward`).
- `LiveOpsConfig : ScriptableObject` with `[CreateAssetMenu]`: `List<TaskDefinition> taskPool`,
  `int tasksPerDay = 3`, `Reward streakReward`.
- Checks in `OnValidate` that warn in the console: fewer tasks in the pool than `tasksPerDay`, empty
  descriptions, a missing reward type, amounts ≤ 0, duplicate ids.
- Create `Config/LiveOpsConfig.asset` with 8 sample tasks ("Win 3 matches", …), each paying Coins, and a streak
  reward of 200 Coins.
- Update `docs/AI_USAGE.md`. Build and check the task, then stop with everything uncommitted and list the changed files; commit and push only when the owner says so.

## Task 3 — The daily tasks logic (plain C#, with tests)

Goal: all the rules, with no screen yet, proven by tests.

- `DailyTaskState`: `InProgress → Completed → RewardCollected`.
- `StreakState`: `Locked → RewardAvailable → RewardCollected` (RewardAvailable once all 3 task rewards are collected).
- `DailyTasksService` (plain C#, takes the config and a `System.Random` so tests can fix the dice):
  - `Reset()` — picks 3 different tasks at random from the pool, all InProgress, streak Locked.
  - `CompleteTask(DailyTask)`, `CollectReward(DailyTask)`, `CollectStreakReward()` — each returns true/false and
    ignores wrong-order calls (collecting the reward of an unfinished task, completing twice, etc.).
  - A `Changed` event fired after every real change, so screens redraw.
  - Read-only list of the 3 current tasks, how many of their rewards are collected, the streak state and the
    streak reward.
- Edit-mode tests (Unity Test Framework): 3 distinct tasks picked; reset gives new picks and clears
  progress; each state step; wrong-order calls rejected; streak reward unlocks only after all 3 rewards are collected;
  streak reward collected only once; pool smaller than 3 picks what it has with one clear console warning
  (no thrown error).
- Run tests from the command line (`unity-pipeline` skill), all green. Build and check the task, then stop with everything uncommitted and list the changed files; commit and push only when the owner says so.

## Task 4 — Layout on a design board (Figma) — can run alongside Tasks 2–3

Goal: the owner picks the look before any screen is built.

- Use our `design-board-first` skill with the Figma tools: one board with 2 simple options for
  (a) the main screen with its 5 buttons and (b) the popup: 3 task rows (description, reward, status,
  button that reads Collect when ready) and the streak row underneath.
- Portrait phone layout, one clean font, one accent colour, clear difference between "in progress",
  "reward ready to collect" and "reward collected".
- Owner picks one. Write the chosen sizes, colours and spacing into `docs/UI_SPEC.md`. Build and check the task, then stop with everything uncommitted and list the changed files; commit and push only when the owner says so.

## Task 5 — Screens (uGUI) wired to the logic — needs Tasks 3 and 4

Goal: everything in the brief works in the scene.

- Use Unity's `ui-ugui` skill. Canvas with Canvas Scaler (scale with screen size, 1080×1920 reference),
  layout groups rather than hand-placed positions, TextMeshPro text.
- `DailyTasksBootstrap` (MonoBehaviour in the scene): holds the config reference, creates the service,
  hands it to the main screen with the canvas's `PopupLauncher`. The only place things get wired.
- Popups are never in the scene. `PopupLauncher.Open(prefab)` creates a popup under the canvas's Popups object and
  opens it (or returns the one already open); the opener then calls the popup's own `Setup(...)` with its data.
  `PopupBase` slides it in; on `Close()` it stops taking taps, raises `Closed` (so the launcher forgets it at once),
  slides out and destroys it.
- Main screen: Open Popup, Reset Daily Tasks, Complete Task 1/2/3.
- `DailyTasksPopup` + `TaskRowView` prefab: shows description, reward (amount + type name), status; Collect button only
  clickable when Completed; streak row shows reward and is collectable only when RewardAvailable; close button.
  Redraws on the service's `Changed` event from `Setup(service)`; stops listening when it closes or is destroyed.
- Popup can stay open while main-screen buttons are pressed, or the Complete buttons stay reachable —
  either way the popup must update live.
- Follow `docs/UI_SPEC.md`. Run our `check-every-layout` skill (phone portrait, tall phone, tablet).
- Play-mode run through the full flow; no console errors. Build and check the task, then stop with everything uncommitted and list the changed files; commit and push only when the owner says so.

## Task 6 — Check, README, final push

Goal: ready to hand in.

- Run our `validate-feature` skill: film the full flow (open, complete 3, collect 3 rewards, collect streak reward,
  reset), check every frame, fix, repeat until clean, with an independent helper's look.
- Fresh clone into a temp folder, open in 6000.3.26, play the scene: works with no errors. Delete the temp
  clone afterwards.
- Finish `README.md`: how to open and run, how to test each button, where the settings file is and how to
  edit it, how to run the tests, a short note on the structure, and the AI-usage list from
  `docs/AI_USAGE.md`.
- Build and check the task, then stop with everything uncommitted and list the changed files; commit and push only when the owner says so.

## Optional (only if the owner asks)

- Remember progress between runs (save to a small file, reload on start).
- Real "new day" reset based on the date.

## Order

Task 1 → then Tasks 2, 3 and 4 (2 and 3 in one session is fine; 4 can run in parallel) → Task 5 → Task 6.
