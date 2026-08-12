using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.BrowsingContext;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReqNRollAutomation.Framework.Exceptions
{
    public class ElementNotFoundException : FrameworkException
    {
        public By Locator { get; }
        public ElementNotFoundException(By locator)
            : base($"Element was not found. Locator: {locator}")
        {
            Locator = locator;
        }

        public ElementNotFoundException( By locator, Exception innerException)
            :base($"Element was not found. Locator: {locator}", innerException)
        {
            Locator = locator;
        }
    }
}
