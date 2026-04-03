namespace Infrastructure.Models
{
    public class RegistrationDTO
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string Gender { get; set; } // "Male" or "Female"

        public override bool Equals(object obj)
        {
            if (obj is not RegistrationDTO other) return false;
            return FirstName == other.FirstName
                && LastName == other.LastName
                && Email == other.Email
                && Gender == other.Gender;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(FirstName, LastName, Email, Gender);
        }
    }
}
