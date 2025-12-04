using UserAuthentication.Entity;
namespace UserAuthentication.Repository
{
    public interface IUserRepository
    {
        public Task<User?> GetUserIdAsync(string userId);
        public Task<User?> GetUserNameAsync(string userName);
        public Task<User?> GetPhoneNumberAsync(string phoneNumber);
        public Task AddUserAsync(User user);
    }
}
