using RobotVacuumMapStarter;

namespace RobotVacuum.Model;

public enum GameState { InProcess, Victory, Defeat }

public sealed record GameInfo(
    int Turn, 
    int Battery, int MaxBattery, 
    int AP, int APMax, 
    int Dust, 
    int Seed, 
    Map map);

public sealed class GameMode
{
    public event Action<string>? OnError;
    public event Action<GameInfo>? OnMapUpdate;
    public event Action<GameEvent>? OnPetTurn;
    
    public event Action? OnVictory;
    public event Action? OnDefeat;

    private GameState state;
    private readonly APCounter apCnt;
    private readonly TurnCounter turnCnt;

    private readonly Robot robot;
    private readonly List<IPet> pets = new();
    private readonly Map map;

    public GameMode(Map map)
    {
        apCnt =  new APCounter(2);
        turnCnt = new TurnCounter(1);
        this.map = map;
        robot = new Robot(map.RobotPosition, 20);
        foreach (var spawn in map.Pets)
            pets.Add(spawn.Kind == PetKind.Cat ? new Cat(spawn.Position, (this.map.Seed ?? 0)) : new Dog(spawn.Position));
        state = GameState.InProcess;
    }

    internal GameMode(GameState state, int ap, int apMax, int turn, Map map, int battery, int maxBattery)
        : this(map)
    {
        this.state = state;

        apCnt = new APCounter(apMax);
        while (apCnt.Value > ap) apCnt.Decrement();

        turnCnt = new TurnCounter(turn);

        robot = new Robot(map.RobotPosition, maxBattery);
        robot.ReceiveDamage(maxBattery - battery);
    }

    public void StartGame()
    {
        OnMapUpdate?.Invoke(RenderInformation());
    }
    
    public void MoveRobot(Position direction)
    {
        var target = robot.Pos with
        {
            X = robot.Pos.X + direction.X,
            Y = robot.Pos.Y + direction.Y,
        };

        var error = robot.Move(map, target);
        if (error != null)
        {
            OnError?.Invoke(((ErrorEvent)error).Message);
            return;
        }

        apCnt.Decrement();
        UpdateGameState();
        OnMapUpdate?.Invoke(RenderInformation());
    }

    public void Clean()
    {
        var error =  robot.Clean(map);
        if (error != null)
        {
            OnError?.Invoke(((ErrorEvent)error).Message);
            return;
        }

        apCnt.Decrement();
        UpdateGameState();
        OnMapUpdate?.Invoke(RenderInformation());
    }

    public void Wait()
    {
        while (apCnt.Value > 0)
            apCnt.Decrement();
    }

    public bool IsRobotTurn() => apCnt.Value > 0;

    public void EnemiesTurn()
    {
        foreach (var pet in pets)
        {
            var petEvent = pet.MakeTurn(robot, map);
            if (petEvent is ErrorEvent error) OnError?.Invoke(error.Message);
            else OnPetTurn?.Invoke(petEvent);
            
            UpdateGameState();
            if (state != GameState.InProcess) return;
        }

        robot.FinishTurn(map);
        UpdateGameState();
        apCnt.Reset();
        turnCnt.Increment();
        
        OnMapUpdate?.Invoke(RenderInformation());
    }

    private GameInfo RenderInformation()
    {
        return new GameInfo(
            turnCnt.Value, 
            robot.Battery, robot.MaxBattery, 
            apCnt.Value, apCnt.MaxValue, 
            map.Dust.Count, 
            (int)map.Seed, 
            map);
    }

    private void UpdateGameState()
    {
        if (state != GameState.InProcess) return;
            
        if (map.Dust.Count == 0)
        {
            state = GameState.Victory;
            OnVictory?.Invoke();
        }
        else if (robot.Battery <= 0)
        {
            state = GameState.Defeat;
            OnDefeat?.Invoke();
        }
    }

    public GameSnapshot Save() =>
        new(state, turnCnt.Value, apCnt.Value, apCnt.MaxValue, robot.Battery, robot.MaxBattery, map);
}
