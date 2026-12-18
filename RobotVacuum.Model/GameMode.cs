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

    public GameEvent? MoveRobot(Direction direction)
    {
        var target = robot.Pos with
        {
            X = robot.Pos.X + (direction.Axis == 0 ? direction.Step : 0),
            Y = robot.Pos.Y + (direction.Axis == 1 ? direction.Step : 0),
        };

        var error = robot.Move(map, target);
        if (error != null) return error;

        apCnt.Decrement();
        UpdateGameState();
        return null;
    }

    public GameEvent? Clean()
    {
        var error =  robot.Clean(map);
        if (error != null) return error;

        apCnt.Decrement();
        UpdateGameState();
        return null;
    }

    public bool Wait()
    {
        while (apCnt.Value > 0)
            apCnt.Decrement();
        return true;
    }

    public bool IsRobotTurn() => apCnt.Value > 0;

    public IReadOnlyList<GameEvent> EnemiesTurn()
    {
        var enemiesEvents = new List<GameEvent>();
        
        foreach (var pet in pets)
        {
            enemiesEvents.Add(pet.MakeTurn(robot, map));
            UpdateGameState();
            
            if (state != GameState.InProcess) return enemiesEvents;
        }

        robot.FinishTurn(map);
        UpdateGameState();
        apCnt.Reset();
        turnCnt.Increment();
        return enemiesEvents;
    }

    public GameInfo RenderInformation()
    {
        return new GameInfo(
            turnCnt.Value, 
            robot.Battery, robot.MaxBattery, 
            apCnt.Value, apCnt.MaxValue, 
            map.Dust.Count, 
            (int)map.Seed, 
            map);
    }

    public GameState UpdateGameState()
    {
        if (state != GameState.InProcess) return state;

        if (map.Dust.Count == 0)
            state = GameState.Victory;
        else if (robot.Battery <= 0)
            state = GameState.Defeat;

        return state;
    }

    public GameSnapshot Save() =>
        new(state, turnCnt.Value, apCnt.Value, apCnt.MaxValue, robot.Battery, robot.MaxBattery, map);
}
