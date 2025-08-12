using MySeleniumNUnitFramework.Base;
using OpenQA.Selenium;

namespace MySeleniumNUnitFramework.Pages;

public class LoginPage : BasePage
{
    
    private By loginEmailInput = By.XPath("//input[@data-qa='login-email']");
    private By loginPasswordInput = By.XPath("//input[@data-qa='login-password']");
    private By loginButton = By.XPath("//button[@data-qa='login-button']");
    
    public LoginPage(IWebDriver driver) : base(driver)
    {
    }

    public override bool IsPageLoaded()
    {
        return IsElementDisplayed(loginEmailInput) && IsElementDisplayed(loginPasswordInput) && IsElementDisplayed(loginButton);
    }
    
    public DashboardPage LoginToDashboard(string email, string password)
    {
        SendKeys(loginEmailInput, email);
        SendKeys(loginPasswordInput, password);
        Click(loginButton);

        return new DashboardPage(driver);
    }
}