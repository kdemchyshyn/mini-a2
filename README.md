# Mini Assignment 2: Robot Vacuum, Continued

## Overview

Continue your Mini Assignment 1 game. Separate the game rules from the console, add a graphical interface next to the
console one, and add achievements that react to what happens in the game. How easily the new interface and the
achievements fit into your code shows how good your design is.

This is an **individual** assignment that replaces Assignment 2 at a smaller scale.

## Design goal

Keep the game rules in one place and let everything else (both interfaces and the achievements) depend on them, never
the other way around. Use a pattern only when it solves a problem you actually have, and justify it in `DESIGN.md`.

**Where requirements are ambiguous or incomplete, you may decide; document the choice and reasoning without
contradicting explicit requirements.**

## Schedule and assessment

- Deadline: **TBD**, the last commit on `main`.

**Design quality and understanding take priority over feature completeness.** A smaller working subset with a clear
design that you understand can be rated higher than everything implemented without understanding.

Everything that worked in Mini Assignment 1 must still work. The individual defense (without AI) follows the same
rules: explain a design choice and its trade-offs, trace the code, and make a focused change, for example a new
achievement, a new pet or a third interface.

## Starting point

Continue **your own Mini Assignment 1 game** in this repository. The first commit copies its final `main` unchanged;
write the link to that repository and the commit hash under "Starting point" in `DESIGN.md`.

## Rules

The AI rules, AI-history requirements and defense rules of Mini Assignment 1 apply unchanged. In addition:

1. `main` must build and run at every push.
2. Commit a manually created diagram of the target structure (responsibilities and dependencies) **before** the main
   work on requirements 2 and 3. You may update it later; the history will show both versions.
3. Write the contracts yourself (interfaces, method signatures, data records). A prompt that asks AI to "refactor to
   MVC", "add a GUI", "add achievements", "make it extensible" or "apply a pattern" delegates the design and is not
   permitted. A prompt must say which types and methods to create or change, which files to touch, and what must not
   change.
4. For every pattern you use, fill in the worksheet in `DESIGN.md`: **problem** (what goes wrong without it in this
   game), **main idea**, **how it is implemented here** (classes and files), **limitations and risks**.
5. **Third-party packages.** Only Raylib-cs (or another UI framework if you justify the choice in `DESIGN.md`) and test
   frameworks. **No dependency-injection, service-locator or assembly-scanning libraries**: object creation and wiring
   are part of the design you are assessed on.

## Requirements

### 1. MVC or MVP

Restructure the game using MVC or MVP and explain the choice in `DESIGN.md`. The console game behaves and prints
exactly as before, and your Mini Assignment 1 tests stay green. The game rules do not write to the console and do not
read from it.

### 2. Graphical interface

Add a graphical interface with Raylib-cs. `dotnet run --project <your app> -- --gui` starts it; without `--gui` the
console interface starts. Both interfaces use the same game rules; the rules contain no `if (gui)` and no reference to
Raylib.

- Draw the flat as a grid of tiles: walls, floor, dust, charger, robot, cat and dog must be distinguishable. Use the
  [supplied sprites](#supplied) or coloured shapes.
- Show the status (turn, battery, AP, dust left) and the last five messages (`Dog bit the robot: battery 14/20.`).
- Controls: arrow keys move, `Space` cleans, `Enter` ends the turn, `F5` saves to a save named `quick`, `F9` loads it.
- Show `Victory` or `Defeat` with the number of turns; `N` starts a new game.

A save made in one interface loads in the other.

### 3. Achievements

| Achievement | Unlocked when |
|---|---|
| First sweep | the robot cleans dust for the first time |
| Dog whisperer | the robot wins a game without being bitten |
| Speedrun | the robot wins a game within 10 turns |

- Both interfaces announce an achievement when it is unlocked (`Achievement unlocked: First sweep`) and can show the
  list of unlocked achievements (console command `achievements`, key `A` in the graphical interface).
- An achievement is unlocked once and stays unlocked after a restart of the application.
- A game saved and loaded in the middle still counts correctly: a robot bitten before the save is no dog whisperer.
- **The game rules know nothing about achievements.** Adding a fourth achievement must not change the game rules or
  either interface.

## Supplied

`assets/` contains 128×128 PNG sprites with transparent backgrounds, generated with AI. You may use, change or replace
them, or generate your own.

| File | Use |
|---|---|
| `floor.png`, `wall.png` | Tiles that fill the whole cell |
| `charger.png`, `dust.png` | Drawn on top of a floor tile |
| `robot.png`, `cat.png`, `dog.png` | Characters |
| `achievement.png` | Achievement announcements and the list of achievements |

## What to submit (in `main`)

- Working code; Mini Assignment 1 behaviour preserved.
- `README.md`: how to build, run both interfaces and run the tests.
- The diagram (rule 2).
- `DESIGN.md` (the template has the headings; fill them in).
- Tests for the achievements (without an interface) and for the rules that you moved.
- Your full AI histories in `ai-logs/`.
