namespace RobotVacuum.Model;

// Axis: 0 = X (columns), 1 = Y (rows). Step: -1 or +1 along that axis.
public sealed record Direction
{
    public int Axis { get; }
    public int Step { get; }

    private Direction(int axis, int step)
    {
        Axis = axis;
        Step = step;
    }

    public static Direction Up { get; } = new(1, -1);
    public static Direction Down { get; } = new(1, 1);
    public static Direction Left { get; } = new(0, -1);
    public static Direction Right { get; } = new(0, 1);
}
