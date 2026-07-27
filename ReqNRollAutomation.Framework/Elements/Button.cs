using OpenQA.Selenium;
using ReqNRollAutomation.Framework.Base;
using ReqNRollAutomation.Framework.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReqNRollAutomation.Framework.Elements
{
    public class Button
    {
        private readonly By _locator;
        private readonly BasePage _page;
        public Button(BasePage page, By locator)
        {
           
            _locator = locator;
            _page = page;
        }

        private IWebElement Element => _page.GetElement(_locator);

        public void Click()
        {
            Element.Click();
        }

        public bool IsDisplayed()
        {
            return Element.Displayed;
        }

        public string GetText()
        {
            return Element.Text;
        }
    }
}
