using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppiumLambdaTestSample
{
    /// <summary>
    /// Appium tests for the LambdaTest Sample Todo App.
    /// Equivalent to the SpecFlow Selenium tests, now running on mobile devices via LambdaTest.
    /// </summary>
    [TestFixture("android", "Galaxy S23", "13.0")]
    [TestFixture("android", "Pixel 7", "13.0")]
    [TestFixture("ios", "iPhone 14", "16")]
    [TestFixture("ios", "iPhone 13", "15")]
    [Parallelizable(ParallelScope.Fixtures)]
    public class TodoAppTests
    {
        private IWebDriver _driver = null!;
        private LambdaTestAppiumDriver _ltDriver = null!;

        private readonly string _platform;
        private readonly string _deviceName;
        private readonly string _platformVersion;

        private const string TestUrl = "https://lambdatest.github.io/sample-todo-app/";
        private const string ItemName = "MI";

        public TodoAppTests(string platform, string deviceName, string platformVersion)
        {
            _platform = platform;
            _deviceName = deviceName;
            _platformVersion = platformVersion;
        }

        [SetUp]
        public void SetUp()
        {
            _ltDriver = new LambdaTestAppiumDriver();
            _driver = _ltDriver.Init(_platform, _deviceName, _platformVersion);
        }

        [TearDown]
        public void TearDown()
        {
            _ltDriver.Cleanup();
        }

        [Test]
        public void AddItemsToTheToDoApp()
        {
            // Navigate to the LambdaTest Sample ToDo App
            _driver.Navigate().GoToUrl(TestUrl);

            // Wait for page to load
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElement(By.Name("li1")).Displayed);

            // Select the first item
            _driver.FindElement(By.Name("li1")).Click();
            Console.WriteLine("Clicked first item");

            // Select the second item
            IWebElement secondCheckBox = _driver.FindElement(By.Name("li2"));
            secondCheckBox.Click();
            Console.WriteLine("Clicked second item");

            // Enter a new item name in the text box
            IWebElement textField = _driver.FindElement(By.Id("sampletodotext"));
            textField.SendKeys(ItemName);
            Console.WriteLine($"Entered item name: {ItemName}");

            // Click the Add/Submit button
            IWebElement addButton = _driver.FindElement(By.Id("addbutton"));
            addButton.Click();
            Console.WriteLine("Clicked Add button");

            // Wait briefly for the item to be added
            Thread.Sleep(2000);

            // Verify the new item was added to the list
            IWebElement addedItem = _driver.FindElement(By.XPath("//span[contains(text(),'" + ItemName + "')]"));
            string getText = addedItem.Text;

            Assert.That(getText.Contains(ItemName), Is.True,
                $"Expected '{ItemName}' to be present in the todo list but got '{getText}'");

            Console.WriteLine($"{_platform} ({_deviceName}) - Test Passed!");
        }
    }
}
