namespace RobotVacuum.Model;

public interface IGameSaver
{
    bool Save(string path, GameMode game);
}
