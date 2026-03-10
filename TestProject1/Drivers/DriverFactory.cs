using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.iOS;

namespace R4QMobileAutomation.Drivers
{
    public class DriverFactory
    {
        public static IOSDriver CreateDriver()
        {
            IOSDriver driver;

            var options = new AppiumOptions();

            // ⭐ Appium 2.x requires using the App property
            options.App = "bs://6030456e77566aaafc96312465870a54ef0b6f1c";

            // ⭐ BrowserStack capabilities go inside bstack:options
            var bstackOptions = new Dictionary<string, object>
            {
                { "userName", "sushmahazari_lED87N" },
                { "accessKey", "vsbV7byBouRiqss4WpFB" },

                // Device details
                { "deviceName", "iPad Air 5" },
                { "osVersion", "26" },   // Correct iOS version for iPad Air 5

                // Project details
                { "projectName", "R4Q_MobileAutomation" },
                { "buildName", "SmokeTest" },
                { "sessionName", "SmokeTest" },

                { "realMobile", true }
            };

            // ⭐ Add BrowserStack options
            options.AddAdditionalAppiumOption("bstack:options", bstackOptions);

            // ⭐ BrowserStack hub URL
            var hubUrl = "https://hub.browserstack.com/wd/hub";

            // ⭐ Create the driver
            driver = new IOSDriver(new Uri(hubUrl), options);

            return driver;
        }
    }
}
