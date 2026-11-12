
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using TaskFlowPro.Data;
using TaskFlowPro.Services;

namespace TaskFlowPro.Views
{
    public partial class SettingsPage : ContentPage
    {
        private readonly AppDatabase database;
        private readonly NotificationService notificationService;

        public const string FocusDurationKey = "FocusDuration";
        public const string DailyGoalKey = "DailyStudyGoal";
        public const string RemindersEnabledKey = "RemindersEnabled";
        public const string ReminderDaysKey = "ReminderDays";
        public const string ThemeKey = "AppTheme";

        private bool isSaving;

        public SettingsPage(
            AppDatabase db,
            NotificationService notifications)
        {
            InitializeComponent();

            database = db;
            notificationService = notifications;

            LoadSettings();
            LoadVersion();
        }

        private T? GetControl<T>(string name)
            where T : Element
        {
            return base.FindByName(name) as T;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadSettings();
        }

        // =====================================
        // LOAD SETTINGS
        // =====================================

        private void LoadSettings()
        {
            int duration = Preferences.Default.Get(
                FocusDurationKey, 25);

            int dailyGoal = Preferences.Default.Get(
                DailyGoalKey, 120);

            bool remindersEnabled = Preferences.Default.Get(
                RemindersEnabledKey, true);

            int reminderDays = Preferences.Default.Get(
                ReminderDaysKey, 1);

            string theme = Preferences.Default.Get(
                ThemeKey, "Light");

            var durationPicker =
                GetControl<Picker>("FocusDurationPicker");

            var dailyGoalEntry =
                GetControl<Entry>("DailyGoalEntry");

            var reminderSwitch =
                GetControl<Switch>("ReminderSwitch");

            var reminderPicker =
                GetControl<Picker>("ReminderPicker");

            var themePicker =
                GetControl<Picker>("ThemePicker");

            if (durationPicker != null)
            {
                durationPicker.SelectedIndex = duration switch
                {
                    45 => 1,
                    60 => 2,
                    _ => 0
                };
            }

            if (dailyGoalEntry != null)
                dailyGoalEntry.Text = dailyGoal.ToString();

            if (reminderSwitch != null)
                reminderSwitch.IsToggled = remindersEnabled;

            if (reminderPicker != null)
            {
                reminderPicker.SelectedIndex = reminderDays switch
                {
                    0 => 0,
                    2 => 2,
                    7 => 3,
                    _ => 1
                };
            }

            if (themePicker != null)
            {
                themePicker.SelectedIndex = theme switch
                {
                    "Dark" => 1,
                    "System Default" => 2,
                    _ => 0
                };
            }
        }

        // =====================================
        // SAVE SETTINGS
        // =====================================

