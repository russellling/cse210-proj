// Checklist goals have normal points and one larger finish bonus.
public class ChecklistGoal : Goal
{
    private int timesDone;
    private int numberNeeded;
    private int finishBonus;

    public ChecklistGoal(string name, string description, int points, int target, int bonus)
        : base(name, description, points)
    {
        timesDone = 0;
        numberNeeded = target;
        finishBonus = bonus;
    }

    public ChecklistGoal(string name, string description, int points, int target, int bonus, int amountCompleted)
        : base(name, description, points)
    {
        timesDone = amountCompleted;
        numberNeeded = target;
        finishBonus = bonus;
        complete = timesDone >= numberNeeded;
    }

    public override bool IsComplete()
    {
        return timesDone >= numberNeeded;
    }

    // Recording the goal adds progress and gives a bonus on the final completion.
    public override int RecordEvent()
    {
        if (IsComplete())
        {
            Console.WriteLine("That goal is already complete.");
            return 0;
        }

        timesDone++;
        if (timesDone >= numberNeeded)
        {
            complete = true;
            return pointValue + finishBonus;
        }

        return pointValue;
    }

    public override string GetDetailsString()
    {
        string mark = IsComplete() ? "[X]" : "[ ]";
        return $"{mark} {name} ({description}) -- Currently completed {timesDone}/{numberNeeded} times";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal:{name},{description},{pointValue},{finishBonus},{numberNeeded},{timesDone}";
    }
}
