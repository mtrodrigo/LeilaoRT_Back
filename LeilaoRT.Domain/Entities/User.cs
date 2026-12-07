using LeilaoRT.Domain.Enums;

namespace LeilaoRT.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public UserRole Role { get; private set; }
        public bool MustChangePassword { get; private set; }
        
        private User() { }

        public User(string name, string email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required.", nameof(name));

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.", nameof(email));

            Name = name;
            Email = email;
            Role = UserRole.User;
            MustChangePassword = false;
        }

        public void SetPasswordHash(string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Password hash is required.", nameof(passwordHash));

            PasswordHash = passwordHash;
        }

        public void ChangeRole(UserRole role)
        {
            Role = role;
        }

        public void RequirePasswordChange()
        {
            MustChangePassword = true;
        }

        public void CompletePasswordChange()
        {
            MustChangePassword = false;
        }
    }
}
