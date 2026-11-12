
using Microsoft.Extensions.DependencyInjection;

namespace TaskFlowPro
{
    public partial class App : Application
    {
        private readonly IServiceProvider services;

        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            services = serviceProvider;
        }

        protected override Window CreateWindow(
            IActivationState? activationState)
        {
            return new Window(
                services.GetRequiredService<AppShell>());
        }
    }
}
