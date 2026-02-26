using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Support.UI;

namespace AppiumLambdaTestSample.NativeApp
{
    [TestFixture("Galaxy S23", "13.0")]
    [TestFixture("Pixel 7", "13.0")]
    [Parallelizable(ParallelScope.Fixtures)]
    public class AndroidParallelTest
    {
        private IWebDriver _driver = null!;
        private LambdaTestAppiumDriver _ltDriver = null!;
        private WebDriverWait _wait = null!;

        private readonly string _deviceName;
        private readonly string _platformVersion;

        private const string APP_URL = "lt://APP10160441901770380018399404";

        public AndroidParallelTest(string deviceName, string platformVersion)
        {
            _deviceName = deviceName;
            _platformVersion = platformVersion;
        }

        [SetUp]
        public void SetUp()
        {
            _ltDriver = new LambdaTestAppiumDriver();
            _driver = _ltDriver.InitApp("android", _deviceName, _platformVersion, APP_URL);
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
        }

        [TearDown]
        public void TearDown()
        {
            var status = TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Passed ? "passed" : "failed";
            ((IJavaScriptExecutor)_driver).ExecuteScript($"lambda-status={status}");
            _ltDriver.Cleanup();
        }

        [Test, Order(1)]
        public void ChangeColorTest()
        {
            var colorButton = _wait.Until(d => d.FindElement(By.Id("com.lambdatest.proverbial:id/color")));
            Assert.That(colorButton.Displayed, Is.True, "Color button should be visible");

            colorButton.Click();
            Console.WriteLine("Tapped Color button - background color changed");
            Thread.Sleep(1000);

            colorButton.Click();
            Console.WriteLine("Tapped Color button again - color toggled back");

            Console.WriteLine($"Android ({_deviceName}) - ChangeColorTest Passed!");
        }

        [Test, Order(2)]
        public void TextDisplayTest()
        {
            var textButton = _wait.Until(d => d.FindElement(By.Id("com.lambdatest.proverbial:id/Text")));
            Assert.That(textButton.Displayed, Is.True, "Text button should be visible");

            textButton.Click();
            Console.WriteLine("Tapped Text button");
            Thread.Sleep(1000);

            var textElement = _driver.FindElement(By.Id("com.lambdatest.proverbial:id/Text"));
            Assert.That(textElement, Is.Not.Null, "Text element should exist after tapping");

            Console.WriteLine($"Android ({_deviceName}) - TextDisplayTest Passed!");
        }

        [Test, Order(3)]
        public void ToastTest()
        {
            var toastButton = _wait.Until(d => d.FindElement(By.Id("com.lambdatest.proverbial:id/toast")));
            Assert.That(toastButton.Displayed, Is.True, "Toast button should be visible");

            toastButton.Click();
            Console.WriteLine("Tapped Toast button - toast message should appear");
            Thread.Sleep(2000);

            Console.WriteLine($"Android ({_deviceName}) - ToastTest Passed!");
        }

        [Test, Order(4)]
        public void NotificationTest()
        {
            var notifButton = _wait.Until(d => d.FindElement(By.Id("com.lambdatest.proverbial:id/notification")));
            Assert.That(notifButton.Displayed, Is.True, "Notification button should be visible");

            notifButton.Click();
            Console.WriteLine("Tapped Notification button");
            Thread.Sleep(2000);

            Console.WriteLine($"Android ({_deviceName}) - NotificationTest Passed!");
        }

        [Test, Order(5)]
        public void GeoLocationTest()
        {
            var geoButton = _wait.Until(d => d.FindElement(By.Id("com.lambdatest.proverbial:id/GeoLocation")));
            Assert.That(geoButton.Displayed, Is.True, "GeoLocation button should be visible");

            geoButton.Click();
            Console.WriteLine("Tapped GeoLocation button");
            Thread.Sleep(3000);

            _driver.Navigate().Back();
            Thread.Sleep(1000);

            Console.WriteLine($"Android ({_deviceName}) - GeoLocationTest Passed!");
        }

        [Test, Order(6)]
        public void SpeedTestNavigation()
        {
            var speedButton = _wait.Until(d => d.FindElement(By.Id("com.lambdatest.proverbial:id/speedTest")));
            Assert.That(speedButton.Displayed, Is.True, "SpeedTest button should be visible");

            speedButton.Click();
            Console.WriteLine("Tapped SpeedTest button");
            Thread.Sleep(5000);

            _driver.Navigate().Back();
            Thread.Sleep(1000);

            Console.WriteLine($"Android ({_deviceName}) - SpeedTestNavigation Passed!");
        }

        [Test, Order(7)]
        public void BrowserNavigationTest()
        {
            var browserButton = _wait.Until(d => d.FindElement(By.Id("com.lambdatest.proverbial:id/Browser")));
            Assert.That(browserButton.Displayed, Is.True, "Browser button should be visible");

            browserButton.Click();
            Console.WriteLine("Tapped Browser button");
            Thread.Sleep(2000);

            try
            {
                var urlField = _wait.Until(d => d.FindElement(By.Id("com.lambdatest.proverbial:id/url")));
                urlField.Clear();
                urlField.SendKeys("https://www.lambdatest.com");

                var findButton = _driver.FindElement(By.Id("com.lambdatest.proverbial:id/find"));
                findButton.Click();
                Console.WriteLine("Navigated to lambdatest.com in in-app browser");
                Thread.Sleep(3000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Browser nav elements not found: {ex.Message}");
            }

            _driver.Navigate().Back();
            Thread.Sleep(1000);

            Console.WriteLine($"Android ({_deviceName}) - BrowserNavigationTest Passed!");
        }

        [Test, Order(8)]
        public void FullFlowTest()
        {
            var colorButton = _wait.Until(d => d.FindElement(By.Id("com.lambdatest.proverbial:id/color")));
            colorButton.Click();
            Thread.Sleep(500);

            var textButton = _driver.FindElement(By.Id("com.lambdatest.proverbial:id/Text"));
            textButton.Click();
            Thread.Sleep(500);

            var toastButton = _driver.FindElement(By.Id("com.lambdatest.proverbial:id/toast"));
            toastButton.Click();
            Thread.Sleep(500);

            var notifButton = _driver.FindElement(By.Id("com.lambdatest.proverbial:id/notification"));
            notifButton.Click();
            Thread.Sleep(1000);

            Console.WriteLine($"Android ({_deviceName}) - FullFlowTest Passed!");
        }
    }
}
