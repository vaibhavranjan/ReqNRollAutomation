using Reqnroll;
using ReqNRollAutomation.Framework.Configuration;
using ReqNRollAutomation.Framework.Pages;
using ReqNRollAutomation.Framework.Reader.Excel;

namespace ReqNRollAutomation.Tests.StepDefinitions
{
    [Binding]
    public class LoginPageStepDefinition
    {
        private LoginPage loginPage;
        private DashboardPage dashboardPage;
        private readonly ConfigReader configReader;
        private readonly IExcelReader excelReader;


        public LoginPageStepDefinition(LoginPage loginPage,DashboardPage dashboardPage, ConfigReader configReader, IExcelReader excelReader)
        {
            this.loginPage = loginPage;
            this.configReader = configReader;
            this.dashboardPage = dashboardPage;
            this.excelReader = excelReader;
        }


        [Given("User is on login page")]
        public void GivenUserIsOnLoginPage()
        {
            Assert.AreEqual("Login", loginPage.GetLoginPageTitle());
        }

        [When("User enters username")]
        public void WhenUserEntersUsername()
        {
            string abc = excelReader.GetCellValue(@"C:\Vaibhav_Work\ReqNRollAutomation\ReqNRollAutomation.Tests\Data\Excel\ExcelData.xlsx", "Login", "A2");
            loginPage.EnterUsername(excelReader.GetCellValue(@"C:\Vaibhav_Work\ReqNRollAutomation\ReqNRollAutomation.Tests\Data\Excel\ExcelData.xlsx", "Login","A2"));
        }

        [When("user enters the password")]
        public void WhenUserEntersThePassword()
        {

            loginPage.EnterPassword(configReader.Password);
        }

        [When("User clicks on the login button")]
        public void WhenUserClicksOnTheLoginButton()
        {
            loginPage.ClickLogin();
        }

        [Then("I verify user is on dashboard page")]
        public void ThenIVerifyUserIsOnDashboardPage()
        {
            Assert.AreEqual("Dashboardddd", dashboardPage.GetDashboardPageTitle());
        }


    }
}
