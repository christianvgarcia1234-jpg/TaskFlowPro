
using TaskFlowPro.Data;
using TaskFlowPro.Models;

namespace TaskFlowPro.Views;

public partial class CoursesPage : ContentPage
{
    private readonly AppDatabase database;

    public CoursesPage(AppDatabase db)
    {
        InitializeComponent();
        database = db;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadCoursesAsync();
    }

    private async Task LoadCoursesAsync()
    {
        try
        {
            var courses = await database.GetCoursesAsync();

            CoursesCollection.ItemsSource = courses;

            CourseCountLabel.Text =
                $"{courses.Count} course(s)";
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Database Error",
                ex.Message,
                "OK");
        }
    }

    private async void SaveCourse_Clicked(
        object? sender, EventArgs e)
    {
        string name = CourseNameEntry.Text?.Trim() ?? "";
        string code = CourseCodeEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlertAsync(
                "Validation Error",
                "Please enter a course name.",
                "OK");
            return;
        }

        try
        {
            SaveCourseButton.IsEnabled = false;

            var course = new Course
            {
                CourseName = name,
                CourseCode = code,
                Color = "#2563EB"
            };

            await database.SaveCourseAsync(course);

            CourseNameEntry.Text = "";
            CourseCodeEntry.Text = "";

            await LoadCoursesAsync();

            await DisplayAlertAsync(
                "Success",
                "Course saved successfully.",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Save Error",
                ex.Message,
                "OK");
        }
        finally
        {
            SaveCourseButton.IsEnabled = true;
        }
    }
}
