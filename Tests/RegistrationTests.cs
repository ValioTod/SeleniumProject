using NUnit.Framework;
using Infrastructure.Factories;
using Infrastructure.Pages;

namespace Tests
{
    [TestFixture]
    public class RegistrationTests : BaseTest
    {
        private RegisterPage _registerPage;

        [SetUp]
        public void RegistrationTestSetUp()
        {
            _registerPage = new RegisterPage(Driver);
            HomePage.GoToRegisterPage();
        }

        /// <summary>
        /// Steps:
        /// 1. Navigate to register page
        /// 2. Fill in all fields with valid data (unique email)
        /// 3. Click the register button
        /// Expected Results:
        /// - Registration is successful
        /// - "Your registration completed" message is displayed
        /// </summary>
        [Test, Order(1)]
        public void Register_WithValidData_ShouldSucceed()
        {
            // Arrange - get valid registration data from factory
            var regData = RegistrationFactory.ValidRegistration();

            // Act
            _registerPage.RegisterWith(regData);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(_registerPage.IsResultDisplayed(), Is.True,
                    "Result message should be displayed after successful registration");
                Assert.That(_registerPage.GetResultMessage(), Does.Contain("Your registration completed"),
                    "Success message should confirm registration completed");
            });
        }

        /// <summary>
        /// Steps:
        /// 1. Navigate to register page
        /// 2. Enter valid data but with mismatched passwords
        /// 3. Click the register button
        /// Expected Results:
        /// - Registration fails
        /// - Validation error about password mismatch is shown
        /// </summary>
        [Test, Order(2)]
        public void Register_WithMismatchedPasswords_ShouldFail()
        {
            // Arrange
            var regData = RegistrationFactory.MismatchedPasswordRegistration();

            // Act
            _registerPage.RegisterWith(regData);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(_registerPage.HasValidationErrors(), Is.True,
                    "Validation errors should be shown for mismatched passwords");
                Assert.That(_registerPage.GetValidationErrors().Any(e => e.Contains("password")),
                    Is.True, "There should be a password-related error");
            });
        }

    }
}
