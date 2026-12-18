using RobotVacuumMapStarter;

namespace RobotVacuum.Model;

public sealed record CatTurnEvent(PetKind Kind, Position Pos, bool leftDust) : GameEvent;

public sealed class Cat : IPet
{
    private Random random;
    private const double DustChance = 0.3;

    public Position Pos { get; private set; }
    public PetKind Kind => PetKind.Cat;

    public Cat(Position pos, int seed)
    {
        random = new Random(seed);
        Pos = pos;
    }

    public GameEvent MakeTurn(Robot robot, Map map)
    {
        var available = Pos.Neighbours()
            .Where(map.IsWalkable)
            .Where(p => p != robot.Pos && map.Pets.All(pet => pet.Position != p))
            .ToArray();
        
        if (available.Length == 0) return new ErrorEvent("");;
        
        var target = available[random.Next(available.Length)];

        var leftDust = LeaveDust(map) && map.ModifyDust(Pos, add: true);

        var moveEvent = Move(map, target);
        if (moveEvent != null)
        {
            return moveEvent;
        }
        
        return new CatTurnEvent(Kind, Pos, leftDust);
    }

    public GameEvent? Move(Map map, Position position)
    {
        var from = Pos;

        if (!map.ChangePetPosition(from, position))
        {
            return new ErrorEvent($"Cannot move cat from {from} to {position}.");
        }
            
        Pos = position;
        return null;
    }

    private bool LeaveDust(Map map) => random.NextDouble() < DustChance;
}
