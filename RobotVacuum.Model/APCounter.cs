namespace RobotVacuum.Model;

public sealed class APCounter : ICounter
{
    public int MaxValue { get; }
    public int Value { get; private set; }

    public APCounter(int ap)
    {
        MaxValue = Math.Max(ap, 0);
        Value = MaxValue;
    }

    public void Reset() => Value = MaxValue;
    public void Decrement() => Value--;
    public void Increment() => Value++;
}
