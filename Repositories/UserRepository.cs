using Entities;
using Microsoft.EntityFrameworkCore;
//This using isn't used in this file: you can remove it
using System.Runtime.ConstrainedExecution;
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
            //Why isn't AddAsync awaited? Without await the user may not be saved before the reply is sent
            _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        //The assignment asks all functions to use async/await: mark this method async and await FirstOrDefaultAsync
        public Task<User> GetUser(LogInUser logInUser)
        {
            return _context.Users.FirstOrDefaultAsync(u => u.Email == logInUser.Email && u.Password == logInUser.Password);
        }

        public async Task UpdateUser(int id, User updateUserDetails)
        {
            updateUserDetails.Id = id;
            _context.Users.Update(updateUserDetails);
            await _context.SaveChangesAsync();
        }
    }
}
