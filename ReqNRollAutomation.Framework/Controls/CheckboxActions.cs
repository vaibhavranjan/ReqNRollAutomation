using OpenQA.Selenium;
using ReqNRollAutomation.Framework.Base;
using ReqNRollAutomation.Framework.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReqNRollAutomation.Framework.Controls
{
    internal class CheckboxActions
    {
        private readonly By _locator;
        private BasePage _page;

        public CheckboxActions(BasePage page, By locator)
        {
            _page = page;
            _locator = locator;
        }

        private IWebElement Element => _page.FindElement(_locator);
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
