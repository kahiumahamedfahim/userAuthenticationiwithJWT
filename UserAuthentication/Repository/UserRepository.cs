using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using UserAuthentication.DBContext;
using UserAuthentication.Entity;

namespace UserAuthentication.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        private readonly DbSet<User> _dbset;
        public UserRepository(AppDbContext cotext)
        {
            _context = cotext;
            _dbset = _context.Set<User>();
        }
        public async Task AddUserAsync(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }
            else
            {
                await _dbset.AddAsync(user);
                await _context.SaveChangesAsync();
            }

        }

        async Task<User?> IUserRepository.GetPhoneNumberAsync(string phoneNumber)
        {
            var result = await _dbset.AsNoTracking().FirstOrDefaultAsync(x => x.PhoneNumber == phoneNumber);
            return result;
        }

        async Task<User?> IUserRepository.GetUserIdAsync(string userId)
        {
            //var result= await _dbset.FirstOrDefaultAsync(x => x.UserId == userId);

            var result = await _dbset.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId);
            return result;
        }

        async Task<User?> IUserRepository.GetUserNameAsync(string userName)
        {
            var result = await _dbset.AsNoTracking().FirstOrDefaultAsync(u => u.UserName == userName);
            return result;
        }
    }
}
