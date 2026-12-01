using Entities;

namespace Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);
        Task<User> PostAsync(User user);
        Task<User?> PostLoginAsync(Userlog user);
        Task PutAsync(int id, User user);
    }
}