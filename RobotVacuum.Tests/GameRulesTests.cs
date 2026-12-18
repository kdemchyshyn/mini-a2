using RobotVacuum.Model;
using RobotVacuumMapStarter;
using Xunit;

namespace RobotVacuum.Tests;

public sealed class GameRulesTests
{
    private static GameMode Game(string map) => new(MapText.Parse(map));

    private static GameMode Game(string map, int ap, int battery) =>
        new(GameState.InProcess, ap, apMax: 2, turn: 1, MapText.Parse(map), battery, maxBattery: 20);

    private static void AssertNothingSpent(GameMode game)
    {
        var s = game.Save();
        Assert.Equal(2, s.AP);
        Assert.Equal(20, s.Battery);
        Assert.Equal(1, s.Turn);
    }

    [Fact]
    public void MovingIntoAWallCostsNothing()
    {
        var game = Game("""
            #####
            #R.*#
            #####
            """);

        string? error = null;
        game.OnError += m => error = m;
        game.MoveRobot(new Position(0, -1));
        Assert.NotNull(error);

        AssertNothingSpent(game);
        Assert.Equal(new Position(1, 1), game.Save().Map.RobotPosition);
    }

    [Fact]
    public void MovingIntoAPetCostsNothing()
    {
        var game = Game("""
            ######
            #Rd.*#
            ######
            """);

        string? error = null;
        game.OnError += m => error = m;
        game.MoveRobot(new Position(1, 0));
        Assert.NotNull(error);

        AssertNothingSpent(game);
    }

    [Fact]
    public void CleaningCleanFloorCostsNothing()
    {
        var game = Game("""
            #####
            #R.*#
            #####
            """);

        string? error = null;
        game.OnError += m => error = m;
        game.Clean();
        Assert.NotNull(error);

        AssertNothingSpent(game);
    }

    [Fact]
    public void AMoveCostsOneActionPointAndOneBattery()
    {
        var game = Game("""
            #####
            #R.*#
            #####
            """);

        game.MoveRobot(new Position(1, 0));

        var s = game.Save();
        Assert.Equal(1, s.AP);
        Assert.Equal(19, s.Battery);
    }

    [Fact]
    public void RobotCharges5AfterTheTurnOnAChargerCappedAtMax()
    {
        var map = MapText.Parse("""
            #####
            #RC*#
            #####
            """);
        var charger = new Position(2, 1);

        var onCharger = new Robot(charger, 20);
        onCharger.ReceiveDamage(10);
        onCharger.FinishTurn(map);
        Assert.Equal(15, onCharger.Battery);

        onCharger.ReceiveDamage(1);
        onCharger.FinishTurn(map);
        onCharger.FinishTurn(map);
        Assert.Equal(20, onCharger.Battery);

        var offCharger = new Robot(map.RobotPosition, 20);
        offCharger.ReceiveDamage(10);
        offCharger.FinishTurn(map);
        Assert.Equal(10, offCharger.Battery);
    }

    [Fact]
    public void EndingTheTurnOnAChargerChargesTheRobot()
    {
        var game = Game("""
            #####
            #RC*#
            #####
            """);

        game.MoveRobot(new Position(1, 0));
        Assert.Equal(19, game.Save().Battery);
        game.Wait();
        game.EnemiesTurn();

        var s = game.Save();
        Assert.Equal(20, s.Battery);
        Assert.Equal(2, s.Turn);
        Assert.Equal(2, s.AP);
    }

    [Fact]
    public void CleaningTheLastDustIsVictory()
    {
        var game = Game("""
            #####
            #R*.#
            #####
            """);

        game.MoveRobot(new Position(1, 0));
        game.Clean();

        Assert.Equal(GameState.Victory, game.Save().State);
    }

    [Fact]
    public void CleaningTheLastDustWithAnEmptyBatteryIsVictory()
    {
        var game = Game("""
            #####
            #R*.#
            #####
            """, ap: 2, battery: 2);

        game.MoveRobot(new Position(1, 0));
        game.Clean();

        var s = game.Save();
        Assert.Equal(0, s.Battery);
        Assert.Equal(GameState.Victory, s.State);
    }

    [Fact]
    public void AnEmptyBatteryWithDustLeftIsDefeat()
    {
        var game = Game("""
            #####
            #R.*#
            #####
            """, ap: 2, battery: 1);

        game.MoveRobot(new Position(1, 0));

        var s = game.Save();
        Assert.Equal(0, s.Battery);
        Assert.Equal(GameState.Defeat, s.State);
    }

    [Fact]
    public void ABiteThatEmptiesTheBatteryIsDefeat()
    {
        var game = Game("""
            ######
            #Rd.*#
            ######
            """, ap: 2, battery: 3);

        game.Wait();
        game.EnemiesTurn();

        var s = game.Save();
        Assert.Equal(0, s.Battery);
        Assert.Equal(GameState.Defeat, s.State);
    }
}
