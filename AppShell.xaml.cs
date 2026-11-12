
using Microsoft.Extensions.DependencyInjection;
using TaskFlowPro.Views;

namespace TaskFlowPro;

public partial class AppShell : Shell
{
    public AppShell(IServiceProvider services)
    {
        InitializeComponent();

        var tabBar = new TabBar
        {
            Route = "main"
        };

        tabBar.Items.Add(CreateTab(
            "Dashboard", "dashboard",
            services.GetRequiredService<DashboardPage>));

        tabBar.Items.Add(CreateTab(
            "Tasks", "tasks",
            services.GetRequiredService<TasksPage>));

        tabBar.Items.Add(CreateTab(
            "Calendar", "calendar",
            services.GetRequiredService<CalendarPage>));

        tabBar.Items.Add(CreateTab(
            "Focus", "focus",
            services.GetRequiredService<FocusPage>));

        tabBar.Items.Add(CreateTab(
            "Analytics", "analytics",
            services.GetRequiredService<AnalyticsPage>));

        tabBar.Items.Add(CreateTab(
            "Goals", "goals",
            services.GetRequiredService<GoalsPage>));

        tabBar.Items.Add(CreateTab(
            "Settings", "settings",
            services.GetRequiredService<SettingsPage>));

        Items.Add(tabBar);

        Routing.RegisterRoute(
            nameof(TaskEditorPage),
            typeof(TaskEditorPage));

        Routing.RegisterRoute(
            nameof(CoursesPage),
            typeof(CoursesPage));
    }

    private static ShellContent CreateTab(
        string title,
        string route,
        Func<Page> pageFactory)
    {
        return new ShellContent
        {
            Title = title,
            Route = route,
            ContentTemplate = new DataTemplate(pageFactory)
        };
    }
}
