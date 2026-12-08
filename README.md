# SnoozeTest — Daily Tasks

A small Unity project showing a Daily Tasks feature. A main screen has 5 buttons. A popup shows 3 tasks picked at
random from a settings file, each with a reward the player collects once the task is done. When all 3 rewards are
collected, a streak bonus can be collected too.

## Unity version

Unity **6000.3.26f1** (Universal Render Pipeline, uGUI with TextMeshPro).

## Open and run

1. Clone this repository.
2. In Unity Hub: **Add → Add project from disk**, pick the cloned folder, open it with 6000.3.26f1.
3. Open `Assets/Scenes/DailyTasks.unity` and press **Play**.

The screens are laid out for a portrait phone (reference 1080×1920). In the Game view, pick a portrait size such as
1080×1920.

## Try each button

| Button | What happens |
|--------|--------------|
| **Open Popup** | The popup slides up from the bottom with the streak bonus card and today's 3 tasks, each "In progress". |
| **Complete Task 1 / 2 / 3** | Marks that task as done. The buttons stay usable while the popup is open, so you can watch the row change to a **Collect** button. Pressing it again does nothing. |
| **Collect** (in a task row) | Collects that task's reward. The row fades and shows "Collected", and the streak bar fills by one third. |
| **Collect** (streak bonus) | Appears once all 3 task rewards are collected. Collects the bonus; the card fades and shows "Collected". |
| **Reset Daily Tasks** | Picks 3 new random tasks and clears all progress and the streak bonus. Works with the popup open or closed. |
| **X** (top of the popup) | Slides the popup away. |

A full run: Open Popup → Complete Task 1, 2, 3 → Collect each row → Collect the streak bonus → Reset → X.

## The settings file

`Assets/Config/LiveOpsConfig.asset` — select it in the Project window and edit it in the Inspector. No code changes are
needed.

- **Task Pool**: every task the game may offer. Each task has an **Id** (a unique key, never shown), a **Description**
  (what the player sees) and a **Reward** (a reward type and an amount). Add, remove or change tasks here.
- **Tasks Per Day**: how many different tasks are picked (3).
- **Streak Reward**: the bonus paid once every task reward of the day is collected (reward type and amount).
- **Reward types** live in `Assets/Config/RewardTypes/` (Coins is there). To add one, right-click that folder →
  **Create → SnoozeTest → Reward Type**, give it a display name (e.g. "gems") and, if you like, an icon. Then pick it
  as the reward type of any task or of the streak reward.

If something in the file is wrong (fewer tasks than are picked each day, an empty description, a reward of 0 or less,
a missing reward type, two tasks with the same id), a clear warning appears in the Console as soon as you edit it.

## Run the tests

The game rules are covered by edit-mode tests in `Assets/Tests/EditMode/`.

- In Unity: **Window → General → Test Runner → EditMode → Run All**.
- From the command line (Unity closed), with the path to your Unity 6000.3.26f1 install:

```bash
/Applications/Unity/Hub/Editor/6000.3.26f1/Unity.app/Contents/MacOS/Unity -batchmode -projectPath . -runTests -testPlatform EditMode -testResults results.xml
```

## How it is built

- **Game rules apart from the screens.** `Assets/Scripts/DailyTasks/` is plain C# with no screen code: the settings
  file, the tasks, the streak bonus and the rules for picking, completing and collecting. That is what the tests check.
- **Screens only show and forward.** `Assets/Scripts/UI/` draws the main screen, the popup, the task rows and the streak
  card, and passes the player's taps to the rules. The popup redraws whenever something changes, so it stays live while
  open.
- **One place connects them.** `DailyTasksBootstrap` in the scene reads the settings file, creates the daily tasks and
  hands them to the main screen.
- **Popups exist only while open.** The popup is not in the scene. Tapping Open Popup creates it from its prefab
  (`Assets/Prefabs/UI/DailyTasksPopup.prefab`) and hands it today's tasks; closing it stops its buttons, slides it away and destroys it.
  Every popup builds on `PopupBase` (slide in, slide out, close button) and is opened through the `PopupLauncher` on the
  canvas, which never opens a second copy of a popup that is already open, and forgets a popup the moment it starts closing.
- **General rewards.** A reward is a reward type plus an amount, so tasks and the streak bonus can pay coins, gems or any
  other type added in the settings, with no code change.

## AI usage

Every script was written with AI assistance (Claude), then reviewed by the developer. The same list is kept in
[`docs/AI_USAGE.md`](docs/AI_USAGE.md).

| Script | How it was written |
|--------|--------------------|
| `Assets/Scripts/DailyTasks/TaskDefinition.cs` | Written with AI assistance |
| `Assets/Scripts/DailyTasks/LiveOpsConfig.cs` | Written with AI assistance |
| `Assets/Scripts/DailyTasks/RewardType.cs` | Written with AI assistance |
| `Assets/Scripts/DailyTasks/Reward.cs` | Written with AI assistance |
| `Assets/Scripts/DailyTasks/DailyTaskState.cs` | Written with AI assistance |
| `Assets/Scripts/DailyTasks/StreakState.cs` | Written with AI assistance |
| `Assets/Scripts/DailyTasks/DailyTask.cs` | Written with AI assistance |
| `Assets/Scripts/DailyTasks/DailyTasksService.cs` | Written with AI assistance |
| `Assets/Scripts/UI/DailyTasksBootstrap.cs` | Written with AI assistance |
| `Assets/Scripts/UI/MainScreenView.cs` | Written with AI assistance |
| `Assets/Scripts/UI/DailyTasksPopup.cs` | Written with AI assistance |
| `Assets/Scripts/UI/TaskRowView.cs` | Written with AI assistance |
| `Assets/Scripts/UI/StreakCardView.cs` | Written with AI assistance |
| `Assets/Scripts/UI/RewardView.cs` | Written with AI assistance |
| `Assets/Scripts/UI/Popups/PopupBase.cs` | Written with AI assistance |
| `Assets/Scripts/UI/Popups/PopupLauncher.cs` | Written with AI assistance |
| `Assets/Scripts/UI/Popups/SheetSlide.cs` | Written with AI assistance |
| `Assets/Tests/EditMode/DailyTasksServiceTests.cs` | Written with AI assistance |
| `Assets/Tests/EditMode/LiveOpsConfigTests.cs` | Written with AI assistance |
| `Assets/Tests/EditMode/PrivateAccess.cs` | Written with AI assistance |
| `Assets/Tests/EditMode/TestSettings.cs` | Written with AI assistance |
