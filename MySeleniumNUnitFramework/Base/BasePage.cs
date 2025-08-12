using MySeleniumNUnitFramework.Core;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace MySeleniumNUnitFramework.Base;

public abstract class BasePage
{
    protected readonly IWebDriver driver;
    protected readonly WebDriverWait wait;
    
    public BasePage(IWebDriver driver)
    {
        this.driver = driver;
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }
    
    // Checks if page fully loaded for validation
    public abstract bool IsPageLoaded();

    // Wrapper for typing in inputs
    protected void SendKeys(By locator, string text)
    {
        var element = driver.FindElement(locator);
        element.Clear();
        element.SendKeys(text);
    }
    
    // Wrapper for clicking to buttons by locator
    protected void Click(By locator)
    {
        driver.WaitForElementToBeClickable(locator);
        driver.FindElement(locator).Click();
    }
    
    // Wrapper for clicking to buttons by IWebElement
    protected void Click(IWebElement element)
    {
        driver.WaitForElementToBeClickable(element);
        element.Click();
    }

    // Wrapper for getting text of buttons, links or just textfield
    protected string GetText(By locator)
    {
        driver.WaitForElementToBeVisible(locator);
        return driver.FindElement(locator).Text;
    }

    // Validation for Element Displayed
    protected bool IsElementDisplayed(By locator, int timeoutInSeconds = 5)
    {
        try
        {
            driver.WaitForElementToBeVisible(locator, timeoutInSeconds);
            return true;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    // Selector for selecting drop down by value
    protected void SelectDropDownByValue(By locator, string optionValue)
    {
        driver.WaitForElementToBeClickable(locator, 5);
        var dropDown= driver.FindElement(locator);
        new SelectElement(dropDown).SelectByValue(optionValue);
    }
    
    // Selector for selecting drop down by text
    protected void SelectDropDownByText(By locator, string optionText)
    {
        driver.WaitForElementToBeClickable(locator, 5);
        var dropDown= driver.FindElement(locator);
        new SelectElement(dropDown).SelectByText(optionText);
    }
    
    // Selector for selecting drop down by index
    protected void SelectDropDownByIndex(By locator, int optionIndex)
    {
        driver.WaitForElementToBeClickable(locator, 5);
        var dropDown= driver.FindElement(locator);
        new SelectElement(dropDown).SelectByIndex(optionIndex);
    }
    
    // JavaScript Scroller till to the element by locator
    public void ScrollToElement(By locator)
    {
        IJavaScriptExecutor jsExecutor = (IJavaScriptExecutor)driver;
        // driver.WaitForElementVisible(locator);
        // Scroll until the element is in view
        var elementToScrollTo = driver.FindElement(locator);
        jsExecutor.ExecuteScript("arguments[0].scrollIntoView(true ,{ behavior: 'instant', block: 'center' });", elementToScrollTo);
    }
    
    // JavaScript Scroller till to the element by IWebElement
    public void ScrollToElement(IWebElement element)
    {
        IJavaScriptExecutor jsExecutor = (IJavaScriptExecutor)driver;
        // Scroll until the element is in view
        jsExecutor.ExecuteScript("arguments[0].scrollIntoView({ behavior: 'instant', block: 'center' });", element);
    }

    // Clicks to Pop-up to Accept 
    public void JavaScriptAlertAccept()
    {
        IAlert alert = driver.SwitchTo().Alert();
        alert.Accept();
    }
    
    // Clicks to Pop-up to Dismiss 
    public void JavaScriptAlertDismiss()
    {
        IAlert alert = driver.SwitchTo().Alert();
        alert.Dismiss();
    }
    
    // Gets text from Pop-up Text field
    public string JavaScriptAlertGetText()
    {
        IAlert alert = driver.SwitchTo().Alert();
        return alert.Text;
    }
}