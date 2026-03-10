using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.iOS;

namespace R4QMobileAutomation.Pages
{
    public class PinPage
    {
        private readonly IOSDriver driver;

        public PinPage(IOSDriver driver)
        {
            this.driver = driver;
        }

        // Locators
        private By ZeroButtonLocator =
            MobileBy.IosClassChain("**/XCUIElementTypeStaticText[`name == \"0\"`]");

        private By TickButtonLocator =
            MobileBy.IosClassChain("**/XCUIElementTypeButton[`name == \"\"`]");

        // Actions
        public void EnterPin(string pin)
        {
            foreach (char digit in pin)
            {
                if (digit == '0')
                {
                    driver.FindElement(ZeroButtonLocator).Click();
                }
                // If later you add 1–9, you can extend this logic
                System.Threading.Thread.Sleep(200);
            }
        }

        public void ClickTick()
        {
            driver.FindElement(TickButtonLocator).Click();
        }

        public void EnterAndConfirmPin(string pin)
        {
            EnterPin(pin);
            ClickTick();

            System.Threading.Thread.Sleep(800);

            EnterPin(pin);
            ClickTick();
        }
    }
}
