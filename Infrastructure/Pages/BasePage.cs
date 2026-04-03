using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace Infrastructure.Pages
{
    // Base class for all pages - handles common stuff like waits and JS execution
    public abstract class BasePage
    {
        protected IWebDriver Driver;
        protected WebDriverWait Wait;
        protected IJavaScriptExecutor JsExecutor;

        protected BasePage(IWebDriver driver)
        {
            Driver = driver;
            Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            JsExecutor = (IJavaScriptExecutor)driver;
        }

        // Waits until the page is fully loaded and all AJAX requests are done (uses JS)
        public void WaitForPageToLoad()
        {
            Wait.Until(d =>
                JsExecutor.ExecuteScript("return document.readyState").ToString() == "complete");

            // Wait for jQuery AJAX calls to finish (if jQuery is on the page)
            Wait.Until(d =>
            {
                var result = JsExecutor.ExecuteScript(
                    "return (typeof jQuery === 'undefined') || jQuery.active === 0");
                return (bool)result;
            });

            // Slow down so you can see what the test is doing
            System.Threading.Thread.Sleep(1000);
        }

        // Waits for an element to be visible on the page
        protected IWebElement WaitForElement(By locator)
        {
            return Wait.Until(ExpectedConditions.ElementIsVisible(locator));
        }

        // Waits for an element to be clickable
        protected IWebElement WaitForClickable(By locator)
        {
            return Wait.Until(ExpectedConditions.ElementToBeClickable(locator));
        }

        // Scrolls to an element using JavaScript
        protected void ScrollToElement(IWebElement element)
        {
            JsExecutor.ExecuteScript("arguments[0].scrollIntoView({behavior: 'smooth', block: 'center'});", element);
        }

        // Checks if an element exists on the page
        protected bool ElementExists(By locator)
        {
            try
            {
                Driver.FindElement(locator);
                return true;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }
    }
}
