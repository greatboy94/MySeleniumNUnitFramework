using Allure.Net.Commons;
using OpenQA.Selenium;

namespace MySeleniumNUnitFramework.Utilities;

public static class AllureAttachments
{
    public static void AttachScreenshot(IWebDriver driver, string name = "Screenshot")
    {
        try
        {
            if (driver is ITakesScreenshot screenshotTaker)
            {
                var screenshot = screenshotTaker.GetScreenshot();
                var screenshotBytes = screenshot.AsByteArray;
                
                AllureApi.AddAttachment(name, "image/png", screenshotBytes, $"{name}.png");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to attach screenshot to Allure: {ex.Message}");
        }
    }
}