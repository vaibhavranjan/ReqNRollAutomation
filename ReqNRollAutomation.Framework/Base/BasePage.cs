using OpenQA.Selenium;
using ReqNRollAutomation.Framework.Driver;
using ReqNRollAutomation.Framework.Utilities;

namespace ReqNRollAutomation.Framework.Base
{
    public class BasePage
    {
        protected IWebDriver driver;
        private readonly WaitHelper _waitHelper;

        public BasePage(DriverManager driverManager, WaitHelper waitHelper)
        {
            this.driver = driverManager.Driver;
            this._waitHelper = waitHelper;
        }

        #region common selenium actions

        public IWebElement GetElement(By locator)
        {
            _waitHelper.WaitForElementToBeVisible(locator, 30);
            return driver.FindElement(locator);
        }
        public void ClearTextBox(By locator)
        {
            _waitHelper.WaitForElementToBeVisible(locator, 30);
            driver.FindElement(locator).Clear();
        }

        public void EnterText(By locator, string text)
        {
            _waitHelper.WaitForElementToBeVisible(locator, 30);
            driver.FindElement(locator).Clear();
            driver.FindElement(locator).SendKeys(text);
        }

        public void ClickElement(By locator)
        {
            _waitHelper.WaitForElementToBeClickable(locator, 30);
            driver.FindElement(locator).Click();
        }

        public string GetElementText(By locator)
        {
            _waitHelper.WaitForElementToBeVisible(locator, 30);
            return driver.FindElement(locator).Text;
        }



        #endregion
        //Add more common methods for all pages here, like WaitForElement, ClickElement, etc.
    }
}
