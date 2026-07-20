using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Security.Authentication.ExtendedProtection;
using System.Text;

namespace ReqNRollAutomation.Framework.Configuration
{
    internal static class ServiceRegistration
    {
        public static IServiceProvider RegisterService() 
        {
            IConfiguration _configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettingUI.json", optional: false, reloadOnChange: true)
                    .Build();

            var services = new ServiceCollection();
            services.AddSingleton<IConfiguration>(_configuration);
            services.AddSingleton<ConfigReader>();


            return services.BuildServiceProvider();
        }
    }
}
