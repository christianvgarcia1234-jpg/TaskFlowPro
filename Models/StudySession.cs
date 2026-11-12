
using SQLite;

namespace TaskFlowPro.Models;

public class StudySession
{
    [PrimaryKey, AutoIncrement]
    public int SessionID { get; set; }

    [Indexed]
    public int TaskID { get; set; }

    public DateTime StartTime { get; set; }

    public int DurationMinutes { get; set; }
}
