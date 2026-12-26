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
        private readonly IStrongPassword _strongPassword;
        private readonly IConfiguration _configuration;

        public UsersService(IUserRepository repository, IStrongPassword strongPassword, IConfiguration configuration, ILogger<UsersService> logger)
        {
            _userRepository = repository;
            _strongPassword = strongPassword;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        public async Task<User?> PostAsync(User user)
        {
            if (!IsStrongPassword(user.Password))
                return null;
            User newUser = await _userRepository.PostAsync(user);
            _logger.LogInformation("New user registered. UserId: {UserId}", newUser.Id);
            return newUser;
        }

        public async Task<User?> PostLoginAsync(Userlog user)
        {
            _logger.LogInformation($"User logged in. UserEmail: {user.l_email}");
            return await _userRepository.PostLoginAsync(user);
        }

        public async Task<User?> PutAsync(int id, User user)
        {
            if (!IsStrongPassword(user.Password))
                return null;
            await _userRepository.PutAsync(id, user);
            _logger.LogInformation("User {UserId} updated", id);
            return user;
        }

        private bool IsStrongPassword(string password)
        {
            int minScore = int.Parse(_configuration["StrongPasswordScore:User"]!);
            return _strongPassword.GetStrongPassword(password) >= minScore;
        }
    }
}
