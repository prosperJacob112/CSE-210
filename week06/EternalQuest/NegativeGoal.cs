public class NegativeGoal : Goal
{
    public NegativeGoal(string name, string description, int penaltyPoints)
        : base(name, description, penaltyPoints)
    {
    }

    public override int RecordEvent()
    {
        // Return negative points so GoalManager subtracts them from the score.
        return -GetPoints();
    }

    public override string GetDetailsString()
    {
        return $"[Penalty] {GetName()}: {GetDescription()} " +
               $"(lose {GetPoints()} points when recorded)";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal|{GetName()}|{GetDescription()}|{GetPoints()}";
    }
}