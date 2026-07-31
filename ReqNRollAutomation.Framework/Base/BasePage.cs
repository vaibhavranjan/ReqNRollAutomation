using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using ReqNRollAutomation.Framework.Driver;
using ReqNRollAutomation.Framework.Controls;
using ReqNRollAutomation.Framework.Utilities;
using System.Xml.Linq;

namespace ReqNRollAutomation.Framework.Base
{
    public class BasePage
    {
        protected readonly IWebDriver driver;
        private readonly WaitHelper _waitHelper;

        public BasePage(DriverManager driverManager, WaitHelper waitHelper)
        {
            this.driver = driverManager.Driver;
            this._waitHelper = waitHelper;
        }

        //Exposing the driver
        public IWebDriver Driver => driver;

        #region Element Wrapper

        
        public TextboxActions Textbox(By locator) => new TextboxActions(this, locator);
        public RadiobuttonActions Radiobutton(By locator) => new RadiobuttonActions(this, locator);
        public DropdownActions Dropdown(By locator) => new DropdownActions(this, locator);
        public MouseActions Mouse(By locator) => new MouseActions(this, locator);
        #endregion

        #region common selenium actions

        public IWebElement FindElement(By locator)
        {
            _waitHelper.WaitForElementToBeVisible(locator, 30);
            return driver.FindElement(locator);
        }

        public bool IsDisplayed(By locator)
        {
            return FindElement(locator).Displayed;
        }

        public string GetText(By locator)
        {
            return FindElement(locator).Text;
        }
        public void Clear(By locator)
        {
            _waitHelper.WaitForElementToBeVisible(locator, 30);
            FindElement(locator).Clear();
        }

        public void Type(By locator, string text)
        {
            _waitHelper.WaitForElementToBeVisible(locator, 30);
            FindElement(locator).Clear();
            FindElement(locator).SendKeys(text);
        }

        public void Click(By locator)
        {
            _waitHelper.WaitForElementToBeClickable(locator, 30);
            FindElement(locator).Click();
        }

        public void JavaScriptClick(By locator)
        {
            _waitHelper.WaitForElementToBeVisible(locator, 30);
            IWebElement element = FindElement(locator);
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].click();", element);
        }
        public void ScrollIntoView(By locator)
        {
            _waitHelper.WaitForElementToBeVisible(locator, 30);
            IWebElement element = FindElement(locator);
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].scrollIntoView();", element);
        }
        



        #endregion
        //Add more common methods for all pages here, like WaitForElement, ClickElement, etc.
    }
}
