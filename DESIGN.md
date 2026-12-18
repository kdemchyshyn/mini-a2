# Design

## Starting point

https://github.com/kdemchyshyn/mini-a1.git
commit: ad41c61fd08c9c5f6662961926a52e6de5a2a7f8

## Structure
[Architecture diagram](./docs-diagram.mmd)

There aren't any layers, just projects:

- **Model:** business logic - the game, game state, etc.
- **Presenter:** gets the input and runs the main game, the loop of the interactions. It calls model and view methods to make the game possible: run the game and show it to the user.
- **View:** all the user interaction classes (the views). They get the input and the output.
- **Infrastructure:** just the saver implementation, because it is how to save something somewhere. If we would like to use some in-memory storage, we would probably put it there too.
- **App:** just a runner, a builder for all of the projects.
- **Tests:** tests of all the classes, except the views, which aren't tested.

Changes compared with Mini Assignment 1: I had to change some contracts, like the `GameMode` return types, and in general I had to delete the application and restructure the whole system to implement the MVP. Now we divide our solution on the projects Presenter, Model and View, plus Infrastructure and App.

## MVC or MVP
I choose the MVP. First of all - my design of mini 1 allows to easily modify it to the MVP.
Main reason why I choose it, to be able to add different views implementations (Console or GUI) without rewriting when and what to show - only how to show it. Another reason, it gives more testability for the project.

All the classes are in their particular projects so it is obvious which are part of which. 
GUI and console is just different way to react on the system changes. Presenter tells them what to show - they show it.

## Achievements

Not implemented yet - I haven't had time to do it properly, with diagrams. The plan:

- For the current achievements, there is already enough information to implement them.
- Unlocked achievements would be stored in a TXT or JSON file, where 0 is false and 1 is true: do we have this achievement or not. This is how they survive saves, reloads and restarts.
- During saves we would also need to store additional achievement information, like "is beaten" (bitten) or any new achievement info.
- Achievements are technically one more presenter. But because the `GameMode` is created inside the presenter, we would somehow need to get that `GameMode` to the achievements. Two ways:
  - **Decorator:** I don't need to re-implement anything, but I can store additional information. It is an additional functionality on top of the presenter.
  - Make an achievements class a part of our presenter, and the presenter gives information to it.
- We would need a new view method like "show the achievement". For the console interface it could be nothing, but here we will still need to do something with it.

## Patterns
### Pattern: MVP

- **Problem:** Adding different visuals are hard and needs to rewrite whole application loop.
- **Main idea:** divide classes on 3 parts - model (isolated, business logic only), presenter(what to show and when, also gives commands to model), view (shows data to user and gets input to the presenter)
- **How it is implemented here:**
  - **Model:** `GameMode` plays the role of the model. It has events and that's it. It is isolated from everything else.
  - **Presenter:** `RobotVacuumPresenter` contains a view and generates the `GameMode` at runtime from the outside seed, depending on the user's choice. So technically the presenter has only the view and owns the `GameMode`. This is fine here because the `GameMode` is generated at runtime.
  - **Views:** `ConsoleView` and `GUIView`. Both are inherited from the special `IRobotVacuumView` interface, and the presenter knows only about that interface. They have the same methods, and the presenter uses only those methods. The view also gets the information from the user and passes it to the presenter.
- **Limitations and risks:**
  - Some methods in the view interface are needed by one view and not by the other. I left only the methods that make it work with `ConsoleView`, and some of them stay empty in `GUIView`. 
  - We need to take into account how the presenter works to write a correct view, because we receive the same information.

### Pattern: Observer

