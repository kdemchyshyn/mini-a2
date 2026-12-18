namespace RobotVacuum.Model;

public class TurnCounter : ICounter
{
    public int Value { get; private set; }

    public TurnCounter(int value)
    {
        Value = Math.Max(0, value);
    }
    
    public void Increment() => Value++;
    public void Decrement() => Value--;
    
    public void Reset() => Value = 0;
}