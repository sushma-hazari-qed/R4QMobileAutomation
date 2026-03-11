using System.Xml.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.iOS;
using OpenQA.Selenium.Support.UI;

namespace R4QMobileAutomation.Pages
{
    public class LoginPage
    {
        private readonly IOSDriver driver;
        private readonly WebDriverWait wait;

        public LoginPage(IOSDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(130));
        }

        private By ContinueButtonLocator =
            MobileBy.IosClassChain("**/XCUIElementTypeButton[`name == \"Continue\"`]");

        private By UserNameFieldLocator =
            MobileBy.AccessibilityId("Enter your QED identity username");

        private By PasswordFieldLocator =
            MobileBy.AccessibilityId("Enter your QED identity password");

        private By checkbox =
            MobileBy.IosClassChain("**/XCUIElementTypeSwitch[`name == \"I accept the conditions of use\"`]");

        private By SignInButtonLocator =
            MobileBy.IosClassChain("**/XCUIElementTypeButton[`name == \"Sign in\"`]");

         private By Visitpage =
          MobileBy.AccessibilityId("Visits");

        public void ClickContinue()
        {
            driver.FindElement(ContinueButtonLocator).Click();
        }
        public void EnterUsername(string username)
        {
            driver.FindElement(UserNameFieldLocator).SendKeys(username);
        }
        public void EnterPassword(string password)
        {
            driver.FindElement(PasswordFieldLocator).SendKeys(password);
        }
        public void ClickCheckbox()
        {
            driver.FindElement(checkbox).Click();
        }
        public void ClickSignIn()
        {
            driver.FindElement(SignInButtonLocator).Click();
        }

        public void VisitPage()
        {
           var visitpage = wait.Until(drv => drv.FindElement(Visitpage));
            Assert.IsTrue(visitpage.Displayed, "Visit page is not displayed.");
        }

        public void setuppage()
        {
            var setup= wait.Until(drv=> drv.FindElement(MobileBy.IosClassChain("**/XCUIElementTypeStaticText[`name == \"One moment while we set a few things up for you.\"`]")));
        }
    }

}

