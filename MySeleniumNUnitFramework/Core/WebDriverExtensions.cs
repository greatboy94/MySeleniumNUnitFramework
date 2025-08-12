using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace MySeleniumNUnitFramework.Core;

public static class WebDriverExtensions
{
    // Waits for the element to be visible
    public static void WaitForElementToBeVisible(this IWebDriver driver, By locator, int timeoutInSeconds = 10)
    {
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
        wait.Until(ExpectedConditions.ElementIsVisible(locator));
    }

    // Waits for the element to be clickable by locator
    public static void WaitForElementToBeClickable(this IWebDriver driver, By locator, int timeoutInSeconds = 10)
    {
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
        wait.Until(ExpectedConditions.ElementToBeClickable(locator));
    }
    
    // Waits for the element to be clickable by IWebElement
    public static void WaitForElementToBeClickable(this IWebDriver driver, IWebElement element, int timeoutInSeconds = 10)
    {
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
        wait.Until(ExpectedConditions.ElementToBeClickable(element));
    }

    // Validation for is element present
    public static bool IsElementPresent(this IWebDriver driver, By locator)
    {
        try
        {
            driver.FindElement(locator);
            return true;
        }
        catch (NoSuchElementException)
        {
            return false;
        }
    }

    // JavaScript Click for some cases where need click pushed
    public static void JavaScriptClick(this IWebDriver driver, IWebElement element)
    {
        IJavaScriptExecutor executor = (IJavaScriptExecutor)driver;
        executor.ExecuteScript("arguments[0].click();", element);
    }
    
    // Get Text from a system-based validators
    public static string GetValidationMessage(this IWebDriver driver, By locator)
    {
        var element = driver.FindElement(locator);
        return (string)((IJavaScriptExecutor)driver)
            .ExecuteScript("return arguments[0].validationMessage;", element);
    }
}