using Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Repositories;
using System.Text.Json;
using Zxcvbn;

namespace Service
{
    public class UsersService : IUsersService
    {
        private readonly ILogger<UsersService> _logger;
        private readonly IUserRepository _userRepository;
        private IConfiguration _configuration;

        public UsersService(IUserRepository repository, IConfiguration configuration, ILogger<UsersService> logger)
        {
            _userRepository = repository;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        public async Task<User> PostAsync(User user)
        {
            int score = int.Parse(_configuration["StrongPasswordScore:User"]);
            if (Core.EvaluatePassword(user.Password).Score < score)
                return null;
            _logger.LogInformation($"New user registered. UserId: {user.Id}");
            return await _userRepository.PostAsync(user);
        }

        public async Task<User?> PostLoginAsync(Userlog user)
        {
            _logger.LogInformation($"User logged in. UserEmail: {user.l_email}");
            return await _userRepository.PostLoginAsync(user);
        }

        public async Task PutAsync(int id, User user)
        {
            _logger.LogInformation($"User updated items. UserId: {user.Id}");
            await _userRepository.PutAsync(id, user);
        }
    }
}
