using RobotVacuum.Model;

namespace RobotVacuum.Presenter;

public interface IGameLoader
{
    GameMode? Load(string path);
}
