using OpenQA.Selenium;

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
