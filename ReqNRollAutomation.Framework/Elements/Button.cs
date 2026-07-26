using OpenQA.Selenium;
using ReqNRollAutomation.Framework.Base;
using ReqNRollAutomation.Framework.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReqNRollAutomation.Framework.Elements
{
    internal class Button
    {
        private readonly By _locator;
        private readonly BasePage _page;
        public Button(By locator, BasePage page)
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
