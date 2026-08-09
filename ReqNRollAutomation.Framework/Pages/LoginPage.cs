using OpenQA.Selenium;
using ReqNRollAutomation.Framework.Base;
using ReqNRollAutomation.Framework.Driver;
using ReqNRollAutomation.Framework.Controls;
using ReqNRollAutomation.Framework.Utilities;
using Microsoft.Extensions.Logging;


namespace ReqNRollAutomation.Framework.Pages
{
    public class LoginPage : BasePage
    {
        private readonly ILogger<LoginPage> _logger;
        public LoginPage(DriverManager driverManager, WaitHelper waitHelper, ILogger<LoginPage> logger) : base(driverManager, waitHelper)
        {
            _logger = logger;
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
            _logger.LogInformation("Getting login page title.");
            return GetText(LoginPageTitle);
        }

        public void EnterUsername(string username)
        {
            _logger.LogInformation("Entering username: {Username}", username);
            Type(UserName, username);
        }

        public void EnterPassword(string password)
        {
            _logger.LogInformation("Entering password: {Password}", password);
            Type(Password, password);
        }

        public void ClickLogin()
        {
            _logger.LogInformation("Clicking login button.");
            Click(LoginButton);
        }

        protected void Login(string username, string password)
        {
            _logger.LogInformation("Entering username: {Username}", username);
            EnterUsername(username);
            _logger.LogInformation("Entering password: {Password}", password);
            EnterPassword(password);
            _logger.LogInformation("Clicking login button.");
            ClickLogin();
        }

        #endregion

    }
}
