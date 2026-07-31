using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using ReqNRollAutomation.Framework.Base;
using ReqNRollAutomation.Framework.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReqNRollAutomation.Framework.Controls
{
    public class DropdownActions
    {
        
        private By _locator;
        private BasePage _page;

        public DropdownActions(BasePage page, By locator)
        {
            _page = page;
            _locator = locator;
        }

        
        public IWebElement Element => _page.FindElement(_locator);
        private SelectElement Select => new SelectElement(Element);

        public void SelectByText(string text)
        {
            Select.SelectByText(text);
        }

        public void SelectByValue(string value)
        {
            Select.SelectByValue(value);
        }

        public void SelectByIndex(int index)
        {
            Select.SelectByIndex(index);
        }

        public string GetSelectedText()
        {
            return Select.SelectedOption.Text;
        }
    }
}
