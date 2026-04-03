using Infrastructure.Models;
using OpenQA.Selenium;

namespace Infrastructure.Pages
{
    // Page Object Model for the Registration page
    public class RegisterPage : BasePage
    {
        // === XPaths for registration form elements (8+ XPaths) ===
        private readonly By _maleGender = By.XPath("//input[@id='gender-male']");
        private readonly By _femaleGender = By.XPath("//input[@id='gender-female']");
        private readonly By _firstNameField = By.XPath("//input[@id='FirstName']");
        private readonly By _lastNameField = By.XPath("//input[@id='LastName']");
        private readonly By _emailField = By.XPath("//input[@id='Email']");
        private readonly By _passwordField = By.XPath("//input[@id='Password']");
        private readonly By _confirmPasswordField = By.XPath("//input[@id='ConfirmPassword']");
        private readonly By _registerButton = By.XPath("//input[@id='register-button']");
        private readonly By _resultMessage = By.XPath("//div[@class='result']");
        private readonly By _validationErrors = By.XPath("//div[contains(@class,'validation-summary-errors')]//li");
        private readonly By _pageTitle = By.XPath("//div[@class='page-title']/h1");

        public RegisterPage(IWebDriver driver) : base(driver) { }

        /// <summary>
        /// Steps: Fill in all registration fields and click register.
        /// Expected: Registration form is submitted with the provided data.
        /// </summary>
        public void RegisterWith(RegistrationDTO regData)
        {
            // Pick gender
            if (regData.Gender == "Male")
                WaitForClickable(_maleGender).Click();
            else
                WaitForClickable(_femaleGender).Click();

            // Fill in all text fields
            var firstName = WaitForElement(_firstNameField);
            firstName.Clear();
            firstName.SendKeys(regData.FirstName);

            var lastName = WaitForElement(_lastNameField);
            lastName.Clear();
            lastName.SendKeys(regData.LastName);

            var email = WaitForElement(_emailField);
            email.Clear();
            email.SendKeys(regData.Email);

            var password = WaitForElement(_passwordField);
            password.Clear();
            password.SendKeys(regData.Password);

            var confirmPassword = WaitForElement(_confirmPasswordField);
            confirmPassword.Clear();
            confirmPassword.SendKeys(regData.ConfirmPassword);

            // Click the register button
            ScrollToElement(WaitForElement(_registerButton));
            WaitForClickable(_registerButton).Click();
            WaitForPageToLoad();
        }

        // Gets the success message after registration
        public string GetResultMessage()
        {
            return WaitForElement(_resultMessage).Text;
        }

        // Checks if the result message is shown
        public bool IsResultDisplayed()
        {
            return ElementExists(_resultMessage);
        }

        // Gets all validation error messages
        public List<string> GetValidationErrors()
        {
            var errors = Driver.FindElements(_validationErrors);
            return errors.Select(e => e.Text).ToList();
        }

        // Checks if there are validation errors
        public bool HasValidationErrors()
        {
            return Driver.FindElements(_validationErrors).Count > 0;
        }

        // Gets the page title
        public string GetPageTitle()
        {
            return WaitForElement(_pageTitle).Text;
        }
    }
}
