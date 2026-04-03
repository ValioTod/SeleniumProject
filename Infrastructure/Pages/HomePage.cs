using OpenQA.Selenium;

namespace Infrastructure.Pages
{
    // Home page - has the top navigation bar and search box (present on every page)
    public class HomePage : BasePage
    {
        // === XPaths for navigation elements ===
        private readonly By _searchBox = By.XPath("//input[@id='small-searchterms']");
        private readonly By _searchButton = By.XPath("//input[contains(@class,'search-box-button')]");
        private readonly By _cartLink = By.XPath("//a[contains(@class,'ico-cart')]");
        private readonly By _loginLink = By.XPath("//a[contains(@class,'ico-login')]");
        private readonly By _registerLink = By.XPath("//a[contains(@class,'ico-register')]");
        private readonly By _accountLink = By.XPath("//a[contains(@class,'account')]");
        private readonly By _logoutLink = By.XPath("//a[contains(@class,'ico-logout')]");

        private const string BaseUrl = "http://localhost:5000";

        public HomePage(IWebDriver driver) : base(driver) { }

        /// <summary>
        /// Steps: Navigate to the home page and wait for it to load.
        /// Expected: Home page is displayed.
        /// </summary>
        public void GoToHomePage()
        {
            Driver.Navigate().GoToUrl(BaseUrl);
            WaitForPageToLoad();
        }

        /// <summary>
        /// Steps: Click the login link in the top bar.
        /// Expected: Login page is opened.
        /// </summary>
        public void GoToLoginPage()
        {
            WaitForClickable(_loginLink).Click();
            WaitForPageToLoad();
        }

        /// <summary>
        /// Steps: Click the register link in the top bar.
        /// Expected: Register page is opened.
        /// </summary>
        public void GoToRegisterPage()
        {
            WaitForClickable(_registerLink).Click();
            WaitForPageToLoad();
        }

        /// <summary>
        /// Steps: Click the cart link in the top bar.
        /// Expected: Shopping cart page is opened.
        /// </summary>
        public void GoToCart()
        {
            WaitForClickable(_cartLink).Click();
            WaitForPageToLoad();
        }

        /// <summary>
        /// Steps: Type a search term and click the search button.
        /// Expected: Search results page is displayed.
        /// </summary>
        public void SearchFor(string term)
        {
            var searchBox = WaitForElement(_searchBox);
            searchBox.Clear();
            searchBox.SendKeys(term);
            WaitForClickable(_searchButton).Click();
            WaitForPageToLoad();
        }

        // Checks if the user is currently logged in (account link is visible)
        public bool IsLoggedIn()
        {
            return ElementExists(_accountLink);
        }

        // Gets the logged-in user's email from the account link
        public string GetLoggedInEmail()
        {
            return WaitForElement(_accountLink).Text;
        }

        // Logs out the current user
        public void Logout()
        {
            if (ElementExists(_logoutLink))
            {
                WaitForClickable(_logoutLink).Click();
                WaitForPageToLoad();
            }
        }
    }
}
