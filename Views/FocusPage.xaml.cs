
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Storage;
using TaskFlowPro.Data;
using TaskFlowPro.Models;

namespace TaskFlowPro.Views
{
    public partial class FocusPage : ContentPage
    {
        private readonly AppDatabase database;
        private readonly IDispatcherTimer timer;

        private List<StudentTask> tasks = new();

        private int durationMinutes = 25;
        private int remainingSeconds = 25 * 60;

        private bool isRunning = false;
        private bool isSaving = false;
        private bool hasStarted = false;

        private DateTime sessionStartTime;
        private DateTime targetEndTime;

        private StudentTask? activeTask;

        private const string FocusDurationKey =
            "FocusDuration";

        // =====================================
        // SAFE MAUI CONTROL LOOKUP
        // =====================================

        private T? GetControl<T>(string name)
            where T : Element
        {
            return base.FindByName(name) as T;
        }

        // =====================================
        // CONSTRUCTOR
        // =====================================

        public FocusPage(AppDatabase db)
        {
            InitializeComponent();

            database = db;

            timer = Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.IsRepeating = true;
            timer.Tick += Timer_Tick;

            ApplySavedFocusDuration();

            UpdateTimerDisplay();
            UpdateButtons();
        }

        // =====================================
        // PAGE APPEARING
        // =====================================

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Apply settings without interrupting
            // an active or paused session.
            ApplySavedFocusDuration();

            await LoadTasksAsync();
            await LoadStatisticsAsync();

            if (isRunning)
            {
                UpdateRemainingTime();
                UpdateTimerDisplay();

                if (remainingSeconds <= 0 && !isSaving)
                {
                    timer.Stop();
                    isRunning = false;

                    await CompleteSessionAsync();
                }
            }
        }

        // =====================================
        // LOAD SAVED FOCUS SETTINGS
        // =====================================

        private void ApplySavedFocusDuration()
        {
            if (hasStarted || isRunning || isSaving)
                return;

            int savedDuration = Preferences.Default.Get(
                FocusDurationKey, 25);

            // Accept only supported durations.
            savedDuration = savedDuration switch
            {
                45 => 45,
                60 => 60,
                _ => 25
            };

            int selectedIndex = savedDuration switch
            {
                45 => 1,
                60 => 2,
                _ => 0
            };

            var picker =
                GetControl<Picker>("DurationPicker");

            durationMinutes = savedDuration;
            remainingSeconds = durationMinutes * 60;

            if (picker != null)
            {
                picker.SelectedIndex = selectedIndex;
            }

            UpdateTimerDisplay();
            UpdateButtons();
        }

        // =====================================
        // LOAD ASSIGNMENTS
        // =====================================

