using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReqNRollAutomation.Framework.Utilities
{
    public static class ScreenshotHelper
    {
        public static string CaptureScreenshot(IWebDriver driver, string screenshotName)
        {
            if (driver is not ITakesScreenshot takesScreenshot)
            {
                throw new InvalidOperationException("Driver does not support screenshots.");
            }

            string projectDirectory = Directory.GetCurrentDirectory();

            string screenshotsFolder = Path.Combine(projectDirectory, "Screenshots");

            if (!Directory.Exists(screenshotsFolder))
            {
                Directory.CreateDirectory(screenshotsFolder);
            }

            string fileName =
                $"{screenshotName}_{DateTime.Now:yyyyMMdd_HHmmss}.png";

            string filePath = Path.Combine(screenshotsFolder, fileName);

            Screenshot screenshot = takesScreenshot.GetScreenshot();

            screenshot.SaveAsFile(filePath);

            return filePath;
        }
    }
}
