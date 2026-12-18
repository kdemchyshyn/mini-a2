using RobotVacuumMapStarter;

// For a reproducible map, pass a seed: dotnet run --project RobotVacuumMapDemo -- 42
var seed = args.Length > 0 && int.TryParse(args[0], out var parsed) ? parsed : Random.Shared.Next();
var map = new MapGenerator().Generate(seed);

Console.Write(MapText.Render(map));
Console.WriteLine();
Console.WriteLine(MapText.Legend);
Console.WriteLine($"Seed: {map.Seed}    Size: {map.Width}×{map.Height}    Dust: {map.Dust.Count}    Pets: {map.Pets.Count}");
