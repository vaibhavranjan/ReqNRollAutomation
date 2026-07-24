using OpenQA.Selenium;
using ReqNRollAutomation.Framework.Base;
using ReqNRollAutomation.Framework.Configuration;
using ReqNRollAutomation.Framework.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReqNRollAutomation.Framework.Pages
{
    public class LoginPage : BasePage
    {
        
        public LoginPage(DriverManager driverManager) : base(driverManager)
        {
        }

        #region locators
        private By loginPageTitle => By.XPath("//h5[contains(@class, 'orangehrm-login-title')]");
        private By username => By.Name("username");
        private By password => By.Name("password");
        private By loginButton => By.XPath("//button[@type='submit']");
        #endregion

        #region LoginPage Actions
        public string GetLoginPageTitle()
        {
            return GetElementText(loginPageTitle);
        }

        public void EnterUsername(string userName)
        {
           EnterText(username, userName);
        }

        public void EnterPassword(string userName)
        {
            EnterText(password, userName);
        }

        public void ClickLogin()
        {
            ClickElement(loginButton);
        }

        protected void Login(string userName, string passWord)
        {
            EnterText(username, userName);
            EnterText(password, passWord);
            ClickElement(loginButton);
        }
        #endregion

    }
}
