
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using TaskFlowPro.Data;
using TaskFlowPro.Models;

namespace TaskFlowPro.Views
{
    public partial class GoalsPage : ContentPage
    {
        private readonly AppDatabase database;

        private List<AcademicGoal> goals = new();

        private int editingGoalId = 0;

        public GoalsPage(AppDatabase db)
        {
            InitializeComponent();
            database = db;
        }

        // Safely find XAML controls
        private T? GetControl<T>(string name)
            where T : Element
        {
            return base.FindByName(name) as T;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadGoalsAsync();
        }

        // ==================================
        // LOAD GOALS
        // ==================================

        private async Task LoadGoalsAsync()
        {
            try
            {
                goals = await database.GetGoalsAsync();

                UpdateStatistics();
                RenderGoals();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Database Error",
                    ex.Message,
                    "OK");
            }
        }

        // ==================================
        // SAVE / UPDATE GOAL
        // ==================================

        private async void SaveGoal_Clicked(
            object? sender,
            EventArgs e)
        {
            var titleEntry =
                GetControl<Entry>("GoalTitleEntry");

            var targetEntry =
                GetControl<Entry>("TargetEntry");

            var currentEntry =
                GetControl<Entry>("CurrentEntry");

            var deadlinePicker =
                GetControl<DatePicker>("DeadlinePicker");

            if (titleEntry == null ||
                targetEntry == null ||
                currentEntry == null ||
                deadlinePicker == null)
            {
                return;
            }

            string title =
                titleEntry.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(title))
            {
                await DisplayAlertAsync(
                    "Validation Error",
                    "Please enter a goal title.",
                    "OK");
                return;
            }

            if (!int.TryParse(targetEntry.Text,
                out int target) || target <= 0)
            {
                await DisplayAlertAsync(
                    "Validation Error",
                    "Target value must be greater than zero.",
                    "OK");
                return;
            }

            if (!int.TryParse(currentEntry.Text,
                out int current) ||
                current < 0 ||
                current > target)
            {
                await DisplayAlertAsync(
                    "Validation Error",
                    "Current progress must be between 0 and the target.",
                    "OK");
                return;
            }

