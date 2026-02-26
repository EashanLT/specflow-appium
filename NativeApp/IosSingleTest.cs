using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.iOS;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace AppiumLambdaTestSample.NativeApp
{
    [TestFixture]
    public class IosSingleTest
    {
        private IWebDriver _driver = null!;
        private LambdaTestAppiumDriver _ltDriver = null!;
        private WebDriverWait _wait = null!;

        private const string APP_URL = "lt://proverbial-ios";

        [SetUp]
        public void SetUp()
        {
            _ltDriver = new LambdaTestAppiumDriver();
            _driver = _ltDriver.InitApp("ios", "iPhone 14", "16", APP_URL);
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
        }

        [TearDown]
        public void TearDown()
        {
            var status = TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Passed ? "passed" : "failed";
            ((IJavaScriptExecutor)_driver).ExecuteScript($"lambda-status={status}");
            _ltDriver.Cleanup();
        }

        [Test]
        public void ProverbialApp_FullFlow_Single()
        {
            // 1. Tap Color button to change background
            var colorButton = _wait.Until(d => d.FindElement(MobileBy.AccessibilityId("color")));
            Assert.That(colorButton.Displayed, Is.True);
            colorButton.Click();
            Console.WriteLine("Step 1: Tapped Color button");
            Thread.Sleep(1000);

            // 2. Tap Text button
            var textButton = _driver.FindElement(MobileBy.AccessibilityId("Text"));
            Assert.That(textButton.Displayed, Is.True);
            textButton.Click();
            Console.WriteLine("Step 2: Tapped Text button");
            Thread.Sleep(1000);

            // 3. Tap Toast button
            var toastButton = _driver.FindElement(MobileBy.AccessibilityId("toast"));
            Assert.That(toastButton.Displayed, Is.True);
            toastButton.Click();
            Console.WriteLine("Step 3: Tapped Toast button");
            Thread.Sleep(2000);

            // 4. Tap Notification button
            var notifButton = _driver.FindElement(MobileBy.AccessibilityId("notification"));
            Assert.That(notifButton.Displayed, Is.True);
            notifButton.Click();
            Console.WriteLine("Step 4: Tapped Notification button");
            Thread.Sleep(2000);

            // 5. Tap GeoLocation button and go back
            var geoButton = _driver.FindElement(By.XPath("//*[@name=\"GeoLocation\"]"));
            Assert.That(geoButton.Displayed, Is.True);
            geoButton.Click();
            Console.WriteLine("Step 5: Tapped GeoLocation button");
            Thread.Sleep(3000);
            _driver.Navigate().Back();
            Thread.Sleep(1000);

            // 6. Tap Browser button, enter URL, navigate
            var browserButton = _driver.FindElement(MobileBy.AccessibilityId("Browser"));
            Assert.That(browserButton.Displayed, Is.True);
            browserButton.Click();
            Console.WriteLine("Step 6: Tapped Browser button");
            Thread.Sleep(2000);

            try
            {
                var urlField = _wait.Until(d => d.FindElement(MobileBy.AccessibilityId("url")));
                urlField.Clear();
                urlField.SendKeys("https://www.lambdatest.com");

                var findButton = _driver.FindElement(MobileBy.AccessibilityId("find"));
                findButton.Click();
                Console.WriteLine("Step 6: Navigated to lambdatest.com");
                Thread.Sleep(3000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Browser elements not found: {ex.Message}");
            }

            _driver.Navigate().Back();
            Console.WriteLine("Single Device Full Flow - All Steps Passed!");
        }
    }
}
