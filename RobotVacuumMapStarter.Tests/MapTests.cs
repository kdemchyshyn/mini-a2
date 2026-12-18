using RobotVacuumMapStarter;
using Xunit;

namespace RobotVacuumMapStarter.Tests;

public sealed class MapGeneratorTests
{
    public static TheoryData<int> Seeds() => new(Enumerable.Range(0, 200));

    [Theory]
    [MemberData(nameof(Seeds))]
    public void EveryWalkableTileIsReachableFromTheRobot(int seed)
    {
        var map = new MapGenerator().Generate(seed);
        var reachable = Reachable(map, map.RobotPosition);

        for (var y = 0; y < map.Height; y++)
            for (var x = 0; x < map.Width; x++)
                if (map[x, y] != Tile.Wall)
                    Assert.Contains(new Position(x, y), reachable);
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void StartingPositionsDoNotOverlap(int seed)
    {
        var map = new MapGenerator().Generate(seed);
        var characters = map.Pets.Select(p => p.Position).Append(map.RobotPosition).ToArray();

        Assert.Equal(characters.Length, characters.Distinct().Count());
        Assert.NotEmpty(map.Dust);
        Assert.DoesNotContain(map.Dust, characters.Contains);
        Assert.All(characters, p => Assert.Equal(Tile.Floor, map[p]));
        Assert.All(map.Dust, p => Assert.Equal(Tile.Floor, map[p]));
    }

    [Fact]
    public void TheSameSeedGivesTheSameMap()
    {
        var generator = new MapGenerator();
        Assert.Equal(MapText.Render(generator.Generate(42)), MapText.Render(generator.Generate(42)));
    }

    private static HashSet<Position> Reachable(Map map, Position start)
    {
        var seen = new HashSet<Position> { start };
        var queue = new Queue<Position>(seen);
        while (queue.Count > 0)
            foreach (var next in queue.Dequeue().Neighbours())
                if (map.IsWalkable(next) && seen.Add(next))
                    queue.Enqueue(next);
        return seen;
    }
}

public sealed class MapTextTests
{
    private const string Sample = """
        ##########
        #R..#...*#
        #*.c#....#
        #..#.....#
        #C.*..d..#
        ##########
        """;

    [Fact]
    public void ParsesTheSampleMap()
    {
        var map = MapText.Parse(Sample);

        Assert.Equal(10, map.Width);
        Assert.Equal(6, map.Height);
        Assert.Equal(new Position(1, 1), map.RobotPosition);
        Assert.Equal(Tile.Charger, map[1, 4]);
        Assert.Equal([new Position(8, 1), new Position(1, 2), new Position(3, 4)], map.Dust);
        Assert.Equal([new PetSpawn(PetKind.Cat, new Position(3, 2)), new PetSpawn(PetKind.Dog, new Position(6, 4))],
            map.Pets);
    }

    [Fact]
    public void RenderIsTheInverseOfParse()
    {
        var expected = Sample.ReplaceLineEndings("\n") + "\n";
        Assert.Equal(expected, MapText.Render(MapText.Parse(Sample)).ReplaceLineEndings("\n"));
    }

    [Theory]
    [InlineData("#####\n#.*.#\n#####", "exactly one robot")]
    [InlineData("#####\n#R..#\n#####", "no dust")]
    [InlineData("#####\n#R*x#\n#####", "line 2, column 4")]
    [InlineData("#####\n#R*#\n#####", "not rectangular")]
    public void RejectsInvalidMaps(string text, string message)
    {
        var error = Assert.Throws<FormatException>(() => MapText.Parse(text));
        Assert.Contains(message, error.Message);
    }
}
