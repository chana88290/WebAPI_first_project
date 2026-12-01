using Repositories;
using System.Text.Json;
using Entities;
using Zxcvbn;

namespace Service
{
    public class UsersService : IUsersService
    {
        private readonly IUserRepository _userRepository;

        public UsersService(IUserRepository repository)
        {
            _userRepository = repository;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        public async Task<User> PostAsync(User user)
        {
            if (Core.EvaluatePassword(user.Password).Score < 3)
                return null;
            return await _userRepository.PostAsync(user);
        }

        public async Task<User?> PostLoginAsync(Userlog user)
        {
            return await _userRepository.PostLoginAsync(user);
        }

        public async Task PutAsync(int id, User user)
        {
            await _userRepository.PutAsync(id, user);
        }
    }
}
