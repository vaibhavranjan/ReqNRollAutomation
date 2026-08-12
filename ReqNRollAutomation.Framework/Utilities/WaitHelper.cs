using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ReqNRollAutomation.Framework.Driver;
using ReqNRollAutomation.Framework.Exceptions;
using System.Linq.Expressions;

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
            try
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
            catch (WebDriverTimeoutException ex)
            {
                throw new ElementNotFoundException(elementLocator, ex);
            }
        }

        public bool WaitForElementToBeClickable(By elementLocator, int timeoutInSeconds)
        {
            try
            {
                WebDriverWait wait = new WebDriverWait(_driverManager.Driver, TimeSpan.FromSeconds(timeoutInSeconds));
                return wait.Until(driver =>
                {
                    try
                    {
                       IWebElement element = driver.FindElement(elementLocator);
                        return element.Enabled && element.Displayed;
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
            catch (WebDriverTimeoutException ex)
            {
                throw new ElementNotFoundException(elementLocator,ex);
            }
        }

        public bool WaitForElementUntilExists(By elementLocator, int timeoutInSeconds)
        {
            try
            {
                WebDriverWait wait = new WebDriverWait(_driverManager.Driver, TimeSpan.FromSeconds(timeoutInSeconds));
                return wait.Until(driver =>
                {
                    try
                    {
                        driver.FindElement(elementLocator);
                        return true;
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
            catch (WebDriverTimeoutException ex)
            {
                throw new ElementNotFoundException(
                    elementLocator,
                    ex);
            }

        }


        public bool WaitUntilPageLoads(int timeoutInSeconds)
        {
            try
            {
                WebDriverWait wait = new WebDriverWait(_driverManager.Driver, TimeSpan.FromSeconds(timeoutInSeconds));
                return wait.Until(Driver =>
                {
                    return ((IJavaScriptExecutor)_driverManager.Driver)
               .ExecuteScript("return document.readyState")
               .Equals("complete");
                });
            }
            catch (WebDriverTimeoutException ex)
            {
                throw new FrameworkException(
                    $"Page did not finish loading within {timeoutInSeconds} seconds.",
                    ex);
            }
        }

        public bool WaitForElementToBeInVisible(By elementLocator, int timeoutInSeconds)
        {
            try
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
            catch (WebDriverTimeoutException ex)
            {
                throw new FrameworkException(
                    $"Element did not become invisible within {timeoutInSeconds} seconds. " +
                    $"Locator: {elementLocator}",
                    ex);
            }
        }
    }
}
