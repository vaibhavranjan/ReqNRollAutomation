using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ReqNRollAutomation.Framework.Driver;
using ReqNRollAutomation.Framework.Logging;
using ReqNRollAutomation.Framework.Pages;
using ReqNRollAutomation.Framework.Reader.Excel;
using ReqNRollAutomation.Framework.Utilities;
using Serilog;
namespace ReqNRollAutomation.Framework.Configuration
{
    public static class ServiceRegistration
    {
        public static IServiceCollection RegisterServices() 
        {
            IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettingUI.json", optional: false)
            .Build();

            var services = new ServiceCollection();

            services.AddSingleton<IConfiguration>(configuration);

            services.AddSingleton<ConfigReader>();
            services.AddTransient<IExcelReader, ClosedXmlExcelReader>();

            services.AddScoped<DriverFactory>();
            services.AddScoped<DriverManager>();

            services.AddTransient<LoginPage>();
            // services.AddScoped<HomePage>();
            services.AddTransient<DashboardPage>();

            services.AddTransient<WaitHelper>();

            SerilogConfiguration.ConfigureLogger();

            services.AddLogging(builder =>
            {
                builder.ClearProviders();
                builder.AddSerilog();
            });

            return services;
        }
    }
}
