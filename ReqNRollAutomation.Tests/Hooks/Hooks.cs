using Microsoft.Extensions.Logging;
using Reqnroll;
using ReqNRollAutomation.Framework.Configuration;
using ReqNRollAutomation.Framework.Driver;
using ReqNRollAutomation.Framework.Utilities;
using Allure.Net.Commons;

namespace ReqNRollAutomation.Tests.Hooks
{
    [Binding]
    public sealed class Hooks
    {
        // For additional details on Reqnroll hooks see https://go.reqnroll.net/doc-hooks
        private readonly ScenarioContext _scenarioContext;
        private readonly DriverManager _driverManager;
        private readonly ConfigReader _configReader;
        private readonly ILogger<Hooks> _logger;

        public Hooks(ScenarioContext scenarioContext, DriverManager driverManager, ConfigReader configReader, ILogger<Hooks> logger)
        {
            _scenarioContext = scenarioContext;
            _driverManager = driverManager;
            _configReader = configReader;
            _logger = logger;
        }

        #region HooksExamples not in use, but provided as examples of how to use hooks in Reqnroll


        [BeforeScenario("@tag1")]
        public void BeforeScenarioWithTag()
        {
            // Example of filtering hooks using tags. (in this case, this 'before scenario' hook will execute if the feature/scenario contains the tag '@tag1')
            // See https://go.reqnroll.net/doc-hooks#tag-scoping

            //TODO: implement logic that has to run before executing each scenario

        }

        [BeforeScenario(Order = 1)]
        public void FirstBeforeScenario()
        {
            // Example of ordering the execution of hooks
            // See https://go.reqnroll.net/doc-hooks#hook-execution-order

            //TODO: implement logic that has to run before executing each scenario
        }

        #endregion


        #region HooksExamples in use, these are the hooks that will execute before and after each scenario
        [BeforeScenario]
        public void BeforeScenario()
        {
            //TODO: implement logic that has to run before executing each scenario
            _logger.LogInformation("BeforeScenarioWithTag executed.");
            _driverManager.Driver.Navigate().GoToUrl(_configReader.BaseUrl);
        }

        [AfterScenario]
        public void AfterScenario()
        {
            try
            {
                if (_scenarioContext.TestError != null)
                {
                    _logger.LogError(
                        _scenarioContext.TestError,
                        "Scenario failed: {ScenarioName}",
                        _scenarioContext.ScenarioInfo.Title);

                    string screenshotPath = ScreenshotHelper.CaptureScreenshot(_driverManager.Driver,_scenarioContext.ScenarioInfo.Title);
                    AllureApi.AddAttachment("Failure Screenshot", "image/png", screenshotPath);
                }
            }
            finally
            {
                _logger.LogInformation(
                    "AfterScenario executed for: {ScenarioName}",
                    _scenarioContext.ScenarioInfo.Title);

                _driverManager.Driver.Quit();
            }
        }
        #endregion

    }
}