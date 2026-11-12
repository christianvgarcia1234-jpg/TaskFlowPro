
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using TaskFlowPro.Data;
using TaskFlowPro.Models;
using TaskFlowPro.Services;

namespace TaskFlowPro.Views
{
    public partial class TasksPage : ContentPage
    {
        private readonly AppDatabase database;
        private readonly NotificationService notificationService;

        private List<StudentTask> allTasks = new();

        private bool isLoading;
        private bool isUpdating;

        public TasksPage(
            AppDatabase db,
            NotificationService notifications)
        {
            InitializeComponent();

            database = db;
            notificationService = notifications;

            var filter = GetControl<Picker>(
                "StatusFilterPicker");

            if (filter != null)
                filter.SelectedIndex = 0;
        }

        // =====================================
        // SAFE XAML CONTROL LOOKUP
        // =====================================

        private T? GetControl<T>(string name)
            where T : Element
        {
            return base.FindByName(name) as T;
        }

        private void SetLabel(string name, string value)
        {
            var label = GetControl<Label>(name);

            if (label != null)
                label.Text = value;
        }

        // =====================================
        // PAGE LIFECYCLE
        // =====================================

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadTasksAsync();
        }

        // =====================================
        // LOAD TASKS
        // =====================================

        private async Task LoadTasksAsync()
        {
            if (isLoading)
                return;

            isLoading = true;

            try
            {
                allTasks = await database.GetTasksAsync();

                UpdateStatistics();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Database Error",
                    ex.Message,
                    "OK");
            }
            finally
            {
                isLoading = false;
            }
        }

        // =====================================
        // UPDATE STATISTICS
        // =====================================

        private void UpdateStatistics()
        {
            int total = allTasks.Count;

            int completed = allTasks.Count(
                t => t.IsCompleted);

            int pending = total - completed;

            SetLabel(
                "TotalCountLabel",
                total.ToString());

            SetLabel(
                "PendingCountLabel",
                pending.ToString());

            SetLabel(
                "CompletedCountLabel",
                completed.ToString());
        }

        // =====================================
        // SEARCH AND FILTER
        // =====================================

        private void ApplyFilters()
        {
            IEnumerable<StudentTask> filtered = allTasks;

            var searchBar = GetControl<SearchBar>(
                "TaskSearchBar");

            var filterPicker = GetControl<Picker>(
                "StatusFilterPicker");

            string search = searchBar?.Text?.Trim() ?? "";

            if (!string.IsNullOrWhiteSpace(search))
            {
                filtered = filtered.Where(t =>
                    t.Title.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    (t.Description ?? "").Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase));
            }

            int selectedFilter =
                filterPicker?.SelectedIndex ?? 0;

            switch (selectedFilter)
            {
                case 1:
                    filtered = filtered.Where(
                        t => !t.IsCompleted);
                    break;

                case 2:
                    filtered = filtered.Where(
                        t => t.IsCompleted);
                    break;

                case 3:
                    filtered = filtered.Where(
                        t => t.Priority == "High");
                    break;
            }

            var collection = GetControl<CollectionView>(
                "TasksCollection");

            if (collection != null)
            {
                collection.ItemsSource = filtered
                    .OrderBy(t => t.IsCompleted)
                    .ThenBy(t => t.DueDate)
                    .ToList();
            }
        }

        private void Search_TextChanged(
            object? sender,
            TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void Filter_Changed(
            object? sender,
            EventArgs e)
        {
            ApplyFilters();
        }

        // =====================================
        // COMPLETE OR REOPEN TASK
        // =====================================

        private async void TaskCompleted_Changed(
            object? sender,
            CheckedChangedEventArgs e)
        {
            if (isLoading || isUpdating)
                return;

            if (sender is not CheckBox checkbox)
                return;

            if (checkbox.BindingContext is not StudentTask task)
                return;

            if (task.IsCompleted == e.Value)
                return;

            isUpdating = true;

            bool previousValue = task.IsCompleted;
            bool saved = false;

            try
            {
                task.IsCompleted = e.Value;

                await database.SaveTaskAsync(task);
                saved = true;

                if (task.IsCompleted)
                {
                    notificationService.CancelTaskReminder(
                        task.TaskID);
                }
                else
                {
                    await notificationService
                        .ScheduleTaskReminderAsync(task);
                }
            }
            catch (Exception ex)
            {
                if (!saved)
                {
                    task.IsCompleted = previousValue;
                }

                await DisplayAlertAsync(
                    saved
                        ? "Reminder Error"
                        : "Update Error",
                    ex.Message,
                    "OK");
            }
            finally
            {
                isUpdating = false;
                await LoadTasksAsync();
            }
        }

        // =====================================
        // DELETE TASK
        // =====================================

        private async void DeleteTask_Clicked(
            object? sender,
            EventArgs e)
        {
            if (isUpdating)
                return;

            if (sender is not Button button)
                return;

            if (button.BindingContext is not StudentTask task)
                return;

            bool confirm = await DisplayAlertAsync(
                "Delete Assignment",
                $"Delete '{task.Title}'?",
                "Delete",
                "Cancel");

            if (!confirm)
                return;

            isUpdating = true;

            try
            {
                await database.DeleteTaskAsync(task);

                notificationService.CancelTaskReminder(
                    task.TaskID);

                allTasks.RemoveAll(
                    t => t.TaskID == task.TaskID);

                UpdateStatistics();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Delete Error",
                    ex.Message,
                    "OK");
            }
            finally
            {
                isUpdating = false;
            }
        }

        // =====================================
        // NEW ASSIGNMENT
        // =====================================

        private async void NewTask_Clicked(
            object? sender,
            EventArgs e)
        {
            await Shell.Current.GoToAsync(
                nameof(TaskEditorPage));
        }
    }
}
