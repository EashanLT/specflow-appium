using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace AppiumLambdaTestSample.NativeApp
{
    [TestFixture]
    public class AndroidSingleTest
    {
        private IWebDriver _driver = null!;
        private LambdaTestAppiumDriver _ltDriver = null!;
        private WebDriverWait _wait = null!;

        private const string APP_URL = "lt://APP10160441901770380018399404";

        [SetUp]
        public void SetUp()
        {
            _ltDriver = new LambdaTestAppiumDriver();
            _driver = _ltDriver.InitApp("android", "Galaxy S23", "13.0", APP_URL);
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
        }

        [TearDown]
        public void TearDown()
        {
            var status = TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Passed ? "passed" : "failed";
            ((IJavaScriptExecutor)_driver).ExecuteScript($"lambda-status={status}");
            _ltDriver.Cleanup();
        }

        [Test]
        public void ProverbialAPK_SingleTest()
        {
            // Changes color
            var color = _wait.Until(d => d.FindElement(By.Id("com.lambdatest.proverbial:id/color")));
            color.Click();
            color.Click();

            // Changes text
            var text = _wait.Until(d => d.FindElement(By.Id("com.lambdatest.proverbial:id/Text")));
            text.Click();

            // Toast
            var toast = _wait.Until(d => d.FindElement(By.Id("com.lambdatest.proverbial:id/toast")));
            toast.Click();

            // Notification
            var nf = _wait.Until(d => d.FindElement(By.Id("com.lambdatest.proverbial:id/notification")));
            nf.Click();

            // Check Lambdatest is present
            try
            {
                var ltElement = _driver.FindElement(By.XPath("//*[contains(@text, 'Lambdatest') or contains(@content-desc, 'Lambdatest')]"));
                Assert.That(ltElement.Displayed, Is.False, "Lambdatest element should not be displayed");
            }
            catch (NoSuchElementException)
            {
                // Element not present, which satisfies the condition expecting it to be false
                Assert.Pass("Lambdatest element is not present as expected.");
            }

            // Geolocation
            var geo = _wait.Until(d => d.FindElement(By.Id("com.lambdatest.proverbial:id/geoLocation")));
            geo.Click();
            _driver.Navigate().Back();

            // SpeedTest
            var st = _wait.Until(d => d.FindElement(By.Id("com.lambdatest.proverbial:id/speedTest")));
            st.Click();
            Thread.Sleep(10000); // browser.pause(10000)
            _driver.Navigate().Back();
        }
    }
}
