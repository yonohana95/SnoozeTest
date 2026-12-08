# UI spec — Daily Tasks (Option 2: dark, slide-up sheet)

Picked by the owner on 2026-12-08 from the Figma board:
https://www.figma.com/design/9kIAwmWMMYuM3qmVQ6Cwev (page "Layout options", board "Option 2").

All sizes are in pixels at the reference resolution **1080×1920 portrait** (Canvas Scaler: Scale With
Screen Size, reference 1080×1920, match width = 0). On a taller phone (1080×2400) the layout is the
same: the main screen stays centred and the popup sheet stays at the bottom; the extra height is empty
background.

## Font

- TextMeshPro default **LiberationSans SDF** (the board uses Arimo, which looks the same). Two weights:
  Regular and Bold. No other fonts.

## Colours

| Name        | Hex       | Used for                                                       |
|-------------|-----------|----------------------------------------------------------------|
| Background  | `#161A23` | Main screen background, empty part of progress bar             |
| Sheet       | `#1F2430` | Popup sheet                                                    |
| Card        | `#2B3242` | Task rows, streak card, Complete buttons, close button         |
| Text        | `#F3F4F6` | Titles, descriptions, button text on cards                     |
| Muted       | `#8B93A5` | Hints, progress text, "Collected", Reset button text + outline |
| Accent      | `#F5B731` | The one accent (gold): Open Popup, Collect, reward text, ready stripe, progress fill |
| On accent   | `#1B1F2B` | Text on gold buttons                                           |
| Disabled    | `#3A4256` | Outline of buttons that can't be pressed ("In progress", "Locked") |
| Neutral     | `#4A5266` | Row stripe when not ready, sheet handle, progress fill when collected |
| Dim         | `#000000` at 55% | Full-screen layer behind the popup                      |
| Reward icon | `#F5B731` circle, `#C98A12` 4 px outline | Placeholder icon next to every reward, used when the reward type has no icon of its own |

## Main screen

Vertical stack, centred top-to-bottom, 80 side padding, 40 between items.

| Item                         | Size        | Corners | Look                                        | Text           |
|------------------------------|-------------|---------|---------------------------------------------|----------------|
| Title "Daily Tasks"          | —           | —       | Text colour                                 | 88 Bold        |
| (40 extra gap)               |             |         |                                             |                |
| "Open Popup" button          | 920×220     | 40      | Accent fill, On-accent text                 | 60 Bold        |
| (40 extra gap)               |             |         |                                             |                |
| Hint "Mark a task as done"   | —           | —       | Muted                                       | 36 Regular     |
| 3 buttons "Complete\nTask 1/2/3" side by side, 25 apart | 290×200 each | 32 | Card fill, Text colour, centred, two lines | 42 Bold |
| (40 extra gap)               |             |         |                                             |                |
| "Reset Daily Tasks" button   | 920×130     | 32      | No fill, 4 px Muted outline, Muted text     | 44 Bold        |

## Popup (bottom sheet)

- Full-screen Dim layer behind it.
- Sheet: full width, anchored to the bottom, height fits its content. Top corners 56, bottom corners 0.
  Padding: 56 left/right, 28 top, 80 bottom. 28 between items. Sheet colour.
- Order top to bottom: handle → header → streak card → task row 1 → 2 → 3.
- Handle: 120×10, corners 5, Neutral, centred.
- Header: "Daily Tasks" 64 Bold Text colour (fills the width) + close button 96×96 round (corners 48),
  Card fill, "×" 64 Bold Text colour.

### Task row

- Full sheet width, corners 28, Card fill, clips its content.
- Left edge: 16 px wide stripe, full row height.
- Content: padding 32 all sides, 24 between left and right parts, centred vertically.
  - Left (fills the width): description 44 Bold Text colour (wraps), 14 below it the reward line:
    reward icon 42×42 + "<amount> <type name>" (e.g. "50 coins") 36 Bold Accent, 14 apart.
  - Right: the state element, 260×96, corners 48.

| State            | Stripe  | Right side                                                   | Whole row |
|------------------|---------|--------------------------------------------------------------|-----------|
| In progress      | Neutral | "In progress" button, no fill, 4 px Disabled outline, Muted text 34 Bold, not clickable | 100% |
| Reward ready to collect | Accent | "Collect" button, Accent fill, On-accent text 40 Bold, clickable | 100%  |
| Reward collected | Neutral | Tick icon (42) + "Collected" 34 Bold Muted, 10 apart, no button | 50% opacity |

### Streak card

- Full sheet width, corners 28, Card fill, padding 36 left/right and 32 top/bottom, 22 between lines.
- Line 1: "Streak bonus" 46 Bold Text colour (fills the width) + reward: reward icon 46×46 + "<amount> <type name>" (e.g. "200 coins")
  40 Bold Accent.
- Line 2: progress bar, full width × 24, corners 12, Background colour; fill = collected task rewards ÷ 3 of
  the width.
- Line 3: "N of 3 rewards collected" 32 Regular Muted (fills the width) + state element 260×96, corners 48.

| State      | When                         | Card                 | Progress fill | Right side                                  |
|------------|------------------------------|----------------------|---------------|---------------------------------------------|
| Locked     | Fewer than 3 rewards collected | No outline           | Accent        | "Locked" button, no fill, 4 px Disabled outline, Muted 36 Bold, not clickable |
| Reward available | All 3 rewards collected | 6 px Accent outline  | Accent, full  | "Collect" button, Accent fill, On-accent 40 Bold |
| Reward collected | Bonus taken            | 50% opacity          | Neutral, full | Tick + "Collected" 34 Bold Muted             |
