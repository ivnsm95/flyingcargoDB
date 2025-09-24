using BasicDBManager.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;

namespace BasicDBManager
{
    internal static class Program
    {
        private static IHost? _host;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static async Task Main()
        {
            // Start the API server in the background
            _ = Task.Run(StartApiServer);

            // Wait a moment for the API to start
            await Task.Delay(3000);

            // Initialize and run the Windows Forms application
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }

        private static async Task StartApiServer()
        {
            try
            {
                Console.WriteLine("Starting API server on https://localhost:7001...");
                Console.WriteLine("===================================================");
                var builder = WebApplication.CreateBuilder();

                // Add configuration
                builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

                // Configure services using the startup class
                var startup = new ApiStartup(builder.Configuration);
                startup.ConfigureServices(builder.Services);

                // Configure the web host
                builder.WebHost.UseUrls("https://localhost:7001");

                var app = builder.Build();

                // Configure the request pipeline
                var env = app.Environment;
                startup.Configure(app, env);

                // Test database connection
                using (var scope = app.Services.CreateScope())
                {
                    try
                    {
                        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                        var canConnect = await context.Database.CanConnectAsync();
                        Console.WriteLine($"Database connection test: {canConnect}");
                        
                        if (canConnect)
                        {
                            // Test basic query
                            var productCount = await context.Products.CountAsync();
                            Console.WriteLine($"Found {productCount} products in database");
                        }
                        else
                        {
                            Console.WriteLine("Warning: Cannot connect to database. Please check connection string in appsettings.json");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Database connection error: {ex.Message}");
                        Console.WriteLine("Please check your database connection string in appsettings.json");
                    }
                }

                _host = app;
                Console.WriteLine("API server started successfully!");
                Console.WriteLine("===================================================");
                await app.RunAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CRITICAL ERROR: Failed to start API server");
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                Console.WriteLine($"Inner exception: {ex.InnerException?.Message}");
                MessageBox.Show($"Failed to start API server: {ex.Message}\n\nCheck console for details.", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void StopApiServer()
        {
            _host?.StopAsync().Wait(5000);
        }
    }
}