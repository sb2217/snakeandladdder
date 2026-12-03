# Snake and Ladder

A 3D 2-player turn-based Snake and Ladder board game built with **Unity 6000.5.8f1** on a 10×10 zig-zag board (squares `1`–`100`).

## Gameplay & Mechanics
- **2-Player Turn-Based Board:** Players take turns clicking the **Roll** button (`Dice.cs`), which animates the 6-sided dice faces and rolls `1–6`.
- **Board Movement (`PlayerMovement`):** Tokens step square-by-square along the alternating 10×10 XZ grid. When both players occupy the same square, `GameManager` automatically applies a horizontal offset so both tokens remain visible.
- **Ladders (8):** `4 → 25`, `9 → 29`, `13 → 46`, `33 → 49`, `42 → 63`, `50 → 69`, `62 → 81`, `73 → 92`
- **Snakes (7):** `27 → 5`, `41 → 3`, `43 → 18`, `66 → 45`, `76 → 56`, `89 → 53`, `99 → 58`
- **Win Condition:** Reach square `100` with an **exact roll** (overshooting `100` passes the turn).

## Controls
- **Start Match:** Click the 2-Player button in `MainMenu`
- **Take Turn:** Click the **Roll** button in `Game`

## Project Structure
- `Assets/Scenes/` — `MainMenu.unity`, `Game.unity`
- `Assets/Scripts/` — `MainMenu.cs`, `GameManager.cs`, `Dice.cs`, `PlayerMovement.cs`

## Running in Unity
1. Clone this repository and open the folder in **Unity Hub** using **Unity 6000.5.8f1** (or compatible Unity 6 editor).
2. Open `Assets/Scenes/MainMenu.unity` and press **Play**.
