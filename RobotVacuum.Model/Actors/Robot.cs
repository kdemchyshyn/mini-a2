using RobotVacuumMapStarter;

namespace RobotVacuum.Model;

public sealed class Robot : IMovable
{
    public int MaxBattery { get; }
    public Position Pos { get; private set; }
    public int Battery { get; private set; }

    public Robot(Position pos, int maxBattery)
    {
        Pos = pos;
        MaxBattery = maxBattery;
        Battery = maxBattery;
    }

    public GameEvent? Move(Map map, Position position)
    {
        if (!map.IsWalkable(position))
        {
            return new ErrorEvent($"Tile {position} is not walkable.");
        }

        if (map.Pets.Any(pet => pet.Position == position))
        {
            return new ErrorEvent($"Tile {position} is occupied by a pet.");
        }

        if (!map.MoveRobot(position))
        {
            return new ErrorEvent($"Cannot move robot from {Pos} to {position}.");
        }
            
        Pos = position;
        DecrementBattery(1);
        return null;
    }

    public GameEvent? Clean(Map map)
    {
        if (!map.ModifyDust(Pos, add: false))
        {
            return new ErrorEvent($"No dust on this tile!");
        }

        DecrementBattery(1);
        return null;
    }

    public void FinishTurn(Map map)
    {
        if (map[Pos] != Tile.Charger) return ;
        Charging();
    }

    public void ReceiveDamage(int damage) => Battery = Math.Max(0, Battery - damage);

    private void DecrementBattery(int amount) => Battery = Math.Max(0, Battery - amount);

    private void Charging() => Battery = Math.Min(MaxBattery, Battery + 5);
}
