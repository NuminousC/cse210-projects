using System;

public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    public Goal(string shortName, string description, int points)
    {
        _shortName = shortName;
        _description = description;
        _points = points;
    }

    public string GetShortName() { return _shortName; }
    public string GetDescription() { return _description; }
    public int GetPoints() { return _points; }

    // Returns the points earned by recording this event. Derived classes
    // can include a completion bonus when appropriate.
    public abstract int RecordEvent();

    public abstract bool IsComplete();

    public virtual string GetDetailsString()
    {
        string checkbox = IsComplete() ? "[X]" : "[ ]";
        return $"{checkbox} {_shortName} ({_description})";
    }

    // Each derived class stores its type and all information needed to restore it.
    public abstract string GetStringRepresentation();

    protected string Encode(string value)
    {
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(value));
    }

    protected string GetCommonSaveData()
    {
        return $"{Encode(_shortName)}|{Encode(_description)}|{_points}";
    }
}
