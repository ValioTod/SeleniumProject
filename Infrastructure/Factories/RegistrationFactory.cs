using Infrastructure.Models;

namespace Infrastructure.Factories
{
    public static class RegistrationFactory
    {
        // Returns a valid registration DTO with a unique email
        public static RegistrationDTO ValidRegistration()
        {
            string uniqueEmail = $"testuser_{DateTime.Now.Ticks}@mail.com";

            return new RegistrationDTO
            {
                FirstName = "Test",
                LastName = "User",
                Email = uniqueEmail,
                Password = "TestPass123!",
                ConfirmPassword = "TestPass123!",
                Gender = "Male"
            };
        }

        // Returns a DTO where passwords don't match
        public static RegistrationDTO MismatchedPasswordRegistration()
        {
            string uniqueEmail = $"testuser_{DateTime.Now.Ticks}@mail.com";

            return new RegistrationDTO
            {
                FirstName = "Test",
                LastName = "User",
                Email = uniqueEmail,
                Password = "TestPass123!",
                ConfirmPassword = "DifferentPass456!",
                Gender = "Female"
            };
        }

        // Returns a DTO with an already registered email
        public static RegistrationDTO AlreadyRegisteredEmail()
        {
            return new RegistrationDTO
            {
                FirstName = "Test",
                LastName = "User",
                Email = Environment.GetEnvironmentVariable("DEMO_SHOP_EMAIL") ?? "testuser@mail.com",
                Password = "TestPass123!",
                ConfirmPassword = "TestPass123!",
                Gender = "Male"
            };
        }

        // Returns a DTO with missing required fields
        public static RegistrationDTO EmptyFieldsRegistration()
        {
            return new RegistrationDTO
            {
                FirstName = "",
                LastName = "",
                Email = "",
                Password = "",
                ConfirmPassword = "",
                Gender = "Male"
            };
        }
    }
}
