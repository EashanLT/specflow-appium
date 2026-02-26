using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppiumLambdaTestSample
{
    /// <summary>
    /// Single (non-parallel) test execution for debugging or focused testing.
    /// Runs only on one Android device.
    /// </summary>
    [TestFixture]
    public class TodoAppSingleTests
    {
        private IWebDriver _driver = null!;
        private LambdaTestAppiumDriver _ltDriver = null!;

        private const string TestUrl = "https://lambdatest.github.io/sample-todo-app/";
        private const string ItemName = "MI";

        [SetUp]
        public void SetUp()
        {
            _ltDriver = new LambdaTestAppiumDriver();
            _driver = _ltDriver.Init("android", "Galaxy S23", "13.0");
        }

        [TearDown]
        public void TearDown()
        {
            _ltDriver.Cleanup();
        }

        [Test]
        public void AddItemsToTheToDoApp_Single()
        {
            // Navigate to the LambdaTest Sample ToDo App
            _driver.Navigate().GoToUrl(TestUrl);

            // Wait for page to load
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElement(By.Name("li1")).Displayed);

            // Select the first item
            _driver.FindElement(By.Name("li1")).Click();

            // Select the second item
            _driver.FindElement(By.Name("li2")).Click();

            // Enter a new item name
            IWebElement textField = _driver.FindElement(By.Id("sampletodotext"));
            textField.SendKeys(ItemName);

            // Click the Add button
            _driver.FindElement(By.Id("addbutton")).Click();

            // Wait for item to appear
            Thread.Sleep(2000);

            // Verify the new item was added
            IWebElement addedItem = _driver.FindElement(By.XPath("//span[contains(text(),'" + ItemName + "')]"));
            Assert.That(addedItem.Text.Contains(ItemName), Is.True,
                $"Expected '{ItemName}' to be in the todo list");

            Console.WriteLine("Single Test - Passed!");
        }
    }
}
