using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Repositories;
using Service;

namespace TestProject
{
    public class UsersServiceUnitTesting
    {
        private readonly User _user;
        private readonly Mock<IUserRepository> _mockRepository;
        private readonly Mock<IStrongPassword> _mockStrongPassword;
        private readonly UsersService _usersService;

        // xUnit creates a new instance per test, so every test gets fresh mocks.
        public UsersServiceUnitTesting()
        {
            _user = new User { Id = 1, FirstName = "Miriam", LastName = "Cohen", Email = "test@example.com", Password = "password" };
            _mockRepository = new Mock<IUserRepository>();
            _mockStrongPassword = new Mock<IStrongPassword>();

            var mockConfiguration = new Mock<IConfiguration>();
            mockConfiguration.Setup(c => c["StrongPasswordScore:User"]).Returns("3");

            var mockLogger = new Mock<ILogger<UsersService>>();

            _usersService = new UsersService(_mockRepository.Object, _mockStrongPassword.Object, mockConfiguration.Object, mockLogger.Object);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsUser()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(_user.Id)).ReturnsAsync(_user);

            // Act
            var result = await _usersService.GetByIdAsync(_user.Id);

            // Assert
            Assert.Equal(_user, result);
        }

        [Fact]
        public async Task GetByIdAsync_NotExistingId_ReturnsNull()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((User?)null);

            // Act
            var result = await _usersService.GetByIdAsync(99);

            // Assert
            Assert.Null(result);
        }

        [Theory]
        [InlineData(3)]
        [InlineData(4)]
        public async Task PostAsync_ScoreAtLeastMinimum_SavesAndReturnsUser(int score)
        {
            // Arrange
            _mockStrongPassword.Setup(s => s.GetStrongPassword(_user.Password)).Returns(score);
            _mockRepository.Setup(r => r.PostAsync(_user)).ReturnsAsync(_user);

            // Act
            var result = await _usersService.PostAsync(_user);

            // Assert
            Assert.Equal(_user, result);
            _mockRepository.Verify(r => r.PostAsync(_user), Times.Once);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(2)]
        public async Task PostAsync_ScoreBelowMinimum_ReturnsNullAndDoesNotSave(int score)
        {
            // Arrange
            _mockStrongPassword.Setup(s => s.GetStrongPassword(_user.Password)).Returns(score);

            // Act
            var result = await _usersService.PostAsync(_user);

            // Assert
            Assert.Null(result);
            _mockRepository.Verify(r => r.PostAsync(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task PostLoginAsync_ValidCredentials_ReturnsUser()
        {
            // Arrange
            var login = new Userlog { l_email = _user.Email, l_password = _user.Password };
            _mockRepository.Setup(r => r.PostLoginAsync(login)).ReturnsAsync(_user);

            // Act
            var result = await _usersService.PostLoginAsync(login);

            // Assert
            Assert.Equal(_user, result);
        }

        [Fact]
        public async Task PostLoginAsync_InvalidCredentials_ReturnsNull()
        {
            // Arrange
            var login = new Userlog { l_email = "invalid@example.com", l_password = "invalidpassword" };
            _mockRepository.Setup(r => r.PostLoginAsync(login)).ReturnsAsync((User?)null);

            // Act
            var result = await _usersService.PostLoginAsync(login);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task PutAsync_StrongPassword_UpdatesAndReturnsUser()
        {
            // Arrange
            _mockStrongPassword.Setup(s => s.GetStrongPassword(_user.Password)).Returns(4);

            // Act
            var result = await _usersService.PutAsync(_user.Id, _user);

            // Assert
            Assert.Equal(_user, result);
            _mockRepository.Verify(r => r.PutAsync(_user.Id, _user), Times.Once);
        }

        [Fact]
        public async Task PutAsync_WeakPassword_ReturnsNullAndDoesNotUpdate()
        {
            // Arrange
            _mockStrongPassword.Setup(s => s.GetStrongPassword(_user.Password)).Returns(1);

            // Act
            var result = await _usersService.PutAsync(_user.Id, _user);

            // Assert
            Assert.Null(result);
            _mockRepository.Verify(r => r.PutAsync(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task PutAsync_RepositoryFails_ThrowsDbUpdateException()
        {
            // Arrange
            _mockStrongPassword.Setup(s => s.GetStrongPassword(_user.Password)).Returns(4);
            _mockRepository.Setup(r => r.PutAsync(_user.Id, _user)).ThrowsAsync(new DbUpdateException());

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _usersService.PutAsync(_user.Id, _user));
        }
    }
}
