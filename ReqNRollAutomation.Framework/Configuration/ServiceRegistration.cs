using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenQA.Selenium;
using ReqNRollAutomation.Framework.Driver;
using ReqNRollAutomation.Framework.Pages;
using System;
using System.Collections.Generic;
using System.Security.Authentication.ExtendedProtection;
using System.Text;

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

            return services;
        }
    }
}
