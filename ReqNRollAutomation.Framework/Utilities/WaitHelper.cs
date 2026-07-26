using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ReqNRollAutomation.Framework.Driver;

namespace ReqNRollAutomation.Framework.Utilities
{
    public class WaitHelper
    {
        private readonly DriverManager _driverManager;

        public WaitHelper(DriverManager driverManager)
        {
            this._driverManager = driverManager;
        }


        public bool WaitForElementToBeVisible(By elementLocator, int timeoutInSeconds)
        {
            WebDriverWait wait = new WebDriverWait(_driverManager.Driver, TimeSpan.FromSeconds(timeoutInSeconds));
            return wait.Until(driver => 
                {
                    try
                    {
                        return driver.FindElement(elementLocator).Displayed;
                    }
                    catch (NoSuchElementException)
                    {
                        return false;
                    }
                    catch (StaleElementReferenceException)
                    {
                        return false;
                    }
                });
        }

        public bool WaitForElementToBeClickable(By elementLocator, int timeoutInSeconds)
        {
            WebDriverWait wait = new WebDriverWait(_driverManager.Driver, TimeSpan.FromSeconds(timeoutInSeconds));
            return wait.Until(driver =>
            {
                try
                {
                    return driver.FindElement(elementLocator).Enabled && driver.FindElement(elementLocator).Displayed;
                }
                catch (NoSuchElementException)
                {
                    return false;
                }
                catch (StaleElementReferenceException)
                {
                    return false;
                }
            });
        }

        public bool WaitForElementUntilExists(By elementLocator, int timeoutInSeconds)
        {
            WebDriverWait wait = new WebDriverWait(_driverManager.Driver, TimeSpan.FromSeconds(timeoutInSeconds));
            return wait.Until(driver =>
            {
                try
                {
                    driver.FindElement(elementLocator);
                    return true;
                }
                catch
                {
                    return false;
                }
            });
        }


        public bool WaitUntilPageLoads(int timeoutInSeconds)
        {
            WebDriverWait wait = new WebDriverWait(_driverManager.Driver, TimeSpan.FromSeconds(timeoutInSeconds));
            return wait.Until(Driver =>
            {
                return ((IJavaScriptExecutor)_driverManager.Driver)
           .ExecuteScript("return document.readyState")
           .Equals("complete");
            }
                );
        }

        public bool WaitForElementToBeInVisible(By elementLocator, int timeoutInSeconds)
        {
            WebDriverWait wait = new WebDriverWait(_driverManager.Driver, TimeSpan.FromSeconds(timeoutInSeconds));
            return wait.Until(driver =>
            {
                try
                {
                    return !driver.FindElement(elementLocator).Displayed;
                }
                catch (NoSuchElementException)
                {
                    return true;
                }
                catch (StaleElementReferenceException)
                {
                    return true;
                }
            });
        }
    }
}
