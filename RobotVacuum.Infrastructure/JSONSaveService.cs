using System.Text.Json;
using RobotVacuum.Presenter;
using RobotVacuum.Model;
using RobotVacuumMapStarter;

namespace RobotVacuum.Infrastructure;

public sealed class JSONSaveService : IGameSaver, IGameLoader
{
    private sealed record SaveData(
        GameState State, int Turn, int AP, int APMax, int Battery, int BatteryMax, MapData Map);

    private sealed record MapData(
        int? Seed, string[] Tiles, Position Robot, IReadOnlyList<PetSpawn> Pets, IReadOnlyList<Position> Dust);

    public bool Save(string path, GameMode game)
    {
        try
        {
            using var stream = new FileStream(path, FileMode.Create, FileAccess.Write);
            JsonSerializer.Serialize(stream, ToData(game.Save()));
            return true;
        }
        catch (Exception e) when (IsFileOrDataError(e))
        {
            return false;
        }
    }

    public GameMode? Load(string path)
    {
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read);
            var data = JsonSerializer.Deserialize<SaveData>(stream);
            return data is null ? null : Restore(data);
        }
        catch (Exception e) when (IsFileOrDataError(e))
        {
            return null;
        }
    }

    private static bool IsFileOrDataError(Exception e) =>
        e is IOException or UnauthorizedAccessException or JsonException or InvalidDataException;

    private static SaveData ToData(GameSnapshot s)
    {
        var map = s.Map;
        var tiles = Enumerable.Range(0, map.Height)
            .Select(y => string.Concat(Enumerable.Range(0, map.Width).Select(x => map[x, y] switch
            {
                Tile.Wall => '#',
                Tile.Charger => 'C',
                _ => '.',
            })))
            .ToArray();

        return new SaveData(s.State, s.Turn, s.AP, s.APMax, s.Battery, s.BatteryMax,
            new MapData(map.Seed, tiles, map.RobotPosition, map.Pets.ToList(), map.Dust.ToList()));
    }

    private static GameMode Restore(SaveData data)
    {
        var saved = data.Map;
        var map = saved.Seed is { } seed ? new MapGenerator().Generate(seed) : MapFromTiles(saved);

        map.MoveRobot(saved.Robot);

        foreach (var dust in map.Dust.ToList())
            map.ModifyDust(dust, add: false);
        foreach (var dust in saved.Dust)
            map.ModifyDust(dust, add: true);
        
        for (var i = saved.Pets.Count - 1; i >= 0; i--)
            map.ChangePetPosition(map.Pets[i].Position, saved.Pets[i].Position);

        return new GameMode(data.State, data.AP, data.APMax, data.Turn, map, data.Battery, data.BatteryMax);
    }
    
    private static Map MapFromTiles(MapData saved)
    {
        if (saved.Tiles.Length == 0)
            throw new InvalidDataException("The save has no tiles.");

        var tiles = new Tile[saved.Tiles.Length, saved.Tiles[0].Length];
        for (var y = 0; y < saved.Tiles.Length; y++)
            for (var x = 0; x < saved.Tiles[0].Length; x++)
                tiles[y, x] = saved.Tiles[y][x] switch
                {
                    '#' => Tile.Wall,
                    '.' => Tile.Floor,
                    'C' => Tile.Charger,
                    _ => throw new InvalidDataException($"Unknown tile '{saved.Tiles[y][x]}'."),
                };

        var inReadingOrder = saved.Pets.Select(p => p.Position).OrderBy(p => p.Y).ThenBy(p => p.X).ToList();
        var pets = saved.Pets.Select((p, i) => p with { Position = inReadingOrder[i] });
        return new Map(tiles, null, saved.Robot, saved.Dust, pets);
    }
}