        private async void SaveSettings_Clicked(
            object? sender,
            EventArgs e)
        {
            if (isSaving)
                return;

            var durationPicker =
                GetControl<Picker>("FocusDurationPicker");

            var dailyGoalEntry =
                GetControl<Entry>("DailyGoalEntry");

            var reminderSwitch =
                GetControl<Switch>("ReminderSwitch");

            var reminderPicker =
                GetControl<Picker>("ReminderPicker");

            var themePicker =
                GetControl<Picker>("ThemePicker");

            if (durationPicker == null ||
                dailyGoalEntry == null ||
                reminderSwitch == null ||
                reminderPicker == null ||
                themePicker == null)
            {
                await DisplayAlertAsync(
                    "Error",
                    "Settings controls could not be loaded.",
                    "OK");
                return;
            }

            if (!int.TryParse(
                    dailyGoalEntry.Text,
                    out int dailyGoal) ||
                dailyGoal < 1 ||
                dailyGoal > 1440)
            {
                await DisplayAlertAsync(
                    "Invalid Daily Goal",
                    "Enter a value between 1 and 1440 minutes.",
                    "OK");
                return;
            }

            int duration = durationPicker.SelectedIndex switch
            {
                1 => 45,
                2 => 60,
                _ => 25
            };

            int reminderDays = reminderPicker.SelectedIndex switch
            {
                0 => 0,
                2 => 2,
                3 => 7,
                _ => 1
            };

            string theme = themePicker.SelectedIndex switch
            {
                1 => "Dark",
                2 => "System Default",
                _ => "Light"
            };

            isSaving = true;

            try
            {
                // Save all preferences.
                Preferences.Default.Set(
                    FocusDurationKey, duration);

                Preferences.Default.Set(
                    DailyGoalKey, dailyGoal);

                Preferences.Default.Set(
                    RemindersEnabledKey,
                    reminderSwitch.IsToggled);

                Preferences.Default.Set(
                    ReminderDaysKey, reminderDays);

                Preferences.Default.Set(
                    ThemeKey, theme);

                // Update existing task notifications.
                bool synchronized =
                    await SynchronizeRemindersAsync();

                SetStatus(
                    synchronized
                        ? "Settings saved. Reminders updated."
                        : "Settings saved. Some reminders could not be updated.");

                await DisplayAlertAsync(
                    "Settings Saved",
                    synchronized
                        ? "Your preferences were saved and assignment reminders were updated."
                        : "Your preferences were saved, but some assignment reminders could not be updated.",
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
                isSaving = false;
            }
        }

        // =====================================
        // RESTORE DEFAULT SETTINGS
        // =====================================

        private async void RestoreDefaults_Clicked(
            object? sender,
            EventArgs e)
        {
            if (isSaving)
                return;

            bool confirm = await DisplayAlertAsync(
                "Restore Defaults",
                "Restore the default study and notification preferences?",
                "Restore",
                "Cancel");

            if (!confirm)
                return;

            isSaving = true;

            try
            {
                Preferences.Default.Set(
                    FocusDurationKey, 25);

                Preferences.Default.Set(
                    DailyGoalKey, 120);

                Preferences.Default.Set(
                    RemindersEnabledKey, true);

                Preferences.Default.Set(
                    ReminderDaysKey, 1);

                Preferences.Default.Set(
                    ThemeKey, "Light");

                LoadSettings();

                bool synchronized =
                    await SynchronizeRemindersAsync();

                SetStatus(
                    synchronized
                        ? "Default settings restored."
                        : "Defaults restored. Some reminders could not be updated.");

                await DisplayAlertAsync(
                    "Defaults Restored",
                    synchronized
                        ? "Your default settings and assignment reminders have been restored. Academic data was not deleted."
                        : "Default settings were restored, but some reminders could not be updated. Academic data was not deleted.",
                    "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Restore Error",
                    ex.Message,
                    "OK");
            }
            finally
            {
                isSaving = false;
            }
        }

        // =====================================
        // SYNCHRONIZE NOTIFICATIONS
        // =====================================

        private async Task<bool> SynchronizeRemindersAsync()
        {
            var tasks = await database.GetTasksAsync();

            bool success = true;

            foreach (var task in tasks)
            {
                try
                {
                    // NotificationService cancels any
                    // previous reminder, then schedules
                    // a new one only if reminders are
                    // enabled and the task is incomplete.
                    await notificationService
                        .ScheduleTaskReminderAsync(task);
                }
                catch (Exception)
                {
                    success = false;
                }
            }

            return success;
        }

        // =====================================
        // SQLITE DATA SUMMARY
        // =====================================

        private async void DataSummary_Clicked(
            object? sender,
            EventArgs e)
        {
            try
            {
                var tasks =
                    await database.GetTasksAsync();

                var courses =
                    await database.GetCoursesAsync();

                var sessions =
                    await database.GetSessionsAsync();

                var goals =
                    await database.GetGoalsAsync();

                int completed =
                    tasks.Count(t => t.IsCompleted);

                int studyMinutes =
                    sessions.Sum(s => s.DurationMinutes);

                string message =
                    $"Tasks: {tasks.Count}\n" +
                    $"Completed Tasks: {completed}\n" +
                    $"Courses: {courses.Count}\n" +
                    $"Study Sessions: {sessions.Count}\n" +
                    $"Study Minutes: {studyMinutes}\n" +
                    $"Academic Goals: {goals.Count}";

                await DisplayAlertAsync(
                    "Local Data Summary",
                    message,
                    "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Database Error",
                    ex.Message,
                    "OK");
            }
        }

        // =====================================
        // APPLICATION VERSION
        // =====================================

        private void LoadVersion()
        {
            try
            {
                string version =
                    AppInfo.Current.VersionString;

                string build =
                    AppInfo.Current.BuildString;

                SetLabel(
                    "VersionLabel",
                    $"Version {version} (Build {build})");
            }
            catch
            {
                SetLabel(
                    "VersionLabel",
                    "Version unavailable");
            }
        }

        // =====================================
        // STATUS HELPERS
        // =====================================

        private void SetStatus(string message)
        {
            SetLabel(
                "SettingsStatusLabel",
                message);
        }

        private void SetLabel(
            string name,
            string value)
        {
            var label = GetControl<Label>(name);

            if (label != null)
                label.Text = value;
        }
    }
}
