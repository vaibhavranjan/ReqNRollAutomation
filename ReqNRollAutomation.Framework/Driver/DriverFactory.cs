using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Remote;
using ReqNRollAutomation.Framework.Constants;
using ReqNRollAutomation.Framework.Configuration;

namespace ReqNRollAutomation.Framework.Driver
{
    public class DriverFactory
    {
        private IWebDriver _driver;
        private readonly ConfigReader configReader;
        public DriverFactory(ConfigReader configReader) 
        {
            this.configReader = configReader;
        }

        public IWebDriver GetDriver()
        {
            return configReader.ExecutionMode == AutomationEnums.ExecutionMode.Local ? CreateLocalDriver() : CreateRemoteDriver();
        }

        private IWebDriver CreateLocalDriver()
        {
            DriverOptions options = configReader.Browser switch
            {
                AutomationEnums.BrowserType.Chrome => new ChromeOptions(),

                AutomationEnums.BrowserType.Firefox => new FirefoxOptions(),

                AutomationEnums.BrowserType.Edge => new EdgeOptions(),

                _ => throw new NotSupportedException(
                    $"Browser '{configReader.Browser}' is not supported.")
            };

            
            switch (configReader.Browser)
            {
                case AutomationEnums.BrowserType.Chrome:
                    ((ChromeOptions)options).AddArgument("--start-maximized");
                    ((ChromeOptions)options).AddUserProfilePreference("credentials_enable_service", false);
                    ((ChromeOptions)options).AddUserProfilePreference("profile.password_manager_enabled", false);
                    ((ChromeOptions)options).AddUserProfilePreference("profile.password_manager_leak_detection", false);

                    // Disable notification popups
                    ((ChromeOptions)options).AddUserProfilePreference("profile.default_content_setting_values.notifications", 2);

                    // Optional Chrome flags
                    ((ChromeOptions)options).AddArgument("--disable-save-password-bubble");
                    ((ChromeOptions)options).AddArgument("--disable-features=PasswordCheck");
                    _driver = new ChromeDriver((ChromeOptions)options);
                    break;
                case AutomationEnums.BrowserType.Firefox:
                    _driver = new FirefoxDriver((FirefoxOptions)options);
                    break;
                 case AutomationEnums.BrowserType.Edge:
                    ((EdgeOptions)options).AddArgument("--start-maximized");
                    _driver = new EdgeDriver((EdgeOptions)options);
                    break;
                default:
                    throw new ArgumentException($"Unsupported browser type: {configReader.Browser}");
            }
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(configReader.ImplicitWait);
            return _driver;
        }


        private IWebDriver CreateRemoteDriver()
        {
            DriverOptions options = configReader.Browser switch
            {
                AutomationEnums.BrowserType.Chrome => new ChromeOptions(),

                AutomationEnums.BrowserType.Firefox => new FirefoxOptions(),

                AutomationEnums.BrowserType.Edge => new EdgeOptions(),

                _ => throw new NotSupportedException(
                    $"Browser '{configReader.Browser}' is not supported.")
            };

            switch(configReader.Browser)
            {
                case AutomationEnums.BrowserType.Chrome:
                    ((ChromeOptions)options).AddArgument("--start-maximized");
                    break;
                case AutomationEnums.BrowserType.Firefox:
                    break;
                case AutomationEnums.BrowserType.Edge:
                    ((EdgeOptions)options).AddArgument("--start-maximized");
                    break;
                default:
                    throw new ArgumentException($"Unsupported browser type: {configReader.Browser}");
            }
            //((ChromeOptions)options).AddArgument("--start-maximized");
            //_driver = new RemoteWebDriver(
            //    new Uri(configReader.GridUrl),
            //    options);           


            _driver = new RemoteWebDriver(new Uri(configReader.GridUrl), options);
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(configReader.ImplicitWait);
            return _driver;
        }
    }
}
