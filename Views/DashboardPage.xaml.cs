
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using TaskFlowPro.Data;
using TaskFlowPro.Services;

namespace TaskFlowPro.Views
{
    public partial class DashboardPage : ContentPage
    {
        // =====================================
        // SERVICES
        // =====================================

        private readonly AppDatabase database;
        private readonly WeatherService weatherService;

        // =====================================
        // WEATHER STATE
        // =====================================

        private DateTime lastWeatherRefresh =
            DateTime.MinValue;

        private bool weatherIsLoading = false;

        // =====================================
        // CONSTRUCTOR
        // =====================================

        public DashboardPage(
            AppDatabase db,
            WeatherService weather)
        {
            InitializeComponent();

            database = db;
            weatherService = weather;
        }

        // =====================================
        // SAFE CONTROL LOOKUP
        // =====================================

        private T? GetControl<T>(string name)
            where T : Element
        {
            return base.FindByName(name) as T;
        }

        // =====================================
        // PAGE APPEARING
        // =====================================

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Refresh local SQLite data.
            await LoadDashboardAsync();

            // Refresh cloud weather if necessary.
            await LoadWeatherAsync();
        }

        // =====================================
        // LOAD DASHBOARD DATA
        // =====================================

        private async Task LoadDashboardAsync()
        {
            try
            {
                var tasks =
                    await database.GetTasksAsync();

                // Total assignments
                SetLabel(
                    "TotalTasksLabel",
                    tasks.Count.ToString());

                // Completed assignments
                int completed =
                    tasks.Count(t => t.IsCompleted);

                SetLabel(
                    "CompletedTasksLabel",
                    completed.ToString());

                // Upcoming assignments
                var upcoming =
                    GetControl<CollectionView>(
                        "UpcomingTasks");

                if (upcoming != null)
                {
                    upcoming.ItemsSource = tasks
                        .Where(t => !t.IsCompleted)
                        .OrderBy(t => t.DueDate)
                        .Take(10)
                        .ToList();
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
        // LOAD CLOUD WEATHER
        // =====================================

        private async Task LoadWeatherAsync(
            bool forceRefresh = false)
        {
            if (weatherIsLoading)
                return;

            // Avoid unnecessary API requests.
            if (!forceRefresh &&
                DateTime.UtcNow - lastWeatherRefresh <
                TimeSpan.FromMinutes(15))
            {
                return;
            }

            weatherIsLoading = true;

            var loading =
                GetControl<ActivityIndicator>(
                    "WeatherLoadingIndicator");

            var refreshButton =
                GetControl<Button>(
                    "RefreshWeatherButton");

            if (loading != null)
            {
                loading.IsVisible = true;
                loading.IsRunning = true;
            }

            if (refreshButton != null)
            {
                refreshButton.IsEnabled = false;
            }

            SetLabel(
                "WeatherConditionLabel",
                "Updating weather...");

            try
            {
                // Call the real Open-Meteo API.
                WeatherInfo weather =
                    await weatherService.GetWeatherAsync();

                // Location
                SetLabel(
                    "WeatherLocationLabel",
                    weather.Location);

                // Temperature
                SetLabel(
                    "WeatherTemperatureLabel",
                    $"{weather.Temperature:F0}°F");

                // Current conditions
                SetLabel(
                    "WeatherConditionLabel",
                    weather.Condition);

                // Feels-like temperature
                SetLabel(
                    "WeatherFeelsLikeLabel",
                    $"Feels like: {weather.FeelsLike:F0}°F");

                // Humidity
                SetLabel(
                    "WeatherHumidityLabel",
                    $"Humidity: {weather.Humidity}%");

                // Wind speed
                SetLabel(
                    "WeatherWindLabel",
                    $"Wind: {weather.WindSpeed:F0} mph");

                // Weather-based study recommendation
                SetLabel(
                    "WeatherAdviceLabel",
                    weather.StudyAdvice);

                // Update timestamp
                SetLabel(
                    "WeatherUpdatedLabel",
                    $"Updated: {DateTime.Now:hh:mm tt} | Open-Meteo");

                lastWeatherRefresh = DateTime.UtcNow;
            }
            catch (Exception)
            {
                SetLabel(
                    "WeatherConditionLabel",
                    "Weather temporarily unavailable");

                SetLabel(
                    "WeatherAdviceLabel",
                    "Unable to retrieve weather. " +
                    "Check your internet connection " +
                    "and press Refresh Weather.");

                SetLabel(
                    "WeatherUpdatedLabel",
                    "Cloud connection unavailable");
            }
            finally
            {
                weatherIsLoading = false;

                if (loading != null)
                {
                    loading.IsRunning = false;
                    loading.IsVisible = false;
                }

                if (refreshButton != null)
                {
                    refreshButton.IsEnabled = true;
                }
            }
        }

        // =====================================
        // REFRESH WEATHER BUTTON
        // =====================================

        private async void RefreshWeather_Clicked(
            object? sender,
            EventArgs e)
        {
            await LoadWeatherAsync(true);
        }

        // =====================================
        // NEW ASSIGNMENT BUTTON
        // =====================================

        private async void NewTask_Clicked(
            object? sender,
            EventArgs e)
        {
            await Shell.Current.GoToAsync(
                nameof(TaskEditorPage));
        }

        // =====================================
        // MANAGE COURSES BUTTON
        // =====================================

        private async void Courses_Clicked(
            object? sender,
            EventArgs e)
        {
            await Shell.Current.GoToAsync(
                nameof(CoursesPage));
        }

        // =====================================
        // UPDATE NAMED LABELS
        // =====================================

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
    }
}
