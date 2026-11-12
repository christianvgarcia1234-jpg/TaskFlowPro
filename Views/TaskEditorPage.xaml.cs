
using System;
using System.Threading.Tasks;
using TaskFlowPro.Data;
using TaskFlowPro.Models;
using TaskFlowPro.Services;

namespace TaskFlowPro.Views
{
    public partial class TaskEditorPage : ContentPage
    {
        private readonly AppDatabase database;
        private readonly NotificationService notificationService;

        private bool isSaving = false;

        public TaskEditorPage(
            AppDatabase db,
            NotificationService notifications)
        {
            InitializeComponent();

            database = db;
            notificationService = notifications;

            PriorityPicker.SelectedIndex = 1;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            try
            {
                CoursePicker.ItemsSource =
                    await database.GetCoursesAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Database Error",
                    ex.Message,
                    "OK");
            }
        }

        private async void SaveTask_Clicked(
            object? sender,
            EventArgs e)
        {
            if (isSaving)
                return;

            if (string.IsNullOrWhiteSpace(TitleEntry.Text) ||
                PriorityPicker.SelectedItem == null ||
                CoursePicker.SelectedItem is not Course course)
            {
                await DisplayAlertAsync(
                    "Validation Error",
                    "Enter a title, priority, and course.",
                    "OK");

                return;
            }

            var task = new StudentTask
            {
                Title = TitleEntry.Text.Trim(),
                Description = DescriptionEditor.Text ?? "",
                DueDate = DueDatePicker.Date ?? DateTime.Today,
                Priority = PriorityPicker.SelectedItem.ToString()!,
                CourseID = course.CourseID
            };

            isSaving = true;

            try
            {
                // Save assignment to SQLite.
                await database.SaveTaskAsync(task);
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Database Error",
                    ex.Message,
                    "OK");

                isSaving = false;
                return;
            }

            // Notification failure should not undo
            // a successfully saved assignment.
            bool reminderScheduled = true;

            try
            {
                await notificationService
                    .ScheduleTaskReminderAsync(task);
            }
            catch (Exception)
            {
                reminderScheduled = false;
            }

            isSaving = false;

            await DisplayAlertAsync(
                "Assignment Saved",
                reminderScheduled
                    ? "Assignment saved successfully."
                    : "Assignment saved successfully, " +
                      "but its reminder could not be scheduled.",
                "OK");

            await Shell.Current.GoToAsync("..");
        }
    }
}
