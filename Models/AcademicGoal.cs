
using SQLite;

namespace TaskFlowPro.Models;

public class AcademicGoal
{
    [PrimaryKey, AutoIncrement]
    public int GoalID { get; set; }

    public string Title { get; set; } = "";

    public int TargetValue { get; set; }

    public int CurrentValue { get; set; }

    public DateTime Deadline { get; set; }
}
