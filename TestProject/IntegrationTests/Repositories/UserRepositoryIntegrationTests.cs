using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;

namespace TestProject
{
    public class UserRepositoryIntegrationTests : IClassFixture<DatabaseFixture>
    {
        private readonly StoreDBContext _dbContext;
        private readonly UserRepository _userRepository;

        public UserRepositoryIntegrationTests(DatabaseFixture databaseFixture)
        {
            _dbContext = databaseFixture.Context;
            // The context is shared by all tests in this class; start each test with an empty tracker.
            _dbContext.ChangeTracker.Clear();
            _userRepository = new UserRepository(_dbContext);
        }

        // Unique email per test, so tests in the same database don't affect each other.
        private static User CreateUser()
        {
            return new User
            {
                Email = $"user{Guid.NewGuid().ToString("N")[..8]}@test.com",
                FirstName = "Miriam",
                LastName = "Cohen",
                Password = "password"
            };
        }

        // Saves directly through the context, so Arrange doesn't depend on the method under test.
        private async Task<User> SeedUserAsync()
        {
            var user = CreateUser();
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();
            _dbContext.ChangeTracker.Clear();
            return user;
        }

        [Fact]
        public async Task PostAsync_ValidUser_SavesUserToDatabase()
        {
            // Arrange
            var user = CreateUser();

            // Act
            var result = await _userRepository.PostAsync(user);

            // Assert
            Assert.NotEqual(0, result.Id);
            _dbContext.ChangeTracker.Clear();
            var savedUser = await _dbContext.Users.FindAsync(result.Id);
            Assert.NotNull(savedUser);
            Assert.Equal(user.Email, savedUser.Email.Trim());
        }

        [Fact]
        public async Task PostAsync_EmailLongerThan30_ThrowsDbUpdateException()
        {
            // Arrange
            var user = CreateUser();
            user.Email = new string('a', 31) + "@test.com";

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _userRepository.PostAsync(user));
        }

        [Fact]
        public async Task PostLoginAsync_ValidCredentials_ReturnsUser()
        {
            // Arrange
            var user = await SeedUserAsync();

            // Act
            var result = await _userRepository.PostLoginAsync(new Userlog { l_email = user.Email, l_password = user.Password });

            // Assert
            Assert.NotNull(result);
            Assert.Equal(user.Id, result.Id);
        }

        [Fact]
        public async Task PostLoginAsync_WrongPassword_ReturnsNull()
        {
            // Arrange
            var user = await SeedUserAsync();

            // Act
            var result = await _userRepository.PostLoginAsync(new Userlog { l_email = user.Email, l_password = "wrongpassword" });

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsUser()
        {
            // Arrange
            var user = await SeedUserAsync();

            // Act
            var result = await _userRepository.GetByIdAsync(user.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(user.Email, result.Email.Trim());
        }

        [Fact]
        public async Task GetByIdAsync_NotExistingId_ReturnsNull()
        {
            // Act
            var result = await _userRepository.GetByIdAsync(-1);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task PutAsync_ExistingUser_UpdatesWithoutCreatingDuplicate()
        {
            // Arrange
            var user = await SeedUserAsync();
            var userFromRequest = new User
            {
                Email = user.Email,
                FirstName = "Sara",
                LastName = user.LastName,
                Password = user.Password
            };

            // Act
            await _userRepository.PutAsync(user.Id, userFromRequest);

            // Assert
            _dbContext.ChangeTracker.Clear();
            var usersWithEmail = await _dbContext.Users.Where(u => u.Email == user.Email).ToListAsync();
            var updatedUser = Assert.Single(usersWithEmail);
            Assert.Equal(user.Id, updatedUser.Id);
            Assert.Equal("Sara", updatedUser.FirstName.Trim());
        }

        [Fact]
        public async Task PutAsync_NotExistingId_ThrowsDbUpdateConcurrencyException()
        {
            // Arrange
            var user = CreateUser();

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => _userRepository.PutAsync(-1, user));
        }
    }
}
