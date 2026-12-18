using RobotVacuum.Model;

namespace RobotVacuum.Presenter;

public interface IGameSaver
{
    bool Save(string path, GameMode game);
}
