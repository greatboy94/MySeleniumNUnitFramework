using Allure.NUnit;
using Allure.NUnit.Attributes;
using MySeleniumNUnitFramework.Base;
using MySeleniumNUnitFramework.Models;
using MySeleniumNUnitFramework.Pages;
using MySeleniumNUnitFramework.TestDataReaders;

namespace MySeleniumNUnitFramework.Tests;

[AllureNUnit]
[AllureSuite("Login Functionality")]
[Parallelizable(ParallelScope.Children)]
public class LoginTest : BaseTest
{
    // AutoLogin disabled for testing Login functionality with different test cases
    protected override bool AutoLogin => false;
    
    [Test]
    [TestCaseSource(typeof(LoginTestDataReader), nameof(LoginTestDataReader.GetValidLoginData))]
    public void ShouldLoginSuccessfullyWithValidCredentials(UserModel user)
    {
        SetAllureTitle("Verify Successful Login");
        
        LoginPage loginPage = new LoginPage(GetDriver());
        Assert.That(loginPage.IsPageLoaded, Is.True, "Login page was not loaded");
        loginPage.LoginToDashboard(user.Email, user.Password);
        
        DashboardPage dashboardPage = new DashboardPage(GetDriver());
        Assert.That(dashboardPage.IsPageLoaded, Is.True, "Dashboard page was not loaded");
    }
}