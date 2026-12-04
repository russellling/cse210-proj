// A simple goal is complete once the user records it.
public class SimpleGoal : Goal
{
    public SimpleGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override int RecordEvent()
    {
        if (complete)
        {
            Console.WriteLine("That goal is already complete.");
            return 0;
        }

        complete = true;
        return pointValue;
    }
}
