namespace RobotVacuum.View;

public interface IRobotVacuumView
{
    string[] ReadCommand();
    void ShowMap(string[] tiles);
    void ShowLegend();
    void ShowGameInfo(int turn, int battery, int maxBattery, int ap, int apMax, int dust, int seed);
    void Show(string message);
    void ShowError(string message);

    void ShowStartMssg();
    void ClearScreen();
}
