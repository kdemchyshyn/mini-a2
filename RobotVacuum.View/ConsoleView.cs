namespace RobotVacuum.View;

public sealed class ConsoleView : IRobotVacuumView
{
    public string[] ReadCommand() => Parse();

    public void ShowMap(string[] tiles)
    {
        foreach (var row in tiles)
            Console.WriteLine(row);
    }

    public void ShowLegend()
    {
        Console.WriteLine("R Robot   . Floor   * Dust   # Wall   C Charger   c Cat   d Dog");
        Console.WriteLine();
    }

    public void ShowGameInfo(int turn, int battery, int maxBattery, int ap, int apMax, int dust, int seed) =>
        Console.WriteLine($"Turn: {turn}   " +
                          $"Battery: {battery}/{maxBattery}   " +
                          $"AP: {ap}/{apMax}   " +
                          $"Dust left:{dust}   " +
                          $"Seed: {seed}");

    public void Show(string message) => Console.WriteLine(message);

    public void ShowError(string message) => Console.Error.WriteLine(message);

    public void ShowStartMssg() =>
        Console.WriteLine("Commands:\n" +
                          " - start [seed]\n" +
                          " - move <up|down|left|right>\n" +
                          " - clean\n" +
                          " - wait\n" +
                          " - save <path>\n" +
                          " - load <path>\n" +
                          " - exit");

    private string[] Parse()
    {
        Console.Write("> ");
        var line = Console.ReadLine();
        if (line is null) return [""];

        var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return [];

        parts[0] = parts[0].ToLowerInvariant();
        switch (parts[0])
        {
            case "start" when parts.Length > 2 || (parts.Length == 2 && !int.TryParse(parts[1], out _)):
                Console.WriteLine("Usage: start [seed]");
                return [];

            case "move":
                if (parts.Length != 2 || !Directions.Contains(parts[1].ToLowerInvariant()))
                {
                    Console.WriteLine("Usage: move <up|down|left|right>");
                    return [];
                }
                parts[1] = parts[1].ToLowerInvariant();
                break;

            case "save" or "load" when parts.Length != 2:
                Console.WriteLine($"Usage: {parts[0]} <path>");
                return [];
        }

        return parts;
    }
    
    public void ClearScreen() => Console.Clear();

    private static readonly string[] Directions = ["up", "down", "left", "right"];
}
