using System.Xml.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.iOS;

namespace R4QMobileAutomation.Pages
{
    public class LoginPage
    {
        private readonly IOSDriver driver;

        public LoginPage(IOSDriver driver)
        {
            this.driver = driver;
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
    }
    }
