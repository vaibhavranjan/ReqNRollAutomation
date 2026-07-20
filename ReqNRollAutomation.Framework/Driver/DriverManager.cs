using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReqNRollAutomation.Framework.Driver
{
    public class DriverManager
    {
        public IWebDriver Driver { get; }

        public DriverManager(DriverFactory factory)
        {
            Driver = factory.GetDriver();
        }
    }
}
