
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using TaskFlowPro.Data;
using TaskFlowPro.Models;

namespace TaskFlowPro.Views
{
    public partial class CalendarPage : ContentPage
    {
        private readonly AppDatabase database;

        private List<StudentTask> allTasks = new();

        public CalendarPage(AppDatabase db)
        {
            InitializeComponent();
            database = db;
        }

        // Load assignments when the calendar opens
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadCalendarAsync();
        }

        // Retrieve assignments from SQLite
        private async Task LoadCalendarAsync()
        {
            try
            {
                allTasks = await database.GetTasksAsync();
                FilterByDate();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Database Error",
                    ex.Message,
                    "OK");
            }
        }

        // Display assignments for the selected date
        private void FilterByDate()
        {
            var datePicker =
                this.FindByName<DatePicker>(
                    "CalendarDatePicker");

            var tasksCollection =
                this.FindByName<CollectionView>(
                    "CalendarTasksCollection");

            var selectedDateLabel =
                this.FindByName<Label>(
                    "SelectedDateLabel");

            var assignmentCountLabel =
                this.FindByName<Label>(
                    "AssignmentCountLabel");

            if (datePicker == null ||
                tasksCollection == null ||
                selectedDateLabel == null ||
                assignmentCountLabel == null)
            {
                return;
            }

            DateTime selectedDate =
                datePicker.Date ?? DateTime.Today;

            var tasks = allTasks
                .Where(t =>
                    t.DueDate.Date == selectedDate.Date)
                .OrderBy(t =>
                    t.Priority == "High" ? 0 :
                    t.Priority == "Medium" ? 1 : 2)
                .ToList();

            tasksCollection.ItemsSource = tasks;

            selectedDateLabel.Text =
                $"Assignments for {selectedDate:MMMM dd, yyyy}";

            assignmentCountLabel.Text =
                $"{tasks.Count} assignment(s)";
        }

        // Called when the user selects another date
        private void CalendarDate_Selected(
            object? sender,
            DateChangedEventArgs e)
        {
            FilterByDate();
        }

        // Open the assignment editor
        private async void EditTask_Clicked(
            object? sender,
            EventArgs e)
        {
            if (sender is Button button &&
                button.CommandParameter is StudentTask task)
            {
                await Shell.Current.GoToAsync(
                    nameof(TaskEditorPage),
                    new Dictionary<string, object>
                    {
                        ["TaskID"] = task.TaskID
                    });
            }
        }
    }
}
