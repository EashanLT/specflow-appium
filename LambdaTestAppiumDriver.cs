using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.iOS;

namespace AppiumLambdaTestSample
{
    public class LambdaTestAppiumDriver
    {
        private IWebDriver? _driver;

        private const string LT_HUB_URL = "https://mobile-hub.lambdatest.com/wd/hub";

        public IWebDriver Init(string platform, string deviceName, string platformVersion)
        {
            return Init(platform, deviceName, platformVersion, appUrl: null);
        }

        public IWebDriver InitApp(string platform, string deviceName, string platformVersion, string appUrl)
        {
            return Init(platform, deviceName, platformVersion, appUrl);
        }

        private IWebDriver Init(string platform, string deviceName, string platformVersion, string? appUrl)
        {
            string username = Environment.GetEnvironmentVariable("LT_USERNAME") ?? "LT_USERNAME";
            string accessKey = Environment.GetEnvironmentVariable("LT_ACCESS_KEY") ?? "LT_ACCESSKEY";

            bool isNativeApp = !string.IsNullOrEmpty(appUrl);

            AppiumOptions caps = new AppiumOptions();
            caps.AddAdditionalCapability("platformName", platform);
            caps.AddAdditionalCapability("deviceName", deviceName);
            caps.AddAdditionalCapability("platformVersion", platformVersion);
            caps.AddAdditionalCapability("isRealMobile", true);
            caps.AddAdditionalCapability("username", username);
            caps.AddAdditionalCapability("accessKey", accessKey);
            caps.AddAdditionalCapability("build", isNativeApp ? "appium-lambdatest-native-app" : "appium-lambdatest-todo-app");
            caps.AddAdditionalCapability("name", $"{(isNativeApp ? "NativeApp" : "TodoApp")}-{platform}-{deviceName}");
            caps.AddAdditionalCapability("visual", true);
            caps.AddAdditionalCapability("network", true);
            caps.AddAdditionalCapability("console", true);

            if (isNativeApp)
            {
                caps.AddAdditionalCapability("app", appUrl!);

                if (platform.Equals("android", StringComparison.OrdinalIgnoreCase))
                {
                    caps.AddAdditionalCapability("autoGrantPermissions", true);
                }
                else if (platform.Equals("ios", StringComparison.OrdinalIgnoreCase))
                {
                    caps.AddAdditionalCapability("autoAcceptAlerts", true);
                }
            }
            else
            {
                if (platform.Equals("android", StringComparison.OrdinalIgnoreCase))
                {
                    caps.AddAdditionalCapability("browserName", "Chrome");
                }
                else if (platform.Equals("ios", StringComparison.OrdinalIgnoreCase))
                {
                    caps.AddAdditionalCapability("browserName", "Safari");
                }
            }

            if (platform.Equals("android", StringComparison.OrdinalIgnoreCase))
            {
                _driver = new AndroidDriver<AndroidElement>(new Uri(LT_HUB_URL), caps, TimeSpan.FromSeconds(300));
            }
            else if (platform.Equals("ios", StringComparison.OrdinalIgnoreCase))
            {
                _driver = new IOSDriver<IOSElement>(new Uri(LT_HUB_URL), caps, TimeSpan.FromSeconds(300));
            }
            else
            {
                throw new ArgumentException($"Unsupported platform: {platform}. Use 'android' or 'ios'.");
            }

            Console.WriteLine($"Driver initialized for {platform} - {deviceName} ({platformVersion})" +
                              (isNativeApp ? $" [App: {appUrl}]" : " [Browser]"));
            return _driver;
        }

        public void Cleanup()
        {
            if (_driver != null)
            {
                Console.WriteLine("Quitting driver...");
                _driver.Quit();
                _driver = null;
            }
        }
    }
}
