using Entities;
using Microsoft.EntityFrameworkCore;
namespace Repositories
{
    public class UserRepository:IUserRepository
    {
        private readonly StoreDBContext _context;
        public UserRepository(StoreDBContext context)
        {
            _context = context;

        }
        public async Task<User> AddUser(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task<User> GetUser(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        }
        public async Task<User> GetUser(LogInUser logInUser)
        {
            // SQL Server compares text case-insensitively, so the exact password match is checked in memory.
            List<User> candidates = await _context.Users
                .Where(u => u.Email == logInUser.Email && u.Password == logInUser.Password)
                .ToListAsync();
            return candidates.FirstOrDefault(u => string.Equals(u.Password, logInUser.Password, StringComparison.Ordinal));
        }

        public async Task UpdateUser(int id, User updateUserDetails)
        {
            updateUserDetails.Id = id;
            _context.Users.Update(updateUserDetails);
            await _context.SaveChangesAsync();
        }
    }
}
