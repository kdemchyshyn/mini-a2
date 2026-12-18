namespace RobotVacuum.Model;

public interface ICounter
{
    int Value { get; }

    public void Reset();
    public void Decrement();
    public void Increment();
}
