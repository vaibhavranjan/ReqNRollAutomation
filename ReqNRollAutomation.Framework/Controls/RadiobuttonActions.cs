using OpenQA.Selenium;
using ReqNRollAutomation.Framework.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReqNRollAutomation.Framework.Controls
{
    public class RadiobuttonActions
    {
        private By _locator;
        private BasePage _page;

        public RadiobuttonActions(BasePage page, By locator)
        {
            _page = page;
            _locator = locator;
        }

        private IWebElement Element => _page.FindElement(_locator);

        public void Select()
        {
            if (!Element.Selected)
            {
                Element.Click();
            }
        }

        public void Deselect()
        {
            if (Element.Selected)
            {
                Element.Click();
            }
        }

        public bool IsSelected()
        {
            return Element.Selected;
        }

        public bool IsEnabled()
        {
            return Element.Enabled;
        }

        public bool IsDisabled()
        {
            return !Element.Enabled;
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
