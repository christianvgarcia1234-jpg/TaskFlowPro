
using TaskFlowPro.Data;

namespace TaskFlowPro;

public partial class MainPage : ContentPage
{
    private readonly AppDatabase database;

    public MainPage(AppDatabase db)
    {
        InitializeComponent();
        database = db;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            var tasks = await database.GetTasksAsync();

            TotalTasksLabel.Text =
                tasks.Count.ToString();

            CompletedTasksLabel.Text =
                tasks.Count(t => t.IsCompleted).ToString();

            UpcomingTasks.ItemsSource = tasks
                .Where(t => !t.IsCompleted)
                .OrderBy(t => t.DueDate)
                .Take(10)
                .ToList();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Database Error",
                ex.Message,
                "OK");
        }
    }
}
