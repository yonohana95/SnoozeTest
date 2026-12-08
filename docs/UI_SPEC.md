# UI spec — Daily Tasks (Option 2: dark, slide-up sheet)

Picked by the owner on 2026-12-08 from the Figma board:
https://www.figma.com/design/9kIAwmWMMYuM3qmVQ6Cwev (page "Layout options", board "Option 2").

All sizes are in pixels at the reference resolution **1080×1920 portrait** (Canvas Scaler: Scale With
Screen Size, reference 1080×1920, Expand, so the screen is never shorter than 1920 or narrower than 1080).
On a taller phone (1080×2400) the layout is the same with more empty room between the main screen and the
popup. On a tablet (1536×2048) the screen is 1440×1920: the main screen stays 920 wide in the middle and
the popup sheet takes the full width.

**Change 2026-12-08 (owner: "Yes, keep tappable"):** the 5 main-screen buttons stay visible and tappable
while the popup is open, so the player can press "Complete Task 2" and watch that row change to "Collect".
So the main screen sits at the top, the popup covers only the lower part, and there is no dark layer.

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
| Neutral     | `#4A5266` | Row stripe when not ready, progress fill when collected |
| Reward icon | `#F5B731` circle, `#C98A12` 4 px outline | Placeholder icon next to every reward, used when the reward type has no icon of its own |

## Main screen

Vertical stack at the **top** of the screen, centred left-to-right, 56 top padding, 80 side padding,
24 between items. Bottom of the Reset button at 650 from the top, so it stays above the popup (the popup is a fixed
1000 tall, leaving a gap of about 270).

| Item                         | Size        | Corners | Look                                        | Text           |
|------------------------------|-------------|---------|---------------------------------------------|----------------|
| Title "Daily Tasks"          | —           | —       | Text colour                                 | 72 Bold        |
| "Open Popup" button          | 920×140     | 40      | Accent fill, On-accent text                 | 52 Bold        |
| Hint "Mark a task as done"   | —           | —       | Muted                                       | 34 Regular     |
| 3 buttons "Complete\nTask 1/2/3" side by side, 25 apart | 290×140 each | 32 | Card fill, Text colour, centred, two lines | 40 Bold |
| "Reset Daily Tasks" button   | 920×100     | 32      | No fill, 4 px Muted outline, Muted text     | 40 Bold        |

## Popup (bottom sheet)

- No dark layer: the main screen above the popup stays bright and tappable. Slides up from the bottom (0.25 s). Created when opened and removed when closed.
- Sheet: full width, anchored to the bottom, fixed 1000 tall whatever the tasks say (owner, 2026-12-08: the
  popup's size never depends on what is inside it). The 3 task rows share the space left equally. Top corners 56, bottom corners 0.
  Padding: 56 left/right, 24 top, 48 bottom. 24 between items, 20 between task rows. Sheet colour.
- Order top to bottom: header → streak card → task row 1 → 2 → 3. No handle bar (owner removed it 2026-12-08).
- Header: "Daily Tasks" 56 Bold Text colour (fills the width) + close button 88×88 round (corners 44),
  Card fill, "×" 64 Bold Text colour.

### Task row

- Full sheet width, corners 28, Card fill, clips its content.
- Left edge: 16 px wide stripe, full row height.
- Content: padding 32 left/right (after the stripe), 24 top/bottom, 24 between left and right parts, centred vertically.
  - Left (fills the width): description 44 Bold Text colour, always one line, never cut; a long one shrinks to fit (down to 18), 14 below it the reward line:
    reward icon 42×42 + "<amount> <type name>" (e.g. "50 coins") 36 Bold Accent, 14 apart.
  - Right: the state element, 260×96, corners 48.

| State            | Stripe  | Right side                                                   | Whole row |
|------------------|---------|--------------------------------------------------------------|-----------|
| In progress      | Neutral | "In progress" button, no fill, 4 px Disabled outline, Muted text 34 Bold, not clickable | 100% |
| Reward ready to collect | Accent | "Collect" button, Accent fill, On-accent text 40 Bold, clickable | 100%  |
| Reward collected | Neutral | Tick icon (42) + "Collected" 34 Bold Muted, 10 apart, no button | 50% opacity |

### Streak card

- Full sheet width, corners 28, Card fill, padding 36 left/right and 24 top/bottom, 16 between lines.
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
