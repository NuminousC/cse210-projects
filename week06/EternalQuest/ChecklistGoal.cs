public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string shortName, string description, int points, int target, int bonus)
        : base(shortName, description, points)
    {
        _amountCompleted = 0;
        _target = target;
        _bonus = bonus;
    }

    public override int RecordEvent()
    {
        // Do not award more points after the required number of completions.
        if (IsComplete())
        {
            return 0;
        }

        _amountCompleted++;
        int pointsEarned = GetPoints();

        if (_amountCompleted == _target)
        {
            pointsEarned += _bonus;
        }

        return pointsEarned;
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    public override string GetDetailsString()
    {
        string checkbox = IsComplete() ? "[X]" : "[ ]";
        return $"{checkbox} {GetShortName()} ({GetDescription()}) -- Completed {_amountCompleted}/{_target} times";
    }

    public override string GetStringRepresentation()
    {
        return $"CHECKLIST|{GetCommonSaveData()}|{_amountCompleted}|{_target}|{_bonus}";
    }

    public void SetProgress(int amountCompleted)
    {
        _amountCompleted = amountCompleted;
        if (_amountCompleted < 0) _amountCompleted = 0;
        if (_amountCompleted > _target) _amountCompleted = _target;
    }
}
