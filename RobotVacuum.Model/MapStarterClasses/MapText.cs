using System.Text;

namespace RobotVacuumMapStarter;

// Reads and writes maps in the text format of the assignment: one character per tile.
// Useful for small hand-made maps in tests.
public static class MapText
{
    public const string Legend = "R Robot   . Floor   * Dust   # Wall   C Charger   c Cat   d Dog";

    public static Map Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var lines = text.ReplaceLineEndings("\n").Split('\n')
            .Where(line => line.Length > 0).ToArray();
        if (lines.Length == 0)
            throw new FormatException("The map is empty.");
        if (lines.Any(line => line.Length != lines[0].Length))
            throw new FormatException("The map is not rectangular.");

        var tiles = new Tile[lines.Length, lines[0].Length];
        var robots = new List<Position>();
        var dust = new List<Position>();
        var pets = new List<PetSpawn>();

        for (var y = 0; y < lines.Length; y++)
            for (var x = 0; x < lines[y].Length; x++)
            {
                var position = new Position(x, y);
                tiles[y, x] = lines[y][x] switch
                {
                    '#' => Tile.Wall,
                    'C' => Tile.Charger,
                    '.' or '*' or 'R' or 'c' or 'd' => Tile.Floor,
                    var other => throw new FormatException(
                        $"Unknown symbol '{other}' at line {y + 1}, column {x + 1}.")
                };
                switch (lines[y][x])
                {
                    case '*': dust.Add(position); break;
                    case 'R': robots.Add(position); break;
                    case 'c': pets.Add(new PetSpawn(PetKind.Cat, position)); break;
                    case 'd': pets.Add(new PetSpawn(PetKind.Dog, position)); break;
                }
            }

        if (robots.Count != 1)
            throw new FormatException($"The map must have exactly one robot, found {robots.Count}.");
        if (dust.Count == 0)
            throw new FormatException("The map has no dust.");

        return new Map(tiles, seed: null, robots[0], dust, pets);
    }

    public static string Render(Map map)
    {
        ArgumentNullException.ThrowIfNull(map);
        var canvas = new char[map.Height, map.Width];
        for (var y = 0; y < map.Height; y++)
            for (var x = 0; x < map.Width; x++)
                canvas[y, x] = map[x, y] switch
                {
                    Tile.Wall => '#',
                    Tile.Charger => 'C',
                    _ => '.'
                };

        foreach (var dust in map.Dust) canvas[dust.Y, dust.X] = '*';
        foreach (var pet in map.Pets)
            canvas[pet.Position.Y, pet.Position.X] = pet.Kind == PetKind.Cat ? 'c' : 'd';
        canvas[map.RobotPosition.Y, map.RobotPosition.X] = 'R';

        var result = new StringBuilder();
        for (var y = 0; y < map.Height; y++)
        {
            for (var x = 0; x < map.Width; x++)
                result.Append(canvas[y, x]);
            result.AppendLine();
        }
        return result.ToString();
    }
}
