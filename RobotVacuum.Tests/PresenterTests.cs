using RobotVacuum.Model;
using RobotVacuum.Presenter;
using RobotVacuum.View;
using RobotVacuumMapStarter;
using Xunit;

namespace RobotVacuum.Tests;

public sealed class PresenterTests
{
    private const string OpenMap = """
        #####
        #R.*#
        #####
        """;

    private sealed class FakeView(IEnumerable<string> commands) : IRobotVacuumView
    {
        private readonly Queue<string> commands = new(commands);
        public readonly List<string> Log = new();

        public string[] ReadCommand() =>
            commands.Count == 0 ? ["exit"] : commands.Dequeue().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        public void ShowMap(string[] tiles) => Log.Add("map");
        public void ShowLegend() => Log.Add("legend");
        public void ShowGameInfo(int turn, int battery, int maxBattery, int ap, int apMax, int dust, int seed) =>
            Log.Add($"info {turn} {battery}/{maxBattery} {ap}/{apMax} {dust} {seed}");
        public void Show(string message) => Log.Add($"show {message}");
        public void ShowError(string message) => Log.Add($"error {message}");
        public void ShowStartMssg() => Log.Add("start-message");
        public void ClearScreen() => Log.Add("clear");
    }

    private sealed class FakeStorage(GameMode? toLoad = null, bool saveResult = true) : IGameSaver, IGameLoader
    {
        public string? SavedPath;
        public string? LoadedPath;

        public bool Save(string path, GameMode game)
        {
            SavedPath = path;
            return saveResult;
        }

        public GameMode? Load(string path)
        {
            LoadedPath = path;
            return toLoad;
        }
    }

    private static List<string> Run(FakeStorage storage, params string[] commands)
    {
        var view = new FakeView(commands);
        new RobotVacuumPresenter(view, storage, storage).Run();
        return view.Log;
    }

    private static List<string> Run(params string[] commands) => Run(new FakeStorage(), commands);

    // GameMode reports the map seed, so a hand-made map needs one.
    private static Map Seeded(string text)
    {
        var m = MapText.Parse(text);
        var tiles = new Tile[m.Height, m.Width];
        for (var y = 0; y < m.Height; y++)
            for (var x = 0; x < m.Width; x++)
                tiles[y, x] = m[x, y];
        return new Map(tiles, 0, m.RobotPosition, m.Dust, m.Pets);
    }

    private static GameMode Game(string map) => new(Seeded(map));

    [Fact]
    public void ShowsTheStartMessageFirst()
    {
        Assert.Equal("start-message", Run("exit")[0]);
    }

    [Fact]
    public void WithoutAGameOnlyStartLoadAndExitAreAllowed()
    {
        var log = Run("move up", "clean", "wait", "save a.json", "bogus");

        Assert.Equal(5, log.Count(l => l == "show No game running. Use: start [seed]"));
    }

    [Fact]
    public void StartShowsTheMapLegendAndInfoWithTheGivenSeed()
    {
        var log = Run("start 5");

        Assert.Equal(new[] { "start-message", "clear", "map", "legend" }, log.Take(4));
        Assert.StartsWith("info 1 20/20 2/2 ", log[4]);
        Assert.EndsWith(" 5", log[4]);
    }

    [Fact]
    public void FailedLoadShowsAMessage()
    {
        var storage = new FakeStorage();

        var log = Run(storage, "load a.json");

        Assert.Equal("a.json", storage.LoadedPath);
        Assert.Contains("show Load failed.", log);
    }

    [Fact]
    public void LoadShowsTheLoadedGame()
    {
        var log = Run(new FakeStorage(Game(OpenMap)), "load a.json");

        Assert.Equal(new[] { "start-message", "clear", "map", "legend" }, log.Take(4));
    }

    [Fact]
    public void SaveUsesTheSaverAndReportsTheResult()
    {
        var ok = new FakeStorage(Game(OpenMap));
        Assert.Contains("show Game saved.", Run(ok, "load a.json", "save b.json"));
        Assert.Equal("b.json", ok.SavedPath);

        var bad = new FakeStorage(Game(OpenMap), saveResult: false);
        Assert.Contains("show Save failed.", Run(bad, "load a.json", "save b.json"));
    }

    [Fact]
    public void SuccessfulMoveClearsTheScreenAndShowsTheMap()
    {
        var log = Run(new FakeStorage(Game(OpenMap)), "load a.json", "move right");

        Assert.Equal(new[] { "clear", "map", "legend" }, log.Skip(5).Take(3));
        Assert.Equal("info 1 19/20 1/2 1 0", log[8]);
    }

    [Fact]
    public void FailedMoveShowsTheErrorWithoutClearing()
    {
        var log = Run(new FakeStorage(Game(OpenMap)), "load a.json", "move left");

        Assert.Equal(1, log.Count(l => l == "clear"));
        Assert.Single(log, l => l.StartsWith("error"));
    }

    [Fact]
    public void CleaningCleanFloorShowsTheError()
    {
        var log = Run(new FakeStorage(Game(OpenMap)), "load a.json", "clean");

        Assert.Single(log, l => l.StartsWith("error"));
    }

    [Fact]
    public void WaitClearsTheScreenThenRunsTheEnemiesTurn()
    {
        var log = Run(new FakeStorage(Game(OpenMap)), "load a.json", "wait");

        Assert.Equal(new[] { "clear", "map", "legend", "info 2 20/20 2/2 1 0" }, log.Skip(5));
    }

    [Fact]
    public void PetMovesAreReported()
    {
        var log = Run(new FakeStorage(Game("""
            #######
            #R...d#
            #....*#
            #######
            """)), "load a.json", "wait");

        Assert.Contains(log, l => l.StartsWith("show Dog moved to"));
    }

    [Fact]
    public void CleaningTheLastDustShowsVictoryAndEndsTheGame()
    {
        var log = Run(new FakeStorage(Game("""
            #####
            #R*.#
            #####
            """)), "load a.json", "move right", "clean", "move right");

        Assert.Contains("show All the dust is gone. You won!", log);
        Assert.Equal("show No game running. Use: start [seed]", log[^1]);
    }

    [Fact]
    public void RunningOutOfBatteryShowsDefeat()
    {
        var game = new GameMode(GameState.InProcess, ap: 2, apMax: 2, turn: 1, Seeded(OpenMap), battery: 1,
            maxBattery: 20);

        var log = Run(new FakeStorage(game), "load a.json", "move right");

        Assert.Contains("show The battery is dead and dust is left. You lost.", log);
    }

    [Fact]
    public void UnknownCommandWithAGameIsReported()
    {
        var log = Run(new FakeStorage(Game(OpenMap)), "load a.json", "bogus");

        Assert.Contains("show Unknown command.", log);
    }
}
