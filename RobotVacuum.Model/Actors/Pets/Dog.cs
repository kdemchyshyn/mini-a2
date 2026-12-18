using RobotVacuumMapStarter;

namespace RobotVacuum.Model;

public sealed record DogTurnEvent(PetKind Kind, Position Pos, bool Bite, int Battery) : GameEvent;

public sealed class Dog : IPet
{
    private const int BiteDamage = 3;

    public Position Pos { get; private set; }
    public PetKind Kind => PetKind.Dog;

    public Dog(Position pos) => Pos = pos;

    public GameEvent MakeTurn(Robot robot, Map map)
    {
        var step = StepTowards(robot.Pos);
        var blocked = !map.IsWalkable(step) || step == robot.Pos ||
                      map.Pets.Any(pet => pet.Position == step);

        if (step != Pos && !blocked && Move(map, step) != null)
            return new ErrorEvent("");

        bool bite = false;
        if (Pos.Neighbours().Contains(robot.Pos))
        {
            BiteRobot(robot); 
            bite = true;
        }
        
        return new DogTurnEvent(Kind, Pos, bite, (bite ? robot.Battery : 0));
    }

    public GameEvent? Move(Map map, Position position)
    {
        if (!map.ChangePetPosition(Pos, position))
        {
            return new ErrorEvent($"Cannot move dog from {Pos} to {position}.");
        }
        
        Pos = position;
        return null;
    }

    private void BiteRobot(Robot robot)
    {
        robot.ReceiveDamage(BiteDamage);
    }

    private Position StepTowards(Position target)
    {
        if (target.X != Pos.X) return Pos with { X = Pos.X + Math.Sign(target.X - Pos.X) };
        if (target.Y != Pos.Y) return Pos with { Y = Pos.Y + Math.Sign(target.Y - Pos.Y) };
        return Pos;
    }
}