        private async Task LoadTasksAsync()
        {
            try
            {
                var picker =
                    GetControl<Picker>("TaskPicker");

                if (picker == null)
                    return;

                int previousTaskId =
                    (picker.SelectedItem as StudentTask)?
                    .TaskID ?? 0;

                tasks = (await database.GetTasksAsync())
                    .Where(t => !t.IsCompleted)
                    .OrderBy(t => t.DueDate)
                    .ToList();

                picker.ItemsSource = tasks;

                if (hasStarted && activeTask != null)
                {
                    picker.SelectedItem =
                        tasks.FirstOrDefault(t =>
                            t.TaskID == activeTask.TaskID);
                }
                else
                {
                    picker.SelectedItem =
                        tasks.FirstOrDefault(t =>
                            t.TaskID == previousTaskId);
                }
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
        // LOAD STUDY STATISTICS
        // =====================================

        private async Task LoadStatisticsAsync()
        {
            try
            {
                var sessions =
                    await database.GetSessionsAsync();

                int totalMinutes =
                    sessions.Sum(s => s.DurationMinutes);

                var sessionsLabel =
                    GetControl<Label>("TotalSessionsLabel");

                var minutesLabel =
                    GetControl<Label>("TotalMinutesLabel");

                if (sessionsLabel != null)
                {
                    sessionsLabel.Text =
                        sessions.Count.ToString();
                }

                if (minutesLabel != null)
                {
                    minutesLabel.Text =
                        $"{totalMinutes} min";
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Statistics Error",
                    ex.Message,
                    "OK");
            }
        }

        // =====================================
        // CHANGE STUDY DURATION
        // =====================================

        private void Duration_Changed(
            object? sender,
            EventArgs e)
        {
            if (hasStarted || isSaving)
                return;

            var picker =
                GetControl<Picker>("DurationPicker");

            if (picker == null)
                return;

            durationMinutes = picker.SelectedIndex switch
            {
                1 => 45,
                2 => 60,
                _ => 25
            };

            remainingSeconds = durationMinutes * 60;

            UpdateTimerDisplay();
            UpdateButtons();
        }

        // =====================================
        // START / RESUME TIMER
        // =====================================

        private async void Start_Clicked(
            object? sender,
            EventArgs e)
        {
            if (isRunning || isSaving)
                return;

            if (!hasStarted)
            {
                var taskPicker =
                    GetControl<Picker>("TaskPicker");

                if (taskPicker?.SelectedItem
                    is not StudentTask selectedTask)
                {
                    await DisplayAlertAsync(
                        "Select Assignment",
                        "Please choose an assignment first.",
                        "OK");

                    return;
                }

                activeTask = selectedTask;
                sessionStartTime = DateTime.Now;
                hasStarted = true;
            }

            if (remainingSeconds <= 0)
            {
                remainingSeconds = durationMinutes * 60;
            }

            targetEndTime =
                DateTime.UtcNow.AddSeconds(remainingSeconds);

            isRunning = true;

            timer.Start();

            UpdateTimerDisplay();
            UpdateButtons();
        }

        // =====================================
        // PAUSE TIMER
        // =====================================

        private void Pause_Clicked(
            object? sender,
            EventArgs e)
        {
            if (!isRunning || isSaving)
                return;

            UpdateRemainingTime();

            timer.Stop();
            isRunning = false;

            UpdateTimerDisplay();
            UpdateButtons();
        }

        // =====================================
        // RESET TIMER
        // =====================================

        private void Reset_Clicked(
            object? sender,
            EventArgs e)
        {
            if (isSaving)
                return;

            timer.Stop();

            isRunning = false;
            hasStarted = false;
            activeTask = null;

            remainingSeconds = durationMinutes * 60;

            UpdateTimerDisplay();
            UpdateButtons();
        }

        // =====================================
        // TIMER TICK
        // =====================================

        private async void Timer_Tick(
            object? sender,
            EventArgs e)
        {
            if (!isRunning || isSaving)
                return;

            UpdateRemainingTime();
            UpdateTimerDisplay();

            if (remainingSeconds <= 0)
            {
                timer.Stop();
                isRunning = false;

                await CompleteSessionAsync();
            }
        }

        // =====================================
        // UPDATE REMAINING TIME
        // =====================================

        private void UpdateRemainingTime()
        {
            if (!isRunning)
                return;

            double secondsLeft =
                (targetEndTime - DateTime.UtcNow)
                .TotalSeconds;

            remainingSeconds = Math.Max(
                0,
                (int)Math.Ceiling(secondsLeft));
        }

        // =====================================
        // SAVE COMPLETED STUDY SESSION
        // =====================================

        private async Task CompleteSessionAsync()
        {
            if (isSaving)
                return;

            isSaving = true;

            UpdateButtons();
            UpdateTimerDisplay();

            try
            {
                if (activeTask == null)
                {
                    throw new InvalidOperationException(
                        "No assignment was selected.");
                }

                var session = new StudySession
                {
                    TaskID = activeTask.TaskID,
                    StartTime = sessionStartTime,
                    DurationMinutes = durationMinutes
                };

                await database.SaveSessionAsync(session);

                // Reset session before showing the alert.
                hasStarted = false;
                activeTask = null;
                remainingSeconds = durationMinutes * 60;

                await LoadStatisticsAsync();

                await DisplayAlertAsync(
                    "Session Complete!",
                    $"Excellent work! You completed " +
                    $"{durationMinutes} minutes of focused study.",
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

                UpdateTimerDisplay();
                UpdateButtons();
            }
        }

        // =====================================
        // UPDATE TIMER DISPLAY
        // =====================================

        private void UpdateTimerDisplay()
        {
            var timerLabel =
                GetControl<Label>("TimerLabel");

            var statusLabel =
                GetControl<Label>("TimerStatusLabel");

            var progressBar =
                GetControl<ProgressBar>("TimerProgress");

            int minutes = remainingSeconds / 60;
            int seconds = remainingSeconds % 60;

            if (timerLabel != null)
            {
                timerLabel.Text =
                    $"{minutes:00}:{seconds:00}";
            }

            if (statusLabel != null)
            {
                if (isSaving)
                {
                    statusLabel.Text =
                        "Saving study session...";
                }
                else if (isRunning)
                {
                    statusLabel.Text =
                        "Focus session in progress";
                }
                else if (hasStarted)
                {
                    statusLabel.Text =
                        "Session paused";
                }
                else
                {
                    statusLabel.Text =
                        "Ready to focus";
                }
            }

            if (progressBar != null)
            {
                double totalSeconds =
                    durationMinutes * 60.0;

                double progress =
                    1.0 - remainingSeconds / totalSeconds;

                progressBar.Progress =
                    Math.Clamp(progress, 0.0, 1.0);
            }
        }

        // =====================================
        // UPDATE BUTTON STATES
        // =====================================

        private void UpdateButtons()
        {
            var startButton =
                GetControl<Button>("StartButton");

            var pauseButton =
                GetControl<Button>("PauseButton");

            var durationPicker =
                GetControl<Picker>("DurationPicker");

            var taskPicker =
                GetControl<Picker>("TaskPicker");

            if (startButton != null)
            {
                startButton.IsEnabled =
                    !isRunning && !isSaving;

                startButton.Text =
                    hasStarted ? "Resume" : "Start";
            }

            if (pauseButton != null)
            {
                pauseButton.IsEnabled =
                    isRunning && !isSaving;
            }

            if (durationPicker != null)
            {
                durationPicker.IsEnabled =
                    !hasStarted && !isSaving;
            }

            if (taskPicker != null)
            {
                taskPicker.IsEnabled =
                    !hasStarted && !isSaving;
            }
        }
    }
}
