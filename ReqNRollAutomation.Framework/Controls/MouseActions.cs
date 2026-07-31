using OpenQA.Selenium;
using OpenQA.Selenium.DevTools.V148.Runtime;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using ReqNRollAutomation.Framework.Base;
using ReqNRollAutomation.Framework.Driver;
using ReqNRollAutomation.Framework.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReqNRollAutomation.Framework.Controls
{
    public class MouseActions
    {
        
        private readonly By _locator;
        private readonly BasePage _page;
        private readonly IWebDriver driver;

        public MouseActions(BasePage page, By locator)
        {
            _page = page;
            _locator = locator;            
            driver = _page.Driver;
        }

        
        public IWebElement Element => _page.FindElement(_locator);
        private Actions Actions => new Actions(driver);
        public void DoubleClick()
        {
            Actions.DoubleClick(Element).Perform();
        }

        public void RightClick()
        {
            Actions.ContextClick(Element).Perform();
        }
        public void Hover()
        {
           Actions.MoveToElement(Element).Perform();
        }

        public void JavaScriptHover()
        {          
            
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].dispatchEvent( new MouseEvent('mouseover', { bubbles: true }));", Element);
        }
    }
}
