using Microsoft.Extensions.Configuration;
using ReqNRollAutomation.Framework.Browser;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ReqNRollAutomation.Framework.Configuration
{
    public class ConfigReader
    {
        public IConfiguration _configuration;
        

        public ConfigReader(IConfiguration cofiguration)
        {
            this._configuration = cofiguration;
        }

        public BrowserType Browser => Enum.Parse<BrowserType>(_configuration["Browser"]);
        public string? BaseUrl => _configuration["BaseUrl"];
        public bool Headless => bool.Parse(_configuration["Headless"]);
        public string? Username => _configuration["Username"];
        public string? Password => _configuration["Password"];            

            
    }
}
