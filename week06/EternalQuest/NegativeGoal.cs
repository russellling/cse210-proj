// I added this extra goal type to track habits that lose points when they happen.
public class NegativeGoal : Goal
{
    public NegativeGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override int RecordEvent()
    {
        return -pointValue;
    }

    public override string GetDetailsString()
    {
        return $"[!] {name} ({description})";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{name},{description},{pointValue}";
    }
}
