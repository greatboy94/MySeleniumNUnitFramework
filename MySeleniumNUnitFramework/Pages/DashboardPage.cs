using MySeleniumNUnitFramework.Base;
using OpenQA.Selenium;

namespace MySeleniumNUnitFramework.Pages;

public class DashboardPage : BasePage
{
    private By loggedInUser = By.XPath("//i[@class='fa fa-user']");
    private By getLoggedUserName = By.XPath("//li/a/b");
    
    public DashboardPage(IWebDriver driver) : base(driver)
    {
    }

    public override bool IsPageLoaded()
    {
        return IsElementDisplayed(loggedInUser) && IsElementDisplayed(getLoggedUserName);
    }

    public string GetLoggedUserName()
    {
        return GetText(getLoggedUserName);
    }
}