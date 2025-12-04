using UserAuthentication.Models;

namespace UserAuthentication.Services.Interfaces
{
    public interface IAuthService
    {
        public   Task<string> RegisterAsync(RegisterViewModel model);
         public  Task<string> LoginAsync(LoginViewModel model);
    }
}