            try
            {
                var goal = new AcademicGoal
                {
                    GoalID = editingGoalId,
                    Title = title,
                    TargetValue = target,
                    CurrentValue = current,
                    Deadline =
                        deadlinePicker.Date ?? DateTime.Today
                };

                await database.SaveGoalAsync(goal);

                ClearForm();
                await LoadGoalsAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Save Error",
                    ex.Message,
                    "OK");
            }
        }

        // ==================================
        // STATISTICS
        // ==================================

        private void UpdateStatistics()
        {
            int total = goals.Count;

            int completed = goals.Count(g =>
                g.TargetValue > 0 &&
                g.CurrentValue >= g.TargetValue);

            int active = total - completed;

            SetLabel("TotalGoalsLabel",
                total.ToString());

            SetLabel("ActiveGoalsLabel",
                active.ToString());

            SetLabel("CompletedGoalsLabel",
                completed.ToString());

            SetLabel(
                "BottomSummaryLabel",
                $"{completed} of {total} goals completed");
        }

        // ==================================
        // RENDER GOALS
        // ==================================

        private void RenderGoals()
        {
            var container =
                GetControl<VerticalStackLayout>(
                    "GoalsContainer");

            var emptyLabel =
                GetControl<Label>("EmptyGoalsLabel");

            if (container == null)
                return;

            container.Children.Clear();

            if (emptyLabel != null)
            {
                emptyLabel.IsVisible =
                    goals.Count == 0;
            }

            foreach (var goal in goals
                .OrderBy(g => g.Deadline))
            {
                container.Children.Add(
                    CreateGoalCard(goal));
            }
        }

        private View CreateGoalCard(AcademicGoal goal)
        {
            double progress = goal.TargetValue > 0
                ? (double)goal.CurrentValue /
                  goal.TargetValue
                : 0;

            progress = Math.Clamp(progress, 0, 1);

            bool completed =
                goal.TargetValue > 0 &&
                goal.CurrentValue >= goal.TargetValue;

            var titleLabel = new Label
            {
                Text = goal.Title,
                FontSize = 19,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#172554")
            };

            var statusLabel = new Label
            {
                Text = completed
                    ? "Completed"
                    : "In Progress",
                FontSize = 13,
                TextColor = completed
                    ? Color.FromArgb("#16A34A")
                    : Color.FromArgb("#D97706")
            };

            var progressLabel = new Label
            {
                Text =
                    $"{goal.CurrentValue} / {goal.TargetValue}" +
                    $"  ({progress * 100:F0}%)",
                TextColor = Color.FromArgb("#475569")
            };

            var progressBar = new ProgressBar
            {
                Progress = progress,
                ProgressColor =
                    Color.FromArgb("#2563EB"),
                BackgroundColor =
                    Color.FromArgb("#E2E8F0")
            };

            var deadlineLabel = new Label
            {
                Text =
                    $"Deadline: {goal.Deadline:MMMM dd, yyyy}",
                TextColor = Color.FromArgb("#64748B")
            };

            var editButton = new Button
            {
                Text = "Edit",
                BackgroundColor =
                    Color.FromArgb("#DBEAFE"),
                TextColor =
                    Color.FromArgb("#1D4ED8"),
                CornerRadius = 10
            };

            editButton.Clicked += (s, e) =>
            {
                EditGoal(goal);
            };

            var incrementButton = new Button
            {
                Text = "+1 Progress",
                BackgroundColor =
                    Color.FromArgb("#DCFCE7"),
                TextColor =
                    Color.FromArgb("#166534"),
                CornerRadius = 10,
                IsEnabled = !completed
            };

            incrementButton.Clicked += async (s, e) =>
            {
                await IncrementGoalAsync(goal);
            };

            var buttons = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(
                        GridLength.Star),
                    new ColumnDefinition(
                        GridLength.Star)
                },
                ColumnSpacing = 10
            };

            buttons.Add(editButton);
            buttons.Add(incrementButton);
            Grid.SetColumn(incrementButton, 1);

            var layout = new VerticalStackLayout
            {
                Spacing = 12,
                Children =
                {
                    titleLabel,
                    statusLabel,
                    progressLabel,
                    progressBar,
                    deadlineLabel,
                    buttons
                }
            };

            return new Border
            {
                BackgroundColor = Colors.White,
                Stroke = Color.FromArgb("#E2E8F0"),
                StrokeShape =
                    new Microsoft.Maui.Controls.Shapes
                    .RoundRectangle
                    {
                        CornerRadius =
                            new CornerRadius(16)
                    },
                Padding = new Thickness(18),
                Content = layout
            };
        }

        // ==================================
        // EDIT GOAL
        // ==================================

        private void EditGoal(AcademicGoal goal)
        {
            editingGoalId = goal.GoalID;

            var titleEntry =
                GetControl<Entry>("GoalTitleEntry");

            var targetEntry =
                GetControl<Entry>("TargetEntry");

            var currentEntry =
                GetControl<Entry>("CurrentEntry");

            var deadlinePicker =
                GetControl<DatePicker>("DeadlinePicker");

            var heading =
                GetControl<Label>("EditorHeading");

            if (titleEntry != null)
                titleEntry.Text = goal.Title;

            if (targetEntry != null)
                targetEntry.Text =
                    goal.TargetValue.ToString();

            if (currentEntry != null)
                currentEntry.Text =
                    goal.CurrentValue.ToString();

            if (deadlinePicker != null)
                deadlinePicker.Date = goal.Deadline;

            if (heading != null)
                heading.Text = "Edit Academic Goal";
        }

        // ==================================
        // INCREMENT PROGRESS
        // ==================================

        private async Task IncrementGoalAsync(
            AcademicGoal goal)
        {
            if (goal.CurrentValue >= goal.TargetValue)
                return;

            try
            {
                goal.CurrentValue++;

                await database.SaveGoalAsync(goal);
                await LoadGoalsAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Update Error",
                    ex.Message,
                    "OK");
            }
        }

        // ==================================
        // CLEAR FORM
        // ==================================

        private void ClearForm_Clicked(
            object? sender,
            EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            editingGoalId = 0;

            var titleEntry =
                GetControl<Entry>("GoalTitleEntry");

            var targetEntry =
                GetControl<Entry>("TargetEntry");

            var currentEntry =
                GetControl<Entry>("CurrentEntry");

            var deadlinePicker =
                GetControl<DatePicker>("DeadlinePicker");

            var heading =
                GetControl<Label>("EditorHeading");

            if (titleEntry != null)
                titleEntry.Text = "";

            if (targetEntry != null)
                targetEntry.Text = "";

            if (currentEntry != null)
                currentEntry.Text = "0";

            if (deadlinePicker != null)
                deadlinePicker.Date = DateTime.Today;

            if (heading != null)
                heading.Text = "Create Academic Goal";
        }

        // ==================================
        // LABEL HELPER
        // ==================================

        private void SetLabel(
            string name,
            string text)
        {
            var label = GetControl<Label>(name);

            if (label != null)
                label.Text = text;
        }
    }
}
