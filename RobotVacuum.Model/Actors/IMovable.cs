using RobotVacuumMapStarter;

namespace RobotVacuum.Model;

public interface IMovable
{
    Position Pos { get; }
    GameEvent? Move(Map map, Position position);
}
