using OpenQA.Selenium;
using ReqNRollAutomation.Framework.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReqNRollAutomation.Framework.Elements
{
    public class Textbox
    {
        private By _locator;
        private BasePage _page;

        public Textbox(BasePage page, By locator)
        {
            _page = page;
            _locator = locator;
        }

        private IWebElement Elemet => _page.GetElement(_locator);

        public void EnterText(string text)
        {
            _page.EnterText(_locator, text);
        }
    }
}
