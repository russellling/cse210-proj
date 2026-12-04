using System;

// Every kind of goal has these common pieces of data.
// The derived classes add the details that make them different.
public abstract class Goal
{
    protected string name;
    protected string description;
    protected int pointValue;
    protected bool complete;

    public Goal(string name, string description, int points)
    {
        this.name = name;
        this.description = description;
        pointValue = points;
        complete = false;
    }

    public string Name
    {
        get { return name; }
    }

    public string Description
    {
        get { return description; }
    }

    public virtual bool IsComplete()
    {
        return complete;
    }

    // The subclasses replace this with their own recording behavior.
    public virtual int RecordEvent()
    {
        return 0;
    }

    // A checkbox makes it easy to see whether a goal is done.
    public virtual string GetDetailsString()
    {
        string mark = IsComplete() ? "[X]" : "[ ]";
        return $"{mark} {name} ({description})";
    }

    // I use this format instead of a library because the saved file is small.
    public virtual string GetStringRepresentation()
    {
        return $"{GetType().Name}:{name},{description},{pointValue},{complete}";
    }
}
