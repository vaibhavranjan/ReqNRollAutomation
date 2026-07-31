using OpenQA.Selenium;
using ReqNRollAutomation.Framework.Base;
using ReqNRollAutomation.Framework.Driver;
using ReqNRollAutomation.Framework.Controls;
using ReqNRollAutomation.Framework.Utilities;

namespace ReqNRollAutomation.Framework.Pages
{
    public class LoginPage : BasePage
    {
        
        public LoginPage(DriverManager driverManager, WaitHelper waitHelper) : base(driverManager, waitHelper)
        {
             
        }

        #region locators
        private By LoginPageTitle => By.XPath("//h5[contains(@class, 'orangehrm-login-title')]");
        private By UserName => By.Name("username");
        private By Password => By.Name("password");
        private By LoginButton => By.XPath("//button[@type='submit']");
            
        #endregion

        #region LoginPage Actions
        public string GetLoginPageTitle()
        {
            return GetText(LoginPageTitle);
        }

        public void EnterUsername(string username)
        {
            Type(UserName, username);
        }

        public void EnterPassword(string password)
        {
            Type(Password, password);
        }

        public void ClickLogin()
        {
            Click(LoginButton);
        }

        protected void Login(string username, string password)
        {
            Type(UserName, username);
            Type(Password, password);
            Click(LoginButton);
        }

        #endregion

    }
}