- **Problem:** We need to know what changes happened in the game and show them to the user. Before, I returned some info from the model methods, and that has its own bad moments: we need specific return types to represent something, which is sometimes not really good.
- **Main idea:** The model fires events, and the presenter reacts on them.
- **How it is implemented here:** Used between `GameMode` and `RobotVacuumPresenter`. `GameMode` gives events (`Action`, the C# way), and the presenter reacts on them. Depending on the event it calls some view commands and does some action depending on the changes in the `GameMode`.
- **Limitations and risks:** If we want to show something that comes from the `GameMode`, we need to make additional changes in the `GameMode` so it fires that event in that place. So when we want to add a new reaction on something, we probably will need to change the `GameMode`, fire a new event there, and then react on it in the presenter. I guess that is fine here.

## Decisions on ambiguous requirements

- **Save name `quick` became `quick.json`, and saves use paths.** We need a stable way to know where we save something. If only a relative name is given, we would need to store the place somewhere in the program, and that is not a good idea. Fixed storage works only on the computer of the developer.

## AI usage

I used Claude to generate the code and tests, that's it. I used Mermaid to build the diagram.

prompt:
```
Add API (classes and signutueres only) to the project:
classDiagram
namespace Presenter {
    class RobotVacuumPresenter:::cls{
    <<sealed class>>
    - IRototVacuumView view
    - GameMode game
    + RobotVacuumPresenter(IRototVacuumView view, IGameSaver, IGameLoader)
    +void Run()
    -void OnMapUpdate(GameInfo info)
    -void OnPetTurn(GameEvent result)
    -void OnError(string message)
     }

    class IGameSaver:::iface {
        <<interface>>
        +bool Save(string path, GameMode game)
    }

    class IGameLoader:::iface {
        <<interface>>
        +GameMode? Load(string path)
    }
}

namespace View {
    class ConsoleView:::cls{
        - string[] Parse()
    }

    class IRobotVacuumView:::cls{
        + string[] ReadCommand()
        + void ShowMap(string[] tiles)
        + void ShowLegend(string[] objects)
        + void ShowGameInfo(int turn, int battery, int maxBattery, int ap, int apMax, int dust, int seed)
        + void Show(string message)
        + void ShowError(string message)
    }
}

namespace Model {
    class GameState:::enum {
        <<enum>>
        InProcess
        Victory
        Defeat
    }

    class Direction:::record {
        <<sealed record>>
        +int Axis
        +int Step
        -Direction(int axis, int step)
        +static Direction Up
        +static Direction Down
        +static Direction Left
        +static Direction Right
    }

    class GameEvent:::abstractRecord {
        <<abstract record>>
    }

    class ErrorEvent:::record {
        <<sealed record>>
        +string Message
    }

    class CatTurnEvent:::record {
        <<sealed record>>
        +PetKind Kind
        +Position Pos
        +bool leftDust
    }

    class DogTurnEvent:::record {
        <<sealed record>>
        +PetKind Kind
        +Position Pos
        +bool Bite
        +int Battery
    }

    class GameInfo:::record {
        <<sealed record>>
        +int Turn
        +int Battery
        +int MaxBattery
        +int AP
        +int APMax
        +int Dust
        +int Seed
        +Map map
    }

    class GameSnapshot:::record {
        <<sealed record>>
        +GameState State
        +int Turn
        +int AP
        +int APMax
        +int Battery
        +int BatteryMax
        +Map Map
    }

    class IMovable:::iface {
        <<interface>>
        +Position Pos
        +GameEvent? Move(Map map, Position position)
    }

    class IPet:::iface {
        <<interface>>
        +PetKind Kind
        +GameEvent MakeTurn(Robot robot, Map map)
    }

    class Cat:::cls {
        <<sealed class>>
        -Random random
        -double DustChance
        +Cat(Position pos, int seed)
        -bool LeaveDust(Map map)
    }

    class Dog:::cls {
        <<sealed class>>
        -int BiteDamage
        +Dog(Position pos)
        -void BiteRobot(Robot robot)
        -Position StepTowards(Position target)
    }

    class Robot:::cls {
        <<sealed class>>
        +int MaxBattery
        +int Battery
        +Robot(Position pos, int maxBattery)
        +GameEvent? Clean(Map map)
        +void FinishTurn(Map map)
        +void ReceiveDamage(int damage)
        -void DecrementBattery(int amount)
        -void Charging()
    }

    class GameMode:::cls {
        <<sealed class>>
        + event Action~string~ Error
        + event Action~GameInfo~ OnMapUpdate
        + event Action~GameEvent~ OnPetMove
        
        -GameState state
        -APCounter apCnt
        -TurnCounter turnCnt
        -Robot robot
        -List~IPet~ pets
        -Map map

        +GameMode(Map map)
        ~GameMode(GameState state, int ap, int apMax, int turn, Map map, int battery, int maxBattery)

        +void MoveRobot(Direction direction)
        +void Clean()
        +void Wait()
        +bool IsRobotTurn()
        +void EnemiesTurn()
        -GameInfo RenderInformation()
        +GameState UpdateGameState()
        +GameSnapshot Save()
    }

    class ICounter:::iface {
        <<interface>>
        +int Value
        +void Reset()
        +void Decrement()
        +void Increment()
    }

    class APCounter:::cls {
        <<sealed class>>
        +int MaxValue
        +APCounter(int ap)
    }

    class TurnCounter:::cls {
        <<class>>
        +TurnCounter(int value)
    }

    class Tile:::enum {
        <<enum>>
        Wall
        Floor
        Charger
    }

    class PetKind:::enum {
        <<enum>>
        Cat
        Dog
    }

    class Position:::struct {
        <<readonly record struct>>
        +int X
        +int Y
        +IEnumerable~Position~ Neighbours()
    }

    class PetSpawn:::record {
        <<sealed record>>
        +PetKind Kind
        +Position Position
    }

    class Map:::cls {
        <<sealed class>>
        -Tile[,] tiles
        -List~Position~ dust
        -List~PetSpawn~ pets
        +int Width
        +int Height
        +int? Seed
        +Position RobotPosition
        +IReadOnlyList~Position~ Dust
        +IReadOnlyList~PetSpawn~ Pets
        +Tile this[int x, int y]
        +Tile this[Position position]
        ~Map(Tile[,] tiles, int? seed, Position robotStart, IEnumerable~Position~ dust, IEnumerable~PetSpawn~ pets)
        +bool Contains(Position position)
        +bool IsWalkable(Position position)
        +bool ModifyDust(Position position, bool add)
        +bool ChangePetPosition(Position from, Position to)
        +bool MoveRobot(Position to)
    }

    class MapGenerator:::cls {
        <<sealed class>>
        +Map Generate(int seed, int width, int height)
    }

    class MapText:::cls {
        <<static class>>
        +string Legend
        +Map Parse(string text)
        +string Render(Map map)
    }
}

namespace Infrastructure{
    class JSONSaveService:::cls {
        <<sealed class>>
        +bool Save(string path, GameMode game)
        +GameMode? Load(string path)
        -SaveData ToData(GameSnapshot s)
        -GameMode Restore(SaveData data)
        -Map MapFromTiles(MapData saved)
    }
}

namespace App {
    class Program {
        <<Program.cs>>
        RobotVacuumPersenter
        JSONSaveService
        ConsoleView
    }    
}

%% Наслідування та реалізація (-->)
IPet --> IMovable
Robot --> IMovable
Cat --> IPet
Dog --> IPet
APCounter --> ICounter
TurnCounter --> ICounter
ErrorEvent --> GameEvent
CatTurnEvent --> GameEvent
DogTurnEvent --> GameEvent
JSONSaveService --> IGameSaver
JSONSaveService --> IGameLoader
ConsoleView --> IRobotVacuumView
%% Використання / залежності (..>)
IMovable ..> Position
IMovable ..> Map
IMovable ..> GameEvent
IPet ..> PetKind
IPet ..> Map
IPet ..> Robot
IPet ..> GameEvent
Cat ..> Map
Cat ..> CatTurnEvent
Cat ..> ErrorEvent
Dog ..> Map
Dog ..> Robot
Dog ..> DogTurnEvent
Dog ..> ErrorEvent
Robot ..> Map
Robot ..> Tile
Robot ..> ErrorEvent
PetSpawn ..> PetKind
PetSpawn ..> Position
Map ..> Tile
Map ..> Position
Map ..> PetSpawn
MapGenerator ..> Map
MapText ..> Map
GameInfo ..> Map
GameSnapshot ..> GameState
GameSnapshot ..> Map
IGameSaver ..> GameMode
IGameLoader ..> GameMode
GameMode ..> GameState
GameMode ..> Robot
GameMode ..> IPet
GameMode ..> Cat
GameMode ..> Dog
GameMode ..> Map
GameMode ..> Direction
GameMode ..> GameEvent
GameMode ..> GameInfo
GameMode ..> GameSnapshot
GameMode ..> APCounter
GameMode ..> TurnCounter
JSONSaveService ..> GameMode
JSONSaveService ..> GameSnapshot
JSONSaveService ..> Map

RobotVacuumPresenter ..>IRobotVacuumView
RobotVacuumPresenter ..> GameMode

Program ..> RobotVacuumPresenter
Program ..> JSONSaveService
Program ..> ConsoleView

%% Styling
classDef record fill:#ffcdd2,stroke:#e53935,color:#000000
classDef abstractRecord fill:#fff9c4,stroke:#fbc02d,color:#000000
classDef cls fill:#c8e6c9,stroke:#43a047,color:#000000
classDef iface fill:#bbdefb,stroke:#1e88e5,color:#000000
classDef enum fill:#e1bee7,stroke:#8e24aa,color:#000000
classDef struct fill:#ffe0b2,stroke:#fb8c00,color:#000000



For GameMode - functions that returned GameEvent should invoke correct Action:
MoveRobot -> OnMapUpdate/Error
Clean -> OnMapUpdate/Error
EnemiesTurn -> OnPetTurn/Error

The behavior of the game shouldn't change.

Copy Run command from application to presenter for now
```
answer:
```
Presenter and View stubs are written. Next I'm making Application compile against the void methods, then building.

I added the API stubs, switched the three `GameMode` methods to events, and copied `Run` into the presenter. Tests pass (452) and a manual run through the presenter played normally. Nothing is committed.

**What was added**
- **View:** `IRobotVacuumView` and `ConsoleView` in `RobotVacuum.View`. Every method body is `throw new NotImplementedException()`, and `Parse` is private.
- **Presenter:** `RobotVacuumPresenter` with the constructor `(IRobotVacuumView, IGameSaver, IGameLoader)`.
  - `Run` is copied from `Application` and still uses `Console` directly, so the view is unused for now.
  - Its handlers are `OnError`, `OnPetTurn` and `OnMapUpdate`.
  - `Program.cs` now creates `RobotVacuumPresenter(new ConsoleView(), saveService, saveService)`.

**`GameMode`**
- **Events:** `Error`, `OnMapUpdate` and `OnPetTurn`.
- **`MoveRobot` and `Clean`:** both are now `void`. On failure they raise `Error`; on success they raise `OnMapUpdate`.
- **`EnemiesTurn`:** it is now `void`. Each pet's result goes to `OnPetTurn`, or to `Error` if it is an `ErrorEvent`.

**Existing code I had to change**
- **`Application.cs`:** it no longer compiled with the void methods, so I changed it minimally. It now subscribes to the events, with a `failed` flag so a failed move or clean still skips the turn.
- **`GameRulesTests.cs` and `SaveLoadTests.cs`:** they asserted on the old return values. They now subscribe to `Error` or just call the method.

**Behaviour**
- **`OnMapUpdate` handler:** it has an empty body. Printing there would put the map before the pet lines, and `Console.Clear` would wipe it, so `Run` still prints the map itself.
- **`Application` still present:** `Application` is no longer used by `Program`, so you may want to remove it.
```
prompt:
```
GameMode - is done, no modifying
ConsoleView in RobotVacuum.View -> implement methods according to how it is showed now
```
answer:
```
The interface has changed since I wrote it. I'll read it.

`ConsoleView` is implemented and `RobotVacuum.View` builds. The full solution doesn't build yet, though. Your `GameMode` changes broke the presenter, which I haven't touched.

Each `ConsoleView` method prints what `Application` printed:
- **`ReadCommand`:** returns `Parse()`, which prints `> `, reads a line and splits it on spaces. At end of input it returns `["exit"]`, so the loop ends the way the old `null` check did.
- **`ShowMap`:** writes each row on its own line.
- **`ShowLegend`:** writes the objects joined by three spaces, then a blank line.
- **`ShowGameInfo`:** writes the same `Turn / Battery / AP / Dust left / Seed` line as before.
- **`Show` and `ShowError`:** write to stdout and stderr.
- **`ShowStartMssg`:** this method was added to the interface after I wrote it. It prints the `Commands:` list.

The presenter fails because `GameMode` changed:
- `RenderInformation` and `UpdateGameState` are now private.
- `Error` is now `OnError`.
- `Wait` is now `void`.
- `MoveRobot` takes a `Position` instead of a `Direction`.
- `OnVictory` and `OnDefeat` are new.

`Application.cs` and the tests will break on the same changes.

Should I update `RobotVacuumPresenter` to the new `GameMode` API and use `ConsoleView` through the view instead of `Console`?
```
prompt:
```
Now ConsoleView - in parse it parses commands and their arguments. If arguments are wrong we write it in console and return nothing
```
answer:
```
`Parse` in `ConsoleView` now validates commands and their arguments. It builds, but I haven't run it. If the arguments are wrong, it prints the usage message and returns an empty array.

- **`start [seed]`:** prints `Usage: start [seed]` if there is more than one argument or the seed isn't an integer.
- **`move`:** prints `Usage: move <up|down|left|right>` unless there is exactly one valid direction.
- **`save` and `load`:** print `Usage: save <path>` or `Usage: load <path>` unless there is exactly one argument.
- **Blank line:** returns an empty array without printing anything.
- **Normalisation:** the command and the move direction come back lowercased.
- **Unchanged:** end of input still returns `[""]`, and `clean`, `wait` and `exit` ignore extra arguments, as before.

I left unknown commands alone, so `Parse` returns them as typed. The old code printed `Unknown command.` only while a game was running and `No game running...` otherwise, so the presenter has to decide which message to show. I can move that check into `Parse` if you want, but it couldn't tell whether a game is running.

The presenter and `Application` still don't compile against your new `GameMode`.
```
prompt:
```
Your task is in RobotVacuumPresenter write a method OnMapUpdate (you can modify only it) that will give correct information about the map to the view, and view will show map, legend, gameinfo
```
answer:
```
I filled in `OnMapUpdate` in `RobotVacuumPresenter.cs`, and the Presenter project builds. I haven't run it, so the output is untested.

It renders the map with `MapText.Render`, splits it into rows and calls `view.ShowMap`. It then calls `view.ShowLegend()` and `view.ShowGameInfo(...)` with the values from `GameInfo`. I changed nothing else.

`GameMode` calls `OnMapUpdate` at the end of `MoveRobot`, `Clean` and `EnemiesTurn`. A turn that ends after the pets move will therefore print the map twice. The first print comes right after the robot's move. The second comes after the pet lines. I didn't add `view.ClearScreen()` to the handler. The second call would wipe the pet messages, because `EnemiesTurn` fires the event after the pets have moved. Where to clear the screen is your decision.
```
prompt:
```
Now we write main loop it is RobotVacuumPresenter.Run() method. So first we show the start message and start the loop. In the loop, we first check if the game is null. If game null, then we can perform only start, load, and exit commands. Any other command should show through view that there is no game running. The message should be the same as it was in last commit. Then if message is one of those that are allowed, we perform them. So start it can have either seed or nothing as arguments. If nothing is an argument, we take system time as a seed. Then we use map generator to generate the map. And to create the game mode, after that we attach to that game mode and that's the start command. Exit command just breaks the loop and finishes the program. And load command should call the load method in iGameLoader, you can use as a reference application.run from the last commit. For this loading. Then if the game is not null, we can perform any of the commands. So for the save command we call iGameSaver.save to save our game. And print the message using view to the user that the game is saved. now one more, we can read user input only if the game is null, or if the game is not null and it is player's turn. If it is not player turn, we don't read the input. We then run enemy's turn in the game mode. So if it is player turn and it's some move or clean command, we perform this command as the game mode says. We can clean the screen only after user finishes their turn in the game, and only after that. I haven't found a way to put that in the console, so it's just a view.clear screen.
```
answer:
```
I wrote `Run()` in `RobotVacuumPresenter.cs`, and the Presenter project builds. I haven't run the game, so none of it is tested.

**How the loop works**
- **Start:** it calls `view.ShowStartMssg()` and then loops.
- **Enemy turn:** if a game exists and it is not the robot's turn, it calls `view.ClearScreen()` and then `game.EnemiesTurn()`. It does not read input on those passes.
- **No game:** `start [seed]`, `load <path>` and `exit` work. Any other command shows `No game running. Use: start [seed]`.
- **`start`:** it uses the seed if given, otherwise `Environment.TickCount`. It generates the map with `MapGenerator`, creates the `GameMode` and calls `Attach`.
- **`load`:** it calls `loader.Load`. A `null` result shows `Load failed.`; otherwise it attaches the loaded game.
- **`exit`:** it breaks out of the loop.
- **With a game:** `save` shows `Game saved.` or `Save failed.`, `move` and `clean` call `GameMode`, and `wait` calls `game.Wait()`. Anything else shows `Unknown command.`.
- **Starting or loading mid-game:** I detach the current game first, so its event handlers don't stay attached.

**Things you should know**
- **Empty command:** `ConsoleView` returns `[""]` at end of input, so I treat an empty command like `exit`. Without that, the loop would never stop at end of input.
- **No map after start or load:** `GameMode` has no initial map event and `RenderInformation` is private, so nothing prints after `start` or `load`. The map first appears after the first move or clean. The old `Application` showed it on load. Without changing `GameMode`, I could build a `GameInfo` from `game.Save()` and pass it to `OnMapUpdate`. Should I add that?
- **Move directions are swapped:** `dirMapping` has `up = (0, 1)` and `down = (0, -1)`. The old `Direction.Up` was `Y - 1`, and row 0 is the top of the map. As written, `up` will probably move the robot down. I didn't touch it.
- **Wait:** it sets AP to 0 and fires no map event, so the screen is cleared and the pets move straight away.
```
prompt:
```
Great - small problem - screen should be cleared after each successfull robot move, clean or new game load, start
```
answer:
```
`OnMapUpdate` in `RobotVacuumPresenter.cs` now clears the screen before it prints the map. That covers a successful move or clean, `start` and `load`. The Presenter project builds, but I haven't run it.

- **Failed move or clean:** `GameMode` raises `OnError` and no map update, so the screen isn't cleared and the error stays visible.
- **Start and load:** `Attach` already calls `game.StartGame()`, which fires `OnMapUpdate`, so those clear too.
- **After the enemies move:** I added an `enemiesTurn` flag, set around `EnemiesTurn()` in `Run`. It stops the map update at the end of the pets' turn from clearing the pet messages. The map is still printed there.
- **`wait`:** it still clears the screen just before the pets move, as before.
```
prompt:
```
Now fix the tests. DO MINIMUM changes needed (this happend because i changed APi)
```
answer:
```
The tests build again and all 452 pass. I only touched `GameRulesTests.cs` and `SaveLoadTests.cs`.

- **`Direction.Right` and `Direction.Up`:** the `Direction` type no longer exists, so I replaced them with `new Position(1, 0)` and `new Position(0, -1)`. The old `Up` meant `Y - 1`, so I kept that.
- **`game.Error +=`:** this is now `game.OnError +=`, because the event was renamed.
- **`game.UpdateGameState()`:** it is now private, so those assertions use `game.Save().State` instead.
```
prompt:
```
are there any tests for presenter? If there isn't any - write them
```
answer:
```
Ten of the 11 presenter tests pass now. I'm checking why the victory test still fails.

There were no presenter tests, so I wrote 14 in the new `RobotVacuum.Tests/PresenterTests.cs`. The full suite passes (466 tests).

The tests use a fake `IRobotVacuumView`, which feeds scripted commands and records every call. A fake saver and loader stand in for the real ones.

They cover:
- The start message comes first.
- With no game running, only `start`, `load` and `exit` are accepted, and anything else shows the "No game running" message.
- `start 5` clears the screen and shows the map, legend and info with seed 5.
- A failed load shows `Load failed.`, and a successful load shows the map.
- `save` calls the saver and reports `Game saved.` or `Save failed.`.
- A successful move clears the screen and shows the map.
- A failed move or a clean on a clean tile shows an error and doesn't clear.
- `wait` clears the screen and then runs the enemies' turn.
- Dog moves are reported.
- Cleaning the last dust shows the victory message and ends the game.
- Running out of battery shows the defeat message.
- An unknown command with a game running shows `Unknown command.`.

Hand-made maps from `MapText.Parse` have no seed. `GameMode` now casts the seed to `int` whenever it shows a map, so a seedless map throws "Nullable object must have a value". The tests give their maps seed 0 through a small helper. This also means loading or starting a game on a seedless map crashes the presenter. The generator and save files always set a seed, so it shouldn't happen in normal play.
```
prompt:
```
Read CLAUDE.md and use it
In RobotVacuum.View there is GUIView. Your task is to implement it. You can not change any other files!

Use Raylib-cs.

* Draw the flat as a grid of tiles: walls, floor, dust, charger, robot, cat and dog must be distinguishable. Use the assets for render
* Show the status (turn, battery, AP, dust left) and the last five messages (`Dog bit the robot: battery 14/20.`). (here make a buffer - stack, that keeps 5 mssg, and overwites the old ones)
* Controls: arrow keys move, `Space` cleans, `Enter` ends the turn, `F5` saves to a save named `quick`, `F9` loads it.
* Show `Victory` or `Defeat` with the number of turns; `N` starts a new game.
```
answer:
```
Now verify compilation in a scratch copy (the real csproj stays untouched).

`GUIView` is implemented in [RobotVacuum.View/GUIView.cs](RobotVacuum.View/GUIView.cs), and it builds. I only compiled it in a scratch copy and never ran it, so the window, keys and rendering are untested. I changed no other file and made no commits.

**Blocker:** `RobotVacuum.View.csproj` has no Raylib-cs reference, and you told me not to touch other files. Your real project won't compile until you run this yourself:

```powershell
dotnet add RobotVacuum.View/RobotVacuum.View.csproj package Raylib-cs
```

The scratch build used that package, and nothing in the repo was changed for it.

**What it does**
- **Map:** It draws floor under every tile, then the wall, dust, charger, robot, cat or dog sprite on top. The tile size is scaled to fit whatever map size comes in. The images load from the repo's `assets/` folder, which it finds by walking up from the executable's folder.
- **Panel:** It shows turn, battery, AP and dust left, a legend with the sprites, and the key help. The last 5 messages sit in a fixed 5-slot buffer that overwrites the oldest entry.
- **Keys:**
  - Arrow keys send `move`, `Space` sends `clean`, and `Enter` sends `wait` (ends the turn).
  - `F5` sends `save quick`, `F9` sends `load quick`, and `N` sends `start`.
  - Closing the window sends `exit`.
- **Game over:** A full-window overlay shows `Victory` or `Defeat` with the turn count. While it is up, only `N` and `F9` work.

**Things to know**
- **Detecting the end:** The presenter has no end-of-game call on the view, so the view looks for "You won" or "You lost" in the messages it receives. If you reword those presenter messages, the overlay stops appearing.
- **Message wording:** Messages show exactly what the presenter sends, e.g. "Dog bit the robot, battery is now 14." Your example text, `Dog bit the robot: battery 14/20.`, would need a presenter change.
- **Stale final map:** After a win the presenter detaches before the last map update, so the map behind the overlay still shows the dust you just cleaned.
- **Starting the game:** `Program.cs` still uses `ConsoleView`. Using the GUI means passing `new GUIView()` there (the README mentions a `--gui` flag), and I didn't touch it.
- **Starting the game:** No game starts on its own. The window opens with a hint to press `N`.
```
prompt:
```
It doesn't work. I guess the problem is with the render - it loops and freezes
```
answer:
```
I found the likely cause and fixed it in [GUIView.cs](RobotVacuum.View/GUIView.cs). I haven't run it, so it still needs a check on your side.

**Cause:** Raylib only clears its "key pressed" state when a frame ends. My loop checked the keys first and returned the command before the frame was drawn. The presenter then called `ReadCommand` again, and Raylib still reported the key as pressed. So the same command was sent over and over without ever reaching a draw call. The window froze, and with `N` it would restart the game in a loop.

**Fix:** `ReadCommand` now draws a frame first and checks the keys afterwards. Every command goes through at least one `EndDrawing`, which clears the old key state and shows the updated game state.

If it still freezes, tell me what you pressed and whether the window ever drew anything.
```
prompt:
```
Great. But another problem with load and saves - I changed it to the path I am working with. It seems have problems with the load. File was created by the saver we are using. You can change only GUIView
```
answer:
```
Python isn't installed here, so I'll make the same edits with the Edit tool.

I may not have fixed this. I couldn't reproduce a load failure, so what I changed is a likely cause, not a confirmed one. The project builds, but I haven't run the game.

**What I checked:** I ran `JSONSaveService.Load` on every file in `saves/`, including `quick.json`, and all four loaded without errors. So the saver and loader work, and the problem is in how the view calls them.

**Why I think it failed:** You had `./saves/quick.json`, which is relative to the working directory the app starts in. When you launch from an IDE, that is usually the `bin/Debug/...` folder, not the repo root. Two things follow from that:
- `F5` would fail with "Save failed.", because the saver doesn't create the `saves` folder.
- `F9` would then look for a file that isn't there and show "Load failed."

None of the files in the repo's `saves/` folder were written today, which fits this.

**Change in [GUIView.cs](RobotVacuum.View/GUIView.cs):** On startup the view finds the repo's `assets/` folder and uses the `saves/` folder next to it. It creates that folder if it's missing. `F5` and `F9` now always use `<repo>/saves/quick.json`, whatever the working directory is.

If `F9` still fails, tell me what the message panel shows, such as "Load failed." or "No game running", and whether you pressed `F5` first in the same run. I need that to find the real cause.
```
prompt:
```
Now in program cs add choosing between the views. Console view is the default one. The gui 'dotnet run --project <your app> -- --gui' starts it; without --gui the console interface starts
```
answer:
```
I changed [Program.cs](RobotVacuum.App/Program.cs) to pick the view from the arguments:

```csharp
IRobotVacuumView view = args.Contains("--gui") ? new GUIView() : new ConsoleView();
new RobotVacuumPresenter(view, saveService, saveService).Run();
```

Running with `-- --gui` opens the GUI. Running without it starts the console interface. The app builds with 0 errors and 2 warnings, and I didn't run either view. I didn't look at what the 2 warnings are.

```powershell
dotnet run --project RobotVacuum.App -- --gui
```
```