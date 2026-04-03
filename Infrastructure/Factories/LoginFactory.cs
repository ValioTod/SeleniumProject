using Infrastructure.Models;

namespace Infrastructure.Factories
{
    public static class LoginFactory
    {
        // Returns a valid login DTO using environment variables for credentials
        public static LoginDTO ValidLogin()
        {
            return new LoginDTO
            {
                Email = Environment.GetEnvironmentVariable("DEMO_SHOP_EMAIL") ?? "testuser@mail.com",
                Password = Environment.GetEnvironmentVariable("DEMO_SHOP_PASSWORD") ?? "TestPass123!"
            };
        }

        // Returns a login DTO with a wrong password
        public static LoginDTO InvalidPasswordLogin()
        {
            return new LoginDTO
            {
                Email = Environment.GetEnvironmentVariable("DEMO_SHOP_EMAIL") ?? "testuser@mail.com",
                Password = "WrongPassword999"
            };
        }

        // Returns a login DTO with empty fields
        public static LoginDTO EmptyLogin()
        {
            return new LoginDTO
            {
                Email = "",
                Password = ""
            };
        }
    }
}
