using System.Globalization;

namespace UserAuthentication.Models
{
    public class RegisterViewModel
    {
        public string UserId { get; set; }
        public Guid Id { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }    
        public string? PhoneNumber { get; set; }

    }
}
