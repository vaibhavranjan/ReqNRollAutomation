using OpenQA.Selenium;
using ReqNRollAutomation.Framework.Base;
using ReqNRollAutomation.Framework.Configuration;
using ReqNRollAutomation.Framework.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReqNRollAutomation.Framework.Pages
{
    public class DashboardPage : BasePage
    {
        
        public DashboardPage(DriverManager driverManager) : base(driverManager)
        {
        }

        #region locators
        private By DashboardPageTitle => By.XPath("//h6[normalize-space()='Dashboard']");
        #endregion

        #region LoginPage Actions
        public string GetDashboardPageTitle()
        {
            return GetElementText(DashboardPageTitle);
        }
        #endregion

    }
}
