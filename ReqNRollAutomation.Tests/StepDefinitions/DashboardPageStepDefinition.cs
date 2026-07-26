using Reqnroll;
using ReqNRollAutomation.Framework.Configuration;
using ReqNRollAutomation.Framework.Pages;

namespace ReqNRollAutomation.Tests.StepDefinitions
{
    [Binding]
    public class DashboardPageStepDefinition
    {
        private LoginPage loginPage;
        private readonly ConfigReader configReader;


        public DashboardPageStepDefinition(LoginPage loginPage, ConfigReader configReader)
        {
            this.loginPage = loginPage;
            this.configReader = configReader;
        }


        

    }
}
