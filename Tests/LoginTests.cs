using NUnit.Framework;
using Infrastructure.Factories;
using Infrastructure.Pages;

namespace Tests
{
    [TestFixture]
    public class LoginTests : BaseTest
    {
        private LoginPage _loginPage;

        [SetUp]
        public void LoginTestSetUp()
        {
            _loginPage = new LoginPage(Driver);
            HomePage.GoToLoginPage();
        }

        /// <summary>
        /// Steps:
        /// 1. Navigate to the login page
        /// 2. Enter valid email from environment variable
        /// 3. Enter valid password from environment variable
        /// 4. Click the login button
        /// Expected Results:
        /// - User is logged in successfully
        /// - Account link shows the user's email
        /// </summary>
        [Test, Order(1)]
        public void Login_WithValidCredentials_ShouldSucceed()
        {
            // Arrange - get valid login data from factory
            var loginData = LoginFactory.ValidLogin();

            // Act - perform login
            _loginPage.LoginWith(loginData);

            // Assert - user should be logged in
            Assert.Multiple(() =>
            {
                Assert.That(HomePage.IsLoggedIn(), Is.True, "User should be logged in after valid login");
                Assert.That(HomePage.GetLoggedInEmail(), Is.EqualTo(loginData.Email),
                    "Logged in email should match the one used for login");
            });

            // Clean up - log out
            HomePage.Logout();
        }

        /// <summary>
        /// Steps:
        /// 1. Navigate to the login page
        /// 2. Enter valid email
        /// 3. Enter an incorrect password
        /// 4. Click the login button
        /// Expected Results:
        /// - User is NOT logged in
        /// - An error message is displayed
        /// </summary>
        [Test, Order(2)]
        public void Login_WithInvalidPassword_ShouldFail()
        {
            // Arrange - get login data with wrong password from factory
            var loginData = LoginFactory.InvalidPasswordLogin();

            // Act
            _loginPage.LoginWith(loginData);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(_loginPage.IsErrorDisplayed(), Is.True, "Error message should be visible");
                Assert.That(_loginPage.GetErrorMessage(), Does.Contain("unsuccessful"),
                    "Error message should say the login was unsuccessful");
            });
        }


    }
}
