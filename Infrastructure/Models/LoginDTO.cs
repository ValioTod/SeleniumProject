namespace Infrastructure.Models
{
    public class LoginDTO
    {
        public string Email { get; set; }
        public string Password { get; set; }

        public override bool Equals(object obj)
        {
            if (obj is not LoginDTO other) return false;
            return Email == other.Email && Password == other.Password;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Email, Password);
        }
    }
}
