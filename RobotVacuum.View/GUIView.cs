using System.Numerics;
using Raylib_cs;

namespace RobotVacuum.View;

public class GUIView : IRobotVacuumView
{
    private const int WindowW = 1100, WindowH = 700, PanelX = 720, MessageCapacity = 5;

    private readonly Dictionary<char, Texture2D> textures = new();
    private readonly string[] messages = new string[MessageCapacity];
    private int nextMessage, messageCount;

    private string[] map = [];
    private int turn, battery, maxBattery, ap, apMax, dust;
    private bool? victory;
    private bool windowOpen;
    private string savePath = "";

    public string[] ReadCommand()
    {
        if (!windowOpen) OpenWindow();

        while (!Raylib.WindowShouldClose())
        {
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.DarkGray);
            DrawMap();
            DrawPanel();
            if (victory is { } won) DrawResult(won);
            Raylib.EndDrawing();

            var command = PollKeys();
            if (command is not null) return command;
        }

        foreach (var texture in textures.Values) Raylib.UnloadTexture(texture);
        Raylib.CloseWindow();
        return ["exit"];
    }

    public void ShowMap(string[] tiles)
    {
        map = tiles;
        victory = null;
    }

    public void ShowLegend() { }

    public void ShowGameInfo(int turn, int battery, int maxBattery, int ap, int apMax, int dust, int seed)
    {
        this.turn = turn;
        this.battery = battery;
        this.maxBattery = maxBattery;
        this.ap = ap;
        this.apMax = apMax;
        this.dust = dust;
    }

    public void Show(string message)
    {
        if (message.Contains("You won")) victory = true;
        else if (message.Contains("You lost")) victory = false;
        Push(message);
    }

    public void ShowError(string message) => Push(message);

    public void ShowStartMssg() => Push("N: new game   F9: load");

    public void ClearScreen() { }

    private void Push(string message)
    {
        messages[nextMessage] = message;
        nextMessage = (nextMessage + 1) % MessageCapacity;
        messageCount = Math.Min(messageCount + 1, MessageCapacity);
    }

    private void OpenWindow()
    {
        Raylib.InitWindow(WindowW, WindowH, "Robot Vacuum");
        Raylib.SetTargetFPS(60);
        var dir = FindAssets();
        var saves = Path.Combine(Directory.GetParent(dir)!.FullName, "saves");
        Directory.CreateDirectory(saves);
        savePath = Path.Combine(saves, "quick.json");
        foreach (var (symbol, file) in new[]
                 {
                     ('#', "wall"), ('.', "floor"), ('*', "dust"), ('C', "charger"),
                     ('R', "robot"), ('c', "cat"), ('d', "dog")
                 })
            textures[symbol] = Raylib.LoadTexture(Path.Combine(dir, file + ".png"));
        windowOpen = true;
    }

    private static string FindAssets()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var assets = Path.Combine(dir.FullName, "assets");
            if (File.Exists(Path.Combine(assets, "floor.png"))) return assets;
        }
        throw new DirectoryNotFoundException("The assets folder was not found.");
    }

    private string[]? PollKeys()
    {
        if (Raylib.IsKeyPressed(KeyboardKey.N)) return ["start"];
        if (Raylib.IsKeyPressed(KeyboardKey.F9)) return ["load", savePath];
        if (victory is not null) return null;

        if (Raylib.IsKeyPressed(KeyboardKey.Up)) return ["move", "up"];
        if (Raylib.IsKeyPressed(KeyboardKey.Down)) return ["move", "down"];
        if (Raylib.IsKeyPressed(KeyboardKey.Left)) return ["move", "left"];
        if (Raylib.IsKeyPressed(KeyboardKey.Right)) return ["move", "right"];
        if (Raylib.IsKeyPressed(KeyboardKey.Space)) return ["clean"];
        if (Raylib.IsKeyPressed(KeyboardKey.Enter)) return ["wait"];
        if (Raylib.IsKeyPressed(KeyboardKey.F5)) return ["save", savePath];
        return null;
    }

    private void DrawMap()
    {
        if (map.Length == 0) return;

        var size = Math.Min((PanelX - 20) / map[0].Length, (WindowH - 20) / map.Length);
        for (var y = 0; y < map.Length; y++)
            for (var x = 0; x < map[y].Length; x++)
            {
                var c = map[y][x];
                if (c != '#') DrawTile('.', 10 + x * size, 10 + y * size, size);
                if (c != '.') DrawTile(c, 10 + x * size, 10 + y * size, size);
            }
    }

    private void DrawTile(char symbol, int x, int y, int size) =>
        Raylib.DrawTexturePro(textures[symbol], new Rectangle(0, 0, 128, 128),
            new Rectangle(x, y, size, size), Vector2.Zero, 0, Color.White);

    private void DrawPanel()
    {
        Raylib.DrawText($"Turn: {turn}", PanelX, 20, 24, Color.White);
        Raylib.DrawText($"Battery: {battery}/{maxBattery}", PanelX, 55, 24, Color.White);
        Raylib.DrawText($"AP: {ap}/{apMax}", PanelX, 90, 24, Color.White);
        Raylib.DrawText($"Dust left: {dust}", PanelX, 125, 24, Color.White);

        Raylib.DrawText("Messages:", PanelX, 190, 20, Color.LightGray);
        for (var i = 0; i < messageCount; i++)
            Raylib.DrawText(messages[(nextMessage - messageCount + i + MessageCapacity) % MessageCapacity],
                PanelX, 220 + i * 28, 18, Color.White);

        var legend = new[] { ('R', "Robot"), ('.', "Floor"), ('*', "Dust"), ('#', "Wall"), ('C', "Charger"), ('c', "Cat"), ('d', "Dog") };
        for (var i = 0; i < legend.Length; i++)
        {
            DrawTile(legend[i].Item1, PanelX, 400 + i * 36, 32);
            Raylib.DrawText(legend[i].Item2, PanelX + 42, 406 + i * 36, 20, Color.White);
        }

        Raylib.DrawText("Arrows: move   Space: clean   Enter: end turn", PanelX, 660, 16, Color.LightGray);
        Raylib.DrawText("F5: save   F9: load   N: new game", PanelX, 680, 16, Color.LightGray);
    }

    private void DrawResult(bool won)
    {
        Raylib.DrawRectangle(0, 0, WindowW, WindowH, new Color(0, 0, 0, 170));
        var title = won ? "Victory" : "Defeat";
        var turns = $"Turns: {turn}";
        var hint = "Press N for a new game";
        Raylib.DrawText(title, (WindowW - Raylib.MeasureText(title, 80)) / 2, 230, 80, won ? Color.Gold : Color.Red);
        Raylib.DrawText(turns, (WindowW - Raylib.MeasureText(turns, 36)) / 2, 340, 36, Color.White);
        Raylib.DrawText(hint, (WindowW - Raylib.MeasureText(hint, 24)) / 2, 400, 24, Color.LightGray);
    }
}
