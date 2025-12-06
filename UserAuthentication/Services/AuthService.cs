using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UserAuthentication.Entity;
using UserAuthentication.Models;
using UserAuthentication.Repository;
using UserAuthentication.Services.Interfaces;

namespace UserAuthentication.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _config;

        public AuthService(IUserRepository userRepository, IConfiguration config)
        {
            _userRepository = userRepository;
            _passwordHasher = new PasswordHasher<User>();
            _config = config;
        }

        // 
        public async Task<string> RegisterAsync(RegisterViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.UserId))
                return "UserId is required";

            if (string.IsNullOrWhiteSpace(model.UserName))
                return "UserName is required";

            if (string.IsNullOrWhiteSpace(model.Password))
                return "Password is required";

            if (string.IsNullOrWhiteSpace(model.PhoneNumber))
                return "PhoneNumber is required";

            var existingUserId = await _userRepository.GetUserIdAsync(model.UserId);
            if (existingUserId != null)
                return "UserId Already Exist";

            var existingUserName = await _userRepository.GetUserNameAsync(model.UserName);
            if (existingUserName != null)
                return "UserName Already Exist";

            var existingPhoneNumber = await _userRepository.GetPhoneNumberAsync(model.PhoneNumber);
            if (existingPhoneNumber != null)
                return "PhoneNumber Already Used";

            var user = new User
            {
                Id = Guid.NewGuid(),
                UserId = model.UserId,
                UserName = model.UserName,
                PhoneNumber = model.PhoneNumber
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);
            await _userRepository.AddUserAsync(user);

            return "User Registered Successfully";
        }

        // ✅ LOGIN (FIXED)
        public async Task<string> LoginAsync(LoginViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.UserId) ||
                string.IsNullOrWhiteSpace(model.Password))
            {
                return "Invalid UserId or Password";
            }

            var user = await _userRepository.GetUserIdAsync(model.UserId);

            if (user == null)
            {
                return "Invalid UserId or Password";
            }

            if (string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                return "Invalid UserId or Password";
            }

            var verifyResult = _passwordHasher.VerifyHashedPassword(
                user, user.PasswordHash, model.Password);

            if (verifyResult == PasswordVerificationResult.Failed)
            {
                return "Invalid UserId or Password";
            }

            //  Only here token will be generated
            var token = CreateToken(user);
            return token;
        }

        private string CreateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId),
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty)
            };

            var secret = _config["AppSettings:Token"];
            var issuer = _config["AppSettings:Issuer"];
            var audience = _config["AppSettings:Audience"];

            if (string.IsNullOrWhiteSpace(secret))
                throw new Exception("JWT Secret is missing in appsettings.json");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var jwtToken = new JwtSecurityToken(
                issuer: _config.GetValue<string>("AppSettings:Issuer"),
                audience: _config.GetValue<string>("AppSettings:Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(jwtToken);
        }
    }
}
