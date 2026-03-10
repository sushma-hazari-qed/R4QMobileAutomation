using NUnit.Framework;
using R4QMobileAutomation.Drivers;
using R4QMobileAutomation.Pages;
using OpenQA.Selenium.Appium.iOS;
using System.Threading;

namespace R4QMobileAutomation.Tests
{
    public class LaunchTest
    {
        private IOSDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.CreateDriver();
        }

        [Test]
        public void AppLaunchesSuccessfully()
        {
            //Thread.Sleep(18000); // allow app to load

            var loginPage = new LoginPage(driver);

            Thread.Sleep(5000); // wait for the login page to be fully interactive

            loginPage.ClickContinue();
            Thread.Sleep(3000);

            loginPage.EnterUsername("R4QTest4");
            Thread.Sleep(2000);

            loginPage.EnterPassword("WordDestiny002!");
            Thread.Sleep(2000);

            loginPage.ClickCheckbox();
            Thread.Sleep(2000);

            loginPage.ClickSignIn();
            Thread.Sleep(4000);

            // Assert.Pass("Clicked Continue.");
            
            //New: PIN PAGE
            var pinPage = new PinPage(driver);
            pinPage.EnterAndConfirmPin("0000");
            Thread.Sleep(550000);
        }

        [TearDown]
        public void TearDown()
        {
            driver?.Quit();
            driver?.Dispose();
        }
    }
}
