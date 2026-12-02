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
            //The assignment asks to read the password strength threshold from the config (appsettings) with IConfiguration, not to write the number 3 in the code
            if (Core.EvaluatePassword(user.Password).Score < 3)
                return null;
            return await _userRepository.PostAsync(user);
        }

        //The assignment asks to write a log message with ILogger when a user logs in: receive ILogger<UsersService> in the constructor and call it here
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
