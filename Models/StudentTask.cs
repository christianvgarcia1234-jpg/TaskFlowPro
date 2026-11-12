
using SQLite;

namespace TaskFlowPro.Models;

public class StudentTask
{
    [PrimaryKey, AutoIncrement]
    public int TaskID { get; set; }

    [NotNull]
    public string Title { get; set; } = "";

    public string Description { get; set; } = "";

    [Indexed]
    public DateTime DueDate { get; set; } = DateTime.Today;

    public string Priority { get; set; } = "Medium";

    public bool IsCompleted { get; set; }

    [Indexed]
    public int CourseID { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
