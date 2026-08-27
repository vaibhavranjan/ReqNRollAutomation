using Allure.Net.Commons;
using AventStack.ExtentReports;
using Microsoft.Extensions.Logging;
using Reqnroll;
using ReqNRollAutomation.Framework.Configuration;
using ReqNRollAutomation.Framework.Driver;
using ReqNRollAutomation.Framework.Reporting;
using ReqNRollAutomation.Framework.Utilities;

namespace ReqNRollAutomation.Tests.Hooks
{
    [Binding]
    public sealed class Hooks
    {
        // For additional details on Reqnroll hooks see https://go.reqnroll.net/doc-hooks
        private readonly ScenarioContext _scenarioContext;
        private readonly FeatureContext _featureContext;
        private readonly DriverManager _driverManager;
        private readonly ConfigReader _configReader;
        private readonly ILogger<Hooks> _logger;
        private ExtentTest? _extentTest;
        private ExtentTest? _currentStep;

        public Hooks(ScenarioContext scenarioContext, FeatureContext featureContext, DriverManager driverManager, ConfigReader configReader, ILogger<Hooks> logger)
        {
            _scenarioContext = scenarioContext;
            _featureContext = featureContext;
            _driverManager = driverManager;
            _configReader = configReader;
            _logger = logger;
        }

        #region Before Hooks

        [BeforeStep]
        public void BeforeStep()
        {
            string stepText = _scenarioContext.StepContext.StepInfo.Text;

            _currentStep = _extentTest!.CreateNode(_scenarioContext.StepContext.StepInfo.Text);
        }

        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            ExtentReportManager.InitializeReport();
        }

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

        [BeforeScenario]
        public void BeforeScenario()
        {
            //TODO: implement logic that has to run before executing each scenario
            _extentTest = ExtentReportManager.CreateTest(_featureContext.FeatureInfo.Title, _scenarioContext.ScenarioInfo.Title);
            var tags = _scenarioContext.ScenarioInfo.CombinedTags;
            if (tags.Any())
            {
                _extentTest.AssignCategory(tags);
            }
            _logger.LogInformation("BeforeScenarioWithTag executed.");
            _driverManager.Driver.Navigate().GoToUrl(_configReader.BaseUrl);
        }

        #endregion

        #region After Hooks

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

                    string screenshotPath = ScreenshotHelper.CaptureScreenshot(_driverManager.Driver, _scenarioContext.ScenarioInfo.Title);
                    AllureApi.AddAttachment("Failure Screenshot", "image/png", screenshotPath);
                    _extentTest!.Fail(_scenarioContext.TestError.Message)
                               .AddScreenCaptureFromPath(screenshotPath);

                }
                else
                {
                    _logger.LogInformation(
                        "Scenario passed: {ScenarioName}",
                        _scenarioContext.ScenarioInfo.Title);
                    _extentTest!.Pass("Scenario passed");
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

        [AfterTestRun]
        public static void AfterTestRun()
        {
            ExtentReportManager.FlushReport();
        }

        [AfterStep]
        public void AfterStep()
        {
            if (_scenarioContext.TestError == null)
            {
                _currentStep!.Pass("Step passed");
            }
            else
            {
                _currentStep!.Fail(_scenarioContext.TestError.Message);
            }
        }

        #endregion







    }
}