using System.Globalization;

namespace UserAuthentication.Entity
{
    public class User
    {
        public Guid Id {  get; set; }
        public string UserId {  get; set; }
        public string? UserName { get; set; }
        public string? PasswordHash {  get; set; }
        public string? PhoneNumber { get; set; }

    }
}
