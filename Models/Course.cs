
using SQLite;

namespace TaskFlowPro.Models;

public class Course
{
    [PrimaryKey, AutoIncrement]
    public int CourseID { get; set; }

    [Unique, NotNull]
    public string CourseName { get; set; } = "";

    public string CourseCode { get; set; } = "";

    public string Color { get; set; } = "#2563EB";
}
