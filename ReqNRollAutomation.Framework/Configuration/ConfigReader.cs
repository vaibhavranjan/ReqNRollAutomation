using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ReqNRollAutomation.Framework.Configuration
{
    internal class ConfigReader
    {
        public IConfiguration _configuration;
        

        public ConfigReader(IConfiguration cofiguration)
        {
            this._configuration = cofiguration;
        }

        public string? Browser => _configuration["Browser"];
        public string? BaseUrl => _configuration["BaseUrl"];
        public string? Headless => _configuration["Headless"];
        public string? Username => _configuration["Username"];
        public string? Password => _configuration["Password"];

        public void ReadConfig()
        {
            _configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettingUI.json", optional: false, reloadOnChange: true)
                    .Build();            

        }

            

            
    }
}
