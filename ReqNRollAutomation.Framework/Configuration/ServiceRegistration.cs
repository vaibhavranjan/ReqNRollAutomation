using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ReqNRollAutomation.Framework.Driver;
using ReqNRollAutomation.Framework.Pages;
using ReqNRollAutomation.Framework.Utilities;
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

            services.AddScoped<DriverFactory>();
            services.AddScoped<DriverManager>();

            services.AddTransient<LoginPage>();
            // services.AddScoped<HomePage>();
            services.AddTransient<DashboardPage>();

            services.AddTransient<WaitHelper>();

            return services;
        }
    }
}
