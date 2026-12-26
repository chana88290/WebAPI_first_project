using Entities;

namespace Service
{
    public interface IUsersService
    {
        Task<User?> GetByIdAsync(int id);
        Task<User?> PostAsync(User user);
        Task<User?> PostLoginAsync(Userlog user);
        Task<User?> PutAsync(int id, User user);
    }
}