namespace RobotVacuumMapStarter;

// You're free to refactor this code if needed

public enum Tile { Wall, Floor, Charger }
public enum PetKind { Cat, Dog }

public readonly record struct Position(int X, int Y)
{
    public IEnumerable<Position> Neighbours()
    {
        yield return this with { Y = Y - 1 };
        yield return this with { X = X + 1 };
        yield return this with { Y = Y + 1 };
        yield return this with { X = X - 1 };
    }
}

public sealed record PetSpawn(PetKind Kind, Position Position);

// Generated or parsed terrain and starting positions, not live game state.
// Walls include the outer walls, the inner walls between rooms and the furniture.
public sealed class Map
{
    private readonly Tile[,] tiles;

    public int Width => tiles.GetLength(1);
    public int Height => tiles.GetLength(0);
    public int? Seed { get; }
    public Position RobotPosition { get; private set;}

    private readonly List<Position> dust;
    private readonly List<PetSpawn> pets;

    public IReadOnlyList<Position> Dust => dust.AsReadOnly();

    // In reading order at creation: left to right, top to bottom.
    public IReadOnlyList<PetSpawn> Pets => pets.AsReadOnly();

    public Tile this[int x, int y] => tiles[y, x];
    public Tile this[Position position] => tiles[position.Y, position.X];

    internal Map(Tile[,] tiles, int? seed, Position robotStart, IEnumerable<Position> dust,
        IEnumerable<PetSpawn> pets)
    {
        this.tiles = tiles;
        Seed = seed;
        RobotPosition = robotStart;
        this.dust = dust.OrderBy(p => p.Y).ThenBy(p => p.X).ToList();
        this.pets = pets.OrderBy(p => p.Position.Y).ThenBy(p => p.Position.X).ToList();
    }

    public bool Contains(Position position) =>
        position.X >= 0 && position.X < Width &&
        position.Y >= 0 && position.Y < Height;

    public bool IsWalkable(Position position) => Contains(position) && this[position] != Tile.Wall;

    // add = true puts dust on the tile, add = false removes it.
    // Returns false if nothing changed (not walkable, already dusty / already clean).
    public bool ModifyDust(Position position, bool add)
    {
        if (!IsWalkable(position)) return false;
        if (tiles[position.Y, position.X] == Tile.Charger) return false;
        if (!add) return dust.Remove(position);
        if (dust.Contains(position)) return false;
        dust.Add(position);
        return true;
    }

    // Moves the pet standing on `from` to `to`. Returns false if there is no such pet
    // or `to` is not walkable.
    public bool ChangePetPosition(Position from, Position to)
    {
        if (!IsWalkable(to)) return false;
        var index = pets.FindIndex(p => p.Position == from);
        if (index < 0) return false;
        pets[index] = pets[index] with { Position = to };
        return true;
    }

    public bool MoveRobot(Position to)
    {
        if (!IsWalkable(to)) return false;
        RobotPosition = to;
        return true;
    }
}
