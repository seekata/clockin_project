using ClockinProject.Forms;
using ClockInProject.Forms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ClockInProject
{
    internal static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Create a service collection and configure our services
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);

            // Build the service provider and run the application
            ServiceProvider = serviceCollection.BuildServiceProvider();

            var dbService = ServiceProvider.GetRequiredService<LocalDbService>();
            var user = dbService.GetFirstUser().Result;

            if (user == null)
            {
                ServiceProvider.GetRequiredService<LoginForm>().Show();
            }
            else
            {
                var mainForm = ServiceProvider.GetRequiredService<MainForm>();
                mainForm.SetUser(user);
                mainForm.Show();
                //ServiceProvider.GetRequiredService<ReportsForm>().Show();
            }

            Application.Run();
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            // Add logging
            services.AddLogging(builder =>
            {
                builder.AddDebug(); // Log to debug window
                builder.AddConsole(); // Log to console
                builder.SetMinimumLevel(LogLevel.Debug); // Set minimum log level
            });

            // Register LocalDbService as a singleton
            services.AddSingleton<LocalDbService>();

            // Register forms
            services.AddTransient<LoginForm>();
            services.AddTransient<MainForm>();
            services.AddTransient<SettingsForm>();
            services.AddTransient<ReportsForm>();
        }
    }
}