using RobotVacuum.Model;
using RobotVacuumMapStarter;
using Xunit;

namespace RobotVacuum.Tests;

public sealed class PetTests
{
    private const string OpenRoom = """
        #######
        #R....#
        #..c..#
        #.....#
        #....*#
        #######
        """;

    private static readonly Position CatStart = new(3, 2);

    public static TheoryData<int> Seeds() => new(Enumerable.Range(0, 20));

    // Cat: with all four neighbours free the candidates are up, right, down, left. The first draw
    // of Random(seed) picks the tile and the second one decides on the dust (30 %).
    [Theory]
    [MemberData(nameof(Seeds))]
    public void CatMovesToTheTilePickedByItsSeedAndLeavesDustByTheSecondDraw(int seed)
    {
        var map = MapText.Parse(OpenRoom);
        var robot = new Robot(map.RobotPosition, 20);
        var random = new Random(seed);
        var candidates = new[] { new Position(3, 1), new Position(4, 2), new Position(3, 3), new Position(2, 2) };
        var expectedTile = candidates[random.Next(candidates.Length)];
        var expectedDust = random.NextDouble() < 0.3;

        var cat = new Cat(CatStart, seed);
        Assert.IsNotType<ErrorEvent>(cat.MakeTurn(robot, map));

        Assert.Equal(expectedTile, cat.Pos);
        Assert.Contains(new PetSpawn(PetKind.Cat, expectedTile), map.Pets);
        Assert.Equal(expectedDust, map.Dust.Contains(CatStart));
    }

    [Fact]
    public void TheSeedsCoverBothDustOutcomes()
    {
        var outcomes = Enumerable.Range(0, 20).Select(seed =>
        {
            var random = new Random(seed);
            random.Next(4);
            return random.NextDouble() < 0.3;
        }).ToHashSet();

        Assert.Equal(2, outcomes.Count);
    }

    [Fact]
    public void CatWithNoFreeNeighbourStays()
    {
        var map = MapText.Parse("""
            #####
            #.#*#
            #Rc##
            #####
            """);
        var cat = new Cat(new Position(2, 2), seed: 1);

        Assert.IsType<ErrorEvent>(cat.MakeTurn(new Robot(map.RobotPosition, 20), map));

        Assert.Equal(new Position(2, 2), cat.Pos);
    }

    [Fact]
    public void CatDoesNotLeaveDustOnACharger()
    {
        var map = MapText.Parse("""
            #######
            #R....#
            #.cC..#
            #....*#
            #######
            """);
        var charger = new Position(3, 2);
        // Move() draws the dust chance first, so pick a seed whose second draw says "leave dust".
        var seed = Enumerable.Range(0, 1000).First(s =>
        {
            var random = new Random(s);
            random.NextDouble();
            return random.NextDouble() < 0.3;
        });
        var cat = new Cat(new Position(2, 2), seed);

        Assert.Null(cat.Move(map, charger));
        Assert.Null(cat.Move(map, new Position(2, 2)));

        Assert.DoesNotContain(charger, map.Dust);
    }

    private const string DogRoom = """
        #########
        #R......#
        #.......#
        #*......#
        #########
        """;

    [Fact]
    public void DogStepsHorizontallyTowardsTheRobot()
    {
        var map = MapText.Parse(DogRoom.Replace("R......", "R...d.."));
        var robot = new Robot(map.RobotPosition, 20);
        var dog = new Dog(new Position(5, 1));

        Assert.IsNotType<ErrorEvent>(dog.MakeTurn(robot, map));

        Assert.Equal(new Position(4, 1), dog.Pos);
        Assert.Equal(20, robot.Battery);
    }

    [Fact]
    public void DogStepsVerticallyWhenInTheRobotsColumn()
    {
        var map = MapText.Parse("""
            #####
            #R..#
            #...#
            #d.*#
            #####
            """);
        var robot = new Robot(map.RobotPosition, 20);
        var dog = new Dog(new Position(1, 3));

        Assert.IsNotType<ErrorEvent>(dog.MakeTurn(robot, map));

        Assert.Equal(new Position(1, 2), dog.Pos);
        Assert.Equal(17, robot.Battery);
    }

    [Fact]
    public void DogBitesWhenItEndsNextToTheRobot()
    {
        var map = MapText.Parse(DogRoom.Replace("R......", "Rd....."));
        var robot = new Robot(map.RobotPosition, 20);
        var dog = new Dog(new Position(2, 1));

        Assert.IsNotType<ErrorEvent>(dog.MakeTurn(robot, map));

        Assert.Equal(new Position(2, 1), dog.Pos);
        Assert.Equal(17, robot.Battery);
    }

    [Fact]
    public void DogStepsAndBitesInTheSameTurn()
    {
        var map = MapText.Parse(DogRoom.Replace("R......", "R.d...."));
        var robot = new Robot(map.RobotPosition, 20);
        var dog = new Dog(new Position(3, 1));

        Assert.IsNotType<ErrorEvent>(dog.MakeTurn(robot, map));

        Assert.Equal(new Position(2, 1), dog.Pos);
        Assert.Equal(17, robot.Battery);
    }

    [Fact]
    public void BiteNeverTakesTheBatteryBelowZero()
    {
        var map = MapText.Parse(DogRoom.Replace("R......", "Rd....."));
        var robot = new Robot(map.RobotPosition, 2);
        var dog = new Dog(new Position(2, 1));

        dog.MakeTurn(robot, map);

        Assert.Equal(0, robot.Battery);
    }

    [Fact]
    public void DogBlockedByAWallStays()
    {
        var map = MapText.Parse("""
            #######
            #R#d..#
            #*....#
            #######
            """);
        var robot = new Robot(map.RobotPosition, 20);
        var dog = new Dog(new Position(3, 1));

        dog.MakeTurn(robot, map);

        Assert.Equal(new Position(3, 1), dog.Pos);
        Assert.Equal(20, robot.Battery);
    }
}
