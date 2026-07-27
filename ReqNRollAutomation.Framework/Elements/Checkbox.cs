using OpenQA.Selenium;
using ReqNRollAutomation.Framework.Base;
using ReqNRollAutomation.Framework.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReqNRollAutomation.Framework.Elements
{
    internal class Checkbox
    {
        private readonly By _locator;
        private BasePage _page;

        public Checkbox(BasePage page, By locator)
        {
            _page = page;
            _locator = locator;
        }

        private IWebElement Element => _page.GetElement(_locator);
        //checked ucheck toggle isSelected\

        public void Check()
        {
            
            if (!Element.Selected)
            {
                Element.Click();
            }
        }

        public void UnCheck()
        {
            if (Element.Selected)
            {
                Element.Click();
            }
        }

        public void Toggle()
        {
            Element.Click();
        }

        public bool isChecked()
        {
           return Element.Selected;
        }

    }
}
