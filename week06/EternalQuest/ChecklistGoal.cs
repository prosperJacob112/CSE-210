public class ChecklistGoal : Goal
{
    private int _targetCount;
    private int _timesCompleted;
    private int _bonusPoints;

    public ChecklistGoal(
        string name,
        string description,
        int points,
        int targetCount,
        int bonusPoints)
        : base(name, description, points)
    {
        _targetCount = targetCount;
        _timesCompleted = 0;
        _bonusPoints = bonusPoints;
    }

    public void RestoreProgress(int timesCompleted)
   {
     _timesCompleted = timesCompleted;
   }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            return 0;
        }

        _timesCompleted++;

        if (IsComplete())
        {
            return GetPoints() + _bonusPoints;
        }

        return GetPoints();
    }

    public override bool IsComplete()
    {
        return _timesCompleted >= _targetCount;
    }

    public override string GetDetailsString()
    {
        string checkbox = IsComplete() ? "[X]" : "[ ]";
        return $"{checkbox} {GetName()}: {GetDescription()} " +
               $"({_timesCompleted}/{_targetCount} times)";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal|{GetName()}|{GetDescription()}|" +
               $"{GetPoints()}|{_targetCount}|{_bonusPoints}|{_timesCompleted}";
    }
}