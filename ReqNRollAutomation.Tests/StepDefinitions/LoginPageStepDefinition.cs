using Reqnroll;
using ReqNRollAutomation.Framework.Configuration;
using ReqNRollAutomation.Framework.Pages;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReqNRollAutomation.Tests.StepDefinitions
{
    [Binding]
    public class LoginPageStepDefinition
    {
        private LoginPage loginPage;
        private readonly ConfigReader configReader;


        public LoginPageStepDefinition(LoginPage loginPage, ConfigReader configReader)
        {
            this.loginPage = loginPage;
            this.configReader = configReader;
        }


        [Given("User is on login page")]
        public void GivenUserIsOnLoginPage()
        {
            Assert.AreEqual("Login", loginPage.GetLoginPageTitle());
        }

        [When("User enters username")]
        public void WhenUserEntersUsername()
        {
            loginPage.EnterUsername(configReader.Username);
        }

        [When("user enters the password")]
        public void WhenUserEntersThePassword()
        {

            loginPage.EnterPassword(configReader.Password);
        }

        [When("User clicks on the login button")]
        public void WhenUserClicksOnTheLoginButton()
        {
            throw new PendingStepException();
        }

    }
}
