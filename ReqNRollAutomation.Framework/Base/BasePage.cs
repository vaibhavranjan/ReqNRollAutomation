using OpenQA.Selenium;
using ReqNRollAutomation.Framework.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReqNRollAutomation.Framework.Base
{
    public class BasePage
    {
        protected IWebDriver driver;

        public BasePage(DriverManager driverManager)
        {
            this.driver = driverManager.Driver;
        }

        #region common selenium actions
        public void ClearTextBox(By locator)
        {
            driver.FindElement(locator).Clear();
        }

        public void EnterText(By locator, string text)
        {
            driver.FindElement(locator).Clear();
            driver.FindElement(locator).SendKeys(text);
        }

        public void ClickElement(By locator)
        {
            driver.FindElement(locator).Click();
        }

        public string GetElementText(By locator)
        {
            return driver.FindElement(locator).Text;
        }



        #endregion
        //Add more common methods for all pages here, like WaitForElement, ClickElement, etc.
    }
}
