using System.Text.Json;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class UserRepository : IUserRepository
    {
        StoreDBContext _dbContext;

        public UserRepository(StoreDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _dbContext.Users.FindAsync(id);
        }

        public async Task<User> PostAsync(User user)
        {
            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();
            return user;
        }

        public async Task<User?> PostLoginAsync(Userlog user)
        {
            return await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == user.l_email && u.Password == user.l_password);
        }

        public async Task PutAsync(int id, User user)
        {
            user.Id = id;
            _dbContext.Users.Update(user);
            await _dbContext.SaveChangesAsync();
        }
    }
}
