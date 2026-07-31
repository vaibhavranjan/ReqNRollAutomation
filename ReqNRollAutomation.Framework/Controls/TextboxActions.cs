using OpenQA.Selenium;
using ReqNRollAutomation.Framework.Base;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace ReqNRollAutomation.Framework.Controls
{
    public class TextboxActions
    {
        private By _locator;
        private BasePage _page;

        public TextboxActions(BasePage page, By locator)
        {
            _page = page;
            _locator = locator;
        }

        private IWebElement Element => _page.FindElement(_locator);

        public void EnterText(string text)
        {
            Element.Clear();
            Element.SendKeys(text);
        }

        public void ClearText()
        {
            Element.Clear();
        }

        public void AppendText(string text)
        {
            Element.SendKeys(text);
        }

        public string GetText()
        {
            return Element.GetAttribute("value");
        }

        public string GetPlaceholderText()
        {
            return Element.GetAttribute("placeholder");
        }

        public bool IsEmpty()
        {
            return string.IsNullOrEmpty(GetText());
        }

        public string GetAttribute(string attributeName)
        {
            return Element.GetAttribute(attributeName);
        }
    }
}
