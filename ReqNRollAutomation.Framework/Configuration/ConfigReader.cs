using Microsoft.Extensions.Configuration;
using ReqNRollAutomation.Framework.Constants;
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

        public AutomationEnums.BrowserType Browser => Enum.Parse<AutomationEnums.BrowserType>(_configuration["Browser"]);
        public string? BaseUrl => _configuration["BaseUrl"];
        public bool Headless => bool.Parse(_configuration["Headless"]);
        public string? Username => _configuration["Username"];
        public string? Password => _configuration["Password"];
        public AutomationEnums.ExecutionMode ExecutionMode => Enum.Parse<AutomationEnums.ExecutionMode>(_configuration["ExecutionMode"]);
        public string? GridUrl => _configuration["GridUrl"];
        public int ImplicitWait => int.Parse(_configuration["ImplicitWait"]);


    }
}
