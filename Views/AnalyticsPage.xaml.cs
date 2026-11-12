
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using TaskFlowPro.Data;

namespace TaskFlowPro.Views
{
    public partial class AnalyticsPage : ContentPage
    {
        private readonly AppDatabase database;

        public AnalyticsPage(AppDatabase db)
        {
            InitializeComponent();
            database = db;
        }

        // Find MAUI controls safely
        private T? GetControl<T>(string name)
            where T : Element
        {
            return base.FindByName(name) as T;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadAnalyticsAsync();
        }

        private async void Refresh_Clicked(
            object? sender,
            EventArgs e)
        {
            await LoadAnalyticsAsync();
        }

        private async Task LoadAnalyticsAsync()
        {
            try
            {
                // Read live SQLite data
                var tasks =
                    await database.GetTasksAsync();

                var sessions =
                    await database.GetSessionsAsync();

                // Task statistics
                int totalTasks = tasks.Count;

                int completedTasks =
                    tasks.Count(t => t.IsCompleted);

                int incompleteTasks =
                    totalTasks - completedTasks;

                double completionRate =
                    totalTasks > 0
                        ? (double)completedTasks / totalTasks
                        : 0;

                // Study statistics
                int totalSessions = sessions.Count;

                int totalMinutes =
                    sessions.Sum(s => s.DurationMinutes);

                double totalHours =
                    totalMinutes / 60.0;

                double averageSession =
                    totalSessions > 0
                        ? (double)totalMinutes / totalSessions
                        : 0;

                // Deadline statistics
                DateTime today = DateTime.Today;
                DateTime nextWeek = today.AddDays(7);

                int upcomingTasks = tasks.Count(t =>
                    !t.IsCompleted &&
                    t.DueDate.Date >= today &&
                    t.DueDate.Date <= nextWeek);

                int overdueTasks = tasks.Count(t =>
                    !t.IsCompleted &&
                    t.DueDate.Date < today);

                // Priority statistics
                int highPriority = tasks.Count(t =>
                    !t.IsCompleted &&
                    t.Priority == "High");

                int mediumPriority = tasks.Count(t =>
                    !t.IsCompleted &&
                    t.Priority == "Medium");

                int lowPriority = tasks.Count(t =>
                    !t.IsCompleted &&
                    t.Priority == "Low");

                // Main cards
                SetLabel(
                    "CompletionRateLabel",
                    $"{completionRate * 100:F0}%");

                SetLabel(
                    "StudyHoursLabel",
                    $"{totalHours:F1} h");

                SetLabel(
                    "StudySessionsLabel",
                    totalSessions.ToString());

                SetLabel(
                    "UpcomingTasksLabel",
                    upcomingTasks.ToString());

                // Completion progress
                SetLabel(
                    "CompletionSummaryLabel",
                    $"{completedTasks} of {totalTasks} " +
                    "assignments completed");

                SetProgress(
                    "CompletionProgress",
                    completionRate);

                // Priority breakdown
                SetLabel(
                    "HighPriorityLabel",
                    highPriority.ToString());

                SetLabel(
                    "MediumPriorityLabel",
                    mediumPriority.ToString());

                SetLabel(
                    "LowPriorityLabel",
                    lowPriority.ToString());

                SetProgress(
                    "HighPriorityProgress",
                    incompleteTasks > 0
                        ? (double)highPriority / incompleteTasks
                        : 0);

                SetProgress(
                    "MediumPriorityProgress",
                    incompleteTasks > 0
                        ? (double)mediumPriority / incompleteTasks
                        : 0);

                SetProgress(
                    "LowPriorityProgress",
                    incompleteTasks > 0
                        ? (double)lowPriority / incompleteTasks
                        : 0);

                // Additional statistics
                SetLabel(
                    "AverageSessionLabel",
                    $"Average study session: " +
                    $"{averageSession:F0} minutes");

                SetLabel(
                    "OverdueTasksLabel",
                    $"Overdue assignments: {overdueTasks}");

                // Productivity insight
                string insight;

                if (totalTasks == 0)
                {
                    insight =
                        "Create your first assignment to " +
                        "begin tracking your productivity.";
                }
                else if (overdueTasks > 0)
                {
                    insight =
                        $"You have {overdueTasks} overdue " +
                        "assignment(s). Prioritize these " +
                        "to get back on track.";
                }
                else if (completionRate >= 0.8)
                {
                    insight =
                        "Excellent progress! You've completed " +
                        "at least 80% of your assignments. " +
                        "Keep up the momentum.";
                }
                else if (totalSessions == 0)
                {
                    insight =
                        "Try completing a Focus session " +
                        "to start building consistent " +
                        "study habits.";
                }
                else if (upcomingTasks > 0)
                {
                    insight =
                        $"You have {upcomingTasks} assignment(s) " +
                        "due within the next seven days. " +
                        "Plan your study sessions accordingly.";
                }
                else
                {
                    insight =
                        "You're making steady progress. " +
                        "Keep completing assignments and " +
                        "recording focused study time.";
                }

                SetLabel("InsightLabel", insight);
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Analytics Error",
                    ex.Message,
                    "OK");
            }
        }

        // Update a named label
        private void SetLabel(
            string controlName,
            string value)
        {
            var label =
                GetControl<Label>(controlName);

            if (label != null)
            {
                label.Text = value;
            }
        }

        // Update a named progress bar
        private void SetProgress(
            string controlName,
            double value)
        {
            var progressBar =
                GetControl<ProgressBar>(controlName);

            if (progressBar != null)
            {
                progressBar.Progress =
                    Math.Clamp(value, 0.0, 1.0);
            }
        }
    }
}
