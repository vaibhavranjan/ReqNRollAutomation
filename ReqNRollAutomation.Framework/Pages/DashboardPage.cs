using OpenQA.Selenium;
using ReqNRollAutomation.Framework.Base;
using ReqNRollAutomation.Framework.Driver;
using ReqNRollAutomation.Framework.Utilities;
namespace ReqNRollAutomation.Framework.Pages
{
    public class DashboardPage : BasePage
    {
        
        public DashboardPage(DriverManager driverManager, WaitHelper waitHelper) : base(driverManager, waitHelper)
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
