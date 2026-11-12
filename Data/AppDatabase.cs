
using SQLite;
using TaskFlowPro.Models;

namespace TaskFlowPro.Data;

public class AppDatabase
{
    private readonly SQLiteAsyncConnection database;
    private readonly Task initialization;

    public AppDatabase()
    {
        string path = Path.Combine(
            FileSystem.AppDataDirectory,
            "taskflowpro.db3");

        database = new SQLiteAsyncConnection(
            path,
            SQLiteOpenFlags.ReadWrite |
            SQLiteOpenFlags.Create |
            SQLiteOpenFlags.SharedCache);

        initialization = InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        await database.CreateTableAsync<Course>();
        await database.CreateTableAsync<StudentTask>();
        await database.CreateTableAsync<StudySession>();
        await database.CreateTableAsync<AcademicGoal>();
    }

    public async Task<List<StudentTask>> GetTasksAsync()
    {
        await initialization;

        return await database.Table<StudentTask>()
            .OrderBy(t => t.DueDate)
            .ToListAsync();
    }

    public async Task<int> SaveTaskAsync(StudentTask task)
    {
        await initialization;

        if (string.IsNullOrWhiteSpace(task.Title))
            throw new ArgumentException(
                "Task title is required.");

        if (task.CourseID <= 0 ||
            await database.Table<Course>()
                .Where(c => c.CourseID == task.CourseID)
                .CountAsync() == 0)
            throw new ArgumentException(
                "Select a valid course.");

        if (task.TaskID == 0)
            return await database.InsertAsync(task);

        return await database.UpdateAsync(task);
    }

    public async Task<int> DeleteTaskAsync(StudentTask task)
    {
        await initialization;
        return await database.DeleteAsync(task);
    }

    public async Task<List<Course>> GetCoursesAsync()
    {
        await initialization;
        return await database.Table<Course>().ToListAsync();
    }

    public async Task<int> SaveCourseAsync(Course course)
    {
        await initialization;

        if (string.IsNullOrWhiteSpace(course.CourseName))
            throw new ArgumentException(
                "Course name is required.");

        if (course.CourseID == 0)
            return await database.InsertAsync(course);

        return await database.UpdateAsync(course);
    }

    public async Task<List<StudySession>> GetSessionsAsync()
    {
        await initialization;
        return await database.Table<StudySession>()
            .ToListAsync();
    }

    public async Task<int> SaveSessionAsync(
        StudySession session)
    {
        await initialization;

        if (session.DurationMinutes <= 0)
            throw new ArgumentException(
                "Session duration must be positive.");

        return await database.InsertAsync(session);
    }

    public async Task<List<AcademicGoal>> GetGoalsAsync()
    {
        await initialization;
        return await database.Table<AcademicGoal>()
            .ToListAsync();
    }

    public async Task<int> SaveGoalAsync(AcademicGoal goal)
    {
        await initialization;

        if (string.IsNullOrWhiteSpace(goal.Title) ||
            goal.TargetValue <= 0 ||
            goal.CurrentValue < 0 ||
            goal.CurrentValue > goal.TargetValue)
            throw new ArgumentException(
                "Enter a valid goal and progress.");

        if (goal.GoalID == 0)
            return await database.InsertAsync(goal);

        return await database.UpdateAsync(goal);
    }
}
