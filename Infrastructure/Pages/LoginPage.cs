using Infrastructure.Models;
using OpenQA.Selenium;

namespace Infrastructure.Pages
{
    // Page Object Model for the Login page
    public class LoginPage : BasePage
    {
        // === XPaths for login form elements (6+ XPaths) ===
        private readonly By _emailField = By.XPath("//input[@id='Email']");
        private readonly By _passwordField = By.XPath("//input[@id='Password']");
        private readonly By _rememberMeCheckbox = By.XPath("//input[@id='RememberMe']");
        private readonly By _loginButton = By.XPath("//input[contains(@class,'login-button')]");
        private readonly By _errorMessage = By.XPath("//div[contains(@class,'validation-summary-errors')]");
        private readonly By _loginPageTitle = By.XPath("//div[@class='page-title']/h1");
        private readonly By _forgotPasswordLink = By.XPath("//a[contains(@href,'passwordrecovery')]");

        public LoginPage(IWebDriver driver) : base(driver) { }

        /// <summary>
        /// Steps: Enter email, enter password, and click the login button.
        /// Expected: User attempts to log in with the provided credentials.
        /// </summary>
        public void LoginWith(LoginDTO loginData)
        {
            var emailField = WaitForElement(_emailField);
            emailField.Clear();
            emailField.SendKeys(loginData.Email);

            var passwordField = WaitForElement(_passwordField);
            passwordField.Clear();
            passwordField.SendKeys(loginData.Password);

            WaitForClickable(_loginButton).Click();
            WaitForPageToLoad();
        }

        // Gets the error message shown on failed login
        public string GetErrorMessage()
        {
            return WaitForElement(_errorMessage).Text;
        }

        // Checks if an error message is displayed
        public bool IsErrorDisplayed()
        {
            return ElementExists(_errorMessage);
        }

        // Gets the page title text
        public string GetPageTitle()
        {
            return WaitForElement(_loginPageTitle).Text;
        }

        // Checks if the Remember Me checkbox is present
        public bool IsRememberMeVisible()
        {
            return ElementExists(_rememberMeCheckbox);
        }

        // Checks if the Forgot Password link is present
        public bool IsForgotPasswordVisible()
        {
            return ElementExists(_forgotPasswordLink);
        }
    }
}
