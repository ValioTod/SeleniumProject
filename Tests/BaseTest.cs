using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Infrastructure.Pages;

namespace Tests
{
    // Base class for all test classes - sets up and tears down the browser
    public class BaseTest
    {
        protected IWebDriver Driver;
        protected HomePage HomePage;

        [SetUp]
        public void SetUp()
        {
            // Set up Chrome options
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");

            // Create a new Chrome browser instance
            Driver = new ChromeDriver(options);
            Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);

            // Create the home page object (available in all tests)
            HomePage = new HomePage(Driver);

            // Navigate to the demo shop
            HomePage.GoToHomePage();
        }

        [TearDown]
        public void TearDown()
        {
            // Close the browser after each test
            if (Driver != null)
            {
                Driver.Quit();
                Driver.Dispose();
            }
        }
    }
}
