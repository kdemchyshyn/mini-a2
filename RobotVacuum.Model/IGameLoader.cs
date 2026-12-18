namespace RobotVacuum.Model;

public interface IGameLoader
{
    GameMode? Load(string path);
}
