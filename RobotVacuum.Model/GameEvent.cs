namespace RobotVacuum.Model;

public abstract record GameEvent;
public sealed record ErrorEvent(string Message) : GameEvent;