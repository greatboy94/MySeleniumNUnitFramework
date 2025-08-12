using Allure.Net.Commons;
using MySeleniumNUnitFramework.Core;
using MySeleniumNUnitFramework.Models;
using MySeleniumNUnitFramework.Pages;
using MySeleniumNUnitFramework.TestDataReaders;
using MySeleniumNUnitFramework.Utilities;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;

namespace MySeleniumNUnitFramework.Base;

public abstract class BaseTest
{
    public ThreadLocal<IWebDriver> driver = new();
    private AllureLifecycle allure;
    protected UserModel defaultUser;
    
    /* Switcher for login, if true, no need to implement Login for every test
       implement one time in [Setup] method and every time test methods
       will get this login data from [Setup]
     */
    protected virtual bool AutoLogin => true;
    
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        // This runs once before all tests in the class
    }
    
    [SetUp]
    public void Setup()
    {
        // Initialize browser
        // remote:true will execute tests in Remote Server, remote:false will execute tests in locally
        driver.Value = BrowserFactory.GetDriver(Configuration.Browser, Configuration.Headless, remote: false);
        allure = AllureLifecycle.Instance;

        // Implementation of Centralized Login
        if (AutoLogin)
        {
            defaultUser = (LoginTestDataReader.GetValidLoginData().First()[0] as UserModel)!;
        
            var loginPage = new LoginPage(GetDriver());
            Assert.That(loginPage.IsPageLoaded, Is.True, "Login page was not loaded");
            loginPage.LoginToDashboard(defaultUser.Email, defaultUser.Password);
        }
    }
    
    public IWebDriver GetDriver()
    {
        return driver.Value;
    }
    
    // [AllureTitle] attribute does not exist is C#, that is why, created Custom Title for Readability of Allure Report
    protected void SetAllureTitle(string title)
    {
        AllureLifecycle.Instance.UpdateTestCase(x => x.name = title);
    }

    [TearDown]
    public void TearDown()
    {
        // Take a screenshot when test is failed
        if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
        {
            AllureAttachments.AttachScreenshot(driver.Value);
        }
        
        // Close browser
        driver.Value?.Quit();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        // This runs once after all tests in the class
    }
}