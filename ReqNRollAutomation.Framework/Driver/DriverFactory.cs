using Microsoft.Extensions.Configuration;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.DevTools.V148.Browser;
using ReqNRollAutomation.Framework.Browser;
using ReqNRollAutomation.Framework.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReqNRollAutomation.Framework.Driver
{
    public class DriverFactory
    {
        private readonly ConfigReader configReader;
        public DriverFactory(ConfigReader configReader) 
        {
            this.configReader = configReader;
        }

        public IWebDriver GetDriver()
        {
            switch (configReader.Browser)
            {
                case BrowserType.Chrome:
                    return new ChromeDriver();
                    break;
                case BrowserType.Firefox:
                    return new ChromeDriver();
                    break;
                default:
                    throw new ArgumentException($"Unsupported browser type: {configReader.Browser}");
            }
        }
    }
}
