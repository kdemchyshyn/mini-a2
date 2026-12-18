using RobotVacuumMapStarter;

namespace RobotVacuum.Model;

public interface IPet : IMovable
{
    PetKind Kind { get; }
    GameEvent MakeTurn(Robot robot, Map map);
}
