using RobotVacuum.Model;
using RobotVacuum.View;
using RobotVacuumMapStarter;

namespace RobotVacuum.Presenter;

public sealed class RobotVacuumPresenter
{
    private readonly IRobotVacuumView view;
    private GameMode? game;
    private bool enemiesTurn;

    private readonly Dictionary<string, Position> dirMapping = new()
    {
        ["up"] = new Position(0, -1),
        ["down"] = new Position(0, 1),
        ["left"] = new Position(-1, 0),
        ["right"] = new Position(1, 0),
    };

    private readonly IGameSaver saver;
    private readonly IGameLoader loader;

    public RobotVacuumPresenter(IRobotVacuumView view, IGameSaver saver, IGameLoader loader)
    {
        this.view = view;
        this.saver = saver;
        this.loader = loader;
    }

    public void Run()
    {
        view.ShowStartMssg();

        while (true)
        {
            if (game is not null && !game.IsRobotTurn())
            {
                view.ClearScreen();
                enemiesTurn = true;
                game.EnemiesTurn();
                enemiesTurn = false;
                continue;
            }

            var parts = view.ReadCommand();
            if (parts.Length == 0) continue;

            var command = parts[0];
            if (command is "exit") break;

            if (game is null)
            {
                switch (command)
                {
                    case "start":
                        Start(parts);
                        break;
                    case "load":
                        Load(parts[1]);
                        break;
                    default:
                        view.Show("No game running. Use: start [seed]");
                        break;
                }
                continue;
            }

            switch (command)
            {
                case "start":
                    UnAttach();
                    Start(parts);
                    break;
                case "load":
                    Load(parts[1]);
                    break;
                case "save":
                    view.Show(saver.Save(parts[1], game) ? "Game saved." : "Save failed.");
                    break;
                case "move":
                    game.MoveRobot(dirMapping[parts[1]]);
                    break;
                case "clean":
                    game.Clean();
                    break;
                case "wait":
                    game.Wait();
                    break;
                default:
                    view.Show("Unknown command.");
                    break;
            }
        }
    }

    private void Start(string[] parts)
    {
        var seed = parts.Length == 1 ? Environment.TickCount : int.Parse(parts[1]);
        Attach(new GameMode(new MapGenerator().Generate(seed)));
    }

    private void Load(string path)
    {
        var loaded = loader.Load(path);
        if (loaded is null)
        {
            view.Show("Load failed.");
            return;
        }

        if (game is not null) UnAttach();
        Attach(loaded);
    }

    private void Attach(GameMode newGame)
    {
        game = newGame;
        game.OnError += OnError;
        game.OnMapUpdate += OnMapUpdate;
        game.OnPetTurn += OnPetTurn;
        game.OnVictory += OnVictory;
        game.OnDefeat += OnDefeat;
        
        game.StartGame();
    }
    
    private void UnAttach()
    {
        game.OnError -= OnError;
        game.OnMapUpdate -= OnMapUpdate;
        game.OnPetTurn -= OnPetTurn;
        game.OnVictory -= OnVictory;
        game.OnDefeat -= OnDefeat;
        game = null;
    }
    
    private void OnMapUpdate(GameInfo info)
    {
        if (!enemiesTurn) view.ClearScreen();
        view.ShowMap(MapText.Render(info.map).ReplaceLineEndings("\n").Split('\n', StringSplitOptions.RemoveEmptyEntries));
        view.ShowLegend();
        view.ShowGameInfo(info.Turn, info.Battery, info.MaxBattery, info.AP, info.APMax, info.Dust, info.Seed);
    }

    private void OnPetTurn(GameEvent result)
    {
        switch (result)
        {
            case CatTurnEvent cat:
                view.Show($"Cat moved to ({cat.Pos.X}, {cat.Pos.Y}) and {(cat.leftDust ? "" : "not ")}left dust.");
                break;

            case DogTurnEvent dog:
                view.Show($"Dog moved to ({dog.Pos.X}, {dog.Pos.Y}).");
                if (dog.Bite)
                    view.Show($"Dog bit the robot, battery is now {dog.Battery}.");
                break;

            case ErrorEvent error:
                if (!string.IsNullOrEmpty(error.Message))
                    view.ShowError(error.Message);
                break;
        }

    }

    private void OnError(string message)
    {
        view.ShowError(message);
    }
    
    private void OnVictory()
    {
        view.Show("All the dust is gone. You won!");
        UnAttach();
    }
    
    private void OnDefeat()
    {
        view.Show("The battery is dead and dust is left. You lost.");
        UnAttach();
    }
}
