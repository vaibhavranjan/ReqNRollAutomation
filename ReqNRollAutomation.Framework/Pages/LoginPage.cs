using OpenQA.Selenium;
using ReqNRollAutomation.Framework.Base;
using ReqNRollAutomation.Framework.Driver;
using ReqNRollAutomation.Framework.Elements;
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
            return GetElementText(LoginPageTitle);
        }

        public void EnterUsername(string userName)
        {
            Textbox(UserName).EnterText(userName);
        }

        public void EnterPassword(string password)
        {
            Textbox(Password).EnterText(password);
        }

        public void ClickLogin()
        {
            Button(LoginButton).Click();
        }

        protected void Login(string userName, string passWord)
        {
            Textbox(UserName).EnterText(userName);
            Textbox(Password).EnterText(passWord);
            Button(LoginButton).Click();
        }

        #endregion

    }
}
