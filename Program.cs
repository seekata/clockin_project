using ClockInProject.Forms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ClockInProject
{
    internal static class Program
    {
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
            var serviceProvider = serviceCollection.BuildServiceProvider();
            Application.Run(serviceProvider.GetRequiredService<LoginForm>());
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

            // Register LoginForm
            services.AddTransient<LoginForm>();
        }
    }
}