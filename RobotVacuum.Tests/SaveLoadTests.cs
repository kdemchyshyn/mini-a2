using RobotVacuum.Infrastructure;
using RobotVacuum.Model;
using RobotVacuumMapStarter;
using Xunit;

namespace RobotVacuum.Tests;

public sealed class SaveLoadTests : IDisposable
{
    private readonly string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.json");
    private readonly JSONSaveService service = new();

    public void Dispose() => File.Delete(path);

    private GameMode SaveAndLoad(GameMode game)
    {
        Assert.True(service.Save(path, game));
        var loaded = service.Load(path);
        Assert.NotNull(loaded);
        return loaded;
    }

    private static void AssertSameState(GameSnapshot expected, GameSnapshot actual)
    {
        Assert.Equal(expected.State, actual.State);
        Assert.Equal(expected.Turn, actual.Turn);
        Assert.Equal(expected.AP, actual.AP);
        Assert.Equal(expected.APMax, actual.APMax);
        Assert.Equal(expected.Battery, actual.Battery);
        Assert.Equal(expected.BatteryMax, actual.BatteryMax);

        Map a = expected.Map, b = actual.Map;
        Assert.Equal(a.Seed, b.Seed);
        Assert.Equal((a.Width, a.Height), (b.Width, b.Height));
        for (var y = 0; y < a.Height; y++)
            for (var x = 0; x < a.Width; x++)
                Assert.Equal(a[x, y], b[x, y]);
        Assert.Equal(a.RobotPosition, b.RobotPosition);
        Assert.Equal(a.Dust.OrderBy(p => p.Y).ThenBy(p => p.X), b.Dust.OrderBy(p => p.Y).ThenBy(p => p.X));
        Assert.Equal(a.Pets, b.Pets);
    }

    [Fact]
    public void GeneratedGameIsRestoredInTheMiddleOfATurn()
    {
        var game = new GameMode(new MapGenerator().Generate(5));
        Assert.Null(game.MoveRobot(Direction.Right));

        var loaded = SaveAndLoad(game);

        AssertSameState(game.Save(), loaded.Save());
        Assert.Equal(1, loaded.Save().AP);
        Assert.Equal(19, loaded.Save().Battery);
    }

    [Fact]
    public void HandMadeGameKeepsChargerPetOrderAndBatteryAfterALoad()
    {
        var game = new GameMode(MapText.Parse("""
            #######
            #d..###
            #..#c##
            #...###
            #.....#
            #RC..*#
            #######
            """));
        // The dog walks down past the cat, so the pets are no longer in reading order.
        for (var i = 0; i < 3; i++)
        {
            game.Wait();
            game.EnemiesTurn();
        }
        Assert.Null(game.MoveRobot(Direction.Right));
        var before = game.Save();
        Assert.Equal(new[] { PetKind.Dog, PetKind.Cat }, before.Map.Pets.Select(p => p.Kind));
        Assert.True(before.Map.Pets[0].Position.Y > before.Map.Pets[1].Position.Y);
        Assert.Equal(Tile.Charger, before.Map[before.Map.RobotPosition]);
        Assert.True(before.Battery < 20);

        var loaded = SaveAndLoad(game);

        AssertSameState(before, loaded.Save());
    }

    [Fact]
    public void LoadedGameContinuesWithoutRefillingActionPoints()
    {
        var game = new GameMode(new MapGenerator().Generate(5));
        game.MoveRobot(Direction.Right);

        var loaded = SaveAndLoad(game);

        Assert.True(loaded.IsRobotTurn());
        Assert.Equal(1, loaded.Save().AP);
    }

    [Fact]
    public void LoadingAMissingFileFails()
    {
        Assert.Null(service.Load(path));
    }

    [Fact]
    public void LoadingGarbageFails()
    {
        File.WriteAllText(path, "not json");

        Assert.Null(service.Load(path));
    }

    [Fact]
    public void SavingToAMissingFolderFails()
    {
        var game = new GameMode(new MapGenerator().Generate(5));

        Assert.False(service.Save(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "x.json"), game));
    }
}
