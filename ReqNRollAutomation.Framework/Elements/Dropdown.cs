using OpenQA.Selenium;
using ReqNRollAutomation.Framework.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReqNRollAutomation.Framework.Elements
{
    public class Dropdown
    {
        private By _locator;
        private BasePage _page;

        public Dropdown(BasePage page, By locator)
        {
            _page = page;
            _locator = locator;
        }
    }
}
