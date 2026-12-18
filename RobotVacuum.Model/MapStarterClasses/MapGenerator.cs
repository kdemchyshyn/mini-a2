namespace RobotVacuumMapStarter;

// Creates a flat of three rooms joined by doorways, with furniture, one charger,
// dust, one cat and one dog. Every walkable tile stays reachable from every other.
public sealed class MapGenerator
{
    public Map Generate(int seed, int width = 20, int height = 10)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 12);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, 8);

        var random = new Random(seed);
        var tiles = new Tile[height, width];
        for (var y = 1; y < height - 1; y++)
            for (var x = 1; x < width - 1; x++)
                tiles[y, x] = Tile.Floor;

        var doors = new List<Position>();

        // A vertical wall splits the flat; a horizontal wall splits one of its halves.
        var splitX = random.Next(width / 3, width * 2 / 3);
        for (var y = 1; y < height - 1; y++)
            tiles[y, splitX] = Tile.Wall;
        var splitY = random.Next(3, height - 3);

        // The doorway in the vertical wall must not face the end of the horizontal wall.
        var doorY = random.Next(1, height - 2);
        if (doorY >= splitY) doorY++;
        doors.Add(new Position(splitX, doorY));

        var (fromX, toX) = random.Next(2) == 0 ? (1, splitX - 1) : (splitX + 1, width - 2);
        for (var x = fromX; x <= toX; x++)
            tiles[splitY, x] = Tile.Wall;
        doors.Add(new Position(random.Next(fromX, toX + 1), splitY));
        foreach (var door in doors)
            tiles[door.Y, door.X] = Tile.Floor;

        AddFurniture(tiles, doors, random, count: random.Next(3, 6));

        var free = Walkable(tiles).Where(p => !NearAny(p, doors)).ToList();
        Shuffle(free, random);
        var next = 0;

        var charger = free[next++];
        tiles[charger.Y, charger.X] = Tile.Charger;
        var robot = free[next++];

        // The dog starts at least four steps away from the robot.
        var dogIndex = free.FindIndex(next, p => Distance(p, robot) >= 4);
        if (dogIndex < 0) dogIndex = next;
        var dog = free[dogIndex];
        free.RemoveAt(dogIndex);
        var cat = free[next++];

        var dust = free.Skip(next).Take(random.Next(5, 9)).ToArray();

        return new Map(tiles, seed, robot, dust,
            [new PetSpawn(PetKind.Cat, cat), new PetSpawn(PetKind.Dog, dog)]);
    }

    private static void AddFurniture(Tile[,] tiles, List<Position> doors, Random random, int count)
    {
        var height = tiles.GetLength(0);
        var width = tiles.GetLength(1);
        for (int placed = 0, attempts = 0; placed < count && attempts < 200; attempts++)
        {
            var horizontal = random.Next(2) == 0;
            var length = random.Next(1, 3);
            var start = new Position(random.Next(1, width - 1), random.Next(1, height - 1));
            var cells = Enumerable.Range(0, length)
                .Select(i => horizontal ? start with { X = start.X + i } : start with { Y = start.Y + i })
                .ToArray();

            if (cells.Any(c => c.X >= width - 1 || c.Y >= height - 1 ||
                               tiles[c.Y, c.X] != Tile.Floor || NearAny(c, doors)))
                continue;

            foreach (var c in cells) tiles[c.Y, c.X] = Tile.Wall;
            if (IsConnected(tiles))
            {
                placed++;
                continue;
            }
            foreach (var c in cells) tiles[c.Y, c.X] = Tile.Floor;
        }
    }

    internal static bool IsConnected(Tile[,] tiles)
    {
        var walkable = Walkable(tiles).ToHashSet();
        if (walkable.Count == 0) return true;
        var seen = new HashSet<Position> { walkable.First() };
        var queue = new Queue<Position>(seen);
        while (queue.Count > 0)
            foreach (var n in queue.Dequeue().Neighbours())
                if (walkable.Contains(n) && seen.Add(n))
                    queue.Enqueue(n);
        return seen.Count == walkable.Count;
    }

    private static IEnumerable<Position> Walkable(Tile[,] tiles)
    {
        for (var y = 0; y < tiles.GetLength(0); y++)
            for (var x = 0; x < tiles.GetLength(1); x++)
                if (tiles[y, x] != Tile.Wall)
                    yield return new Position(x, y);
    }

    private static bool NearAny(Position position, IEnumerable<Position> doors) =>
        doors.Any(d => Distance(position, d) <= 1);

    private static int Distance(Position a, Position b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);

    private static void Shuffle<T>(IList<T> items, Random random)
    {
        for (var i = items.Count - 1; i > 0; i--)
        {
            var j = random.Next(i + 1);
            (items[i], items[j]) = (items[j], items[i]);
        }
    }
}
