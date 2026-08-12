using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace ReqNRollAutomation.Framework.Reporting
{
    public static class ExtentReportManager
    {
        private static ExtentReports? _extentReports;

        public static void InitializeReport()
        {
            string reportDirectory = Path.Combine(
                Directory.GetCurrentDirectory(),
                "ExtentReport");

            Directory.CreateDirectory(reportDirectory);

            string reportPath = Path.Combine(
                reportDirectory,
                "ExtentReport.html");

            var sparkReporter = new ExtentSparkReporter(reportPath);

            _extentReports = new ExtentReports();

            _extentReports.AttachReporter(sparkReporter);
        }

        public static void FlushReport()
        {
            _extentReports?.Flush();
        }

        public static ExtentTest CreateTest(string featureName,string scenarioName)
        {
            return _extentReports!.CreateTest(scenarioName, featureName);
        }
    }
}
