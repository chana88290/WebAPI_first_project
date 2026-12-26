using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.EntityFrameworkCore;
using Repositories;

namespace TestProject
{
    public class UserRepositoryUnitTesting
    {
        private readonly User _user;
        private readonly Mock<StoreDBContext> _mockContext;
        private readonly UserRepository _userRepository;

        // xUnit creates a new instance per test, so every test gets a fresh user and context.
        public UserRepositoryUnitTesting()
        {
            _user = new User { Id = 1, FirstName = "Miriam", LastName = "Cohen", Email = "test@example.com", Password = "password" };
            _mockContext = new Mock<StoreDBContext>(new DbContextOptions<StoreDBContext>());
            _userRepository = new UserRepository(_mockContext.Object);
        }

        [Fact]
        public async Task PostLoginAsync_ValidCredentials_ReturnsUser()
        {
            // Arrange
            _mockContext.Setup(x => x.Users).ReturnsDbSet(new List<User> { _user });

            // Act
            var result = await _userRepository.PostLoginAsync(new Userlog { l_email = _user.Email, l_password = _user.Password });

            // Assert
            Assert.Equal(_user, result);
        }

        [Fact]
        public async Task PostLoginAsync_ValidCredentialsMultipleUsers_ReturnsRightUser()
        {
            // Arrange
            var secondUser = new User { Id = 2, FirstName = "Sara", LastName = "Levi", Email = _user.Email, Password = "password2" };
            _mockContext.Setup(x => x.Users).ReturnsDbSet(new List<User> { _user, secondUser });

            // Act
            var result = await _userRepository.PostLoginAsync(new Userlog { l_email = _user.Email, l_password = "password2" });

            // Assert
            Assert.Equal(secondUser, result);
        }

        [Fact]
        public async Task PostLoginAsync_InvalidCredentials_ReturnsNull()
        {
            // Arrange
            _mockContext.Setup(x => x.Users).ReturnsDbSet(new List<User> { _user });

            // Act
            var result = await _userRepository.PostLoginAsync(new Userlog { l_email = "invalid@example.com", l_password = "invalidpassword" });

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task PostLoginAsync_WrongPassword_ReturnsNull()
        {
            // Arrange
            _mockContext.Setup(x => x.Users).ReturnsDbSet(new List<User> { _user });

            // Act
            var result = await _userRepository.PostLoginAsync(new Userlog { l_email = _user.Email, l_password = "wrongpassword" });

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsUser()
        {
            // Arrange
            var mockSet = new Mock<DbSet<User>>();
            mockSet.Setup(s => s.FindAsync(_user.Id)).ReturnsAsync(_user);
            _mockContext.Setup(x => x.Users).Returns(mockSet.Object);

            // Act
            var result = await _userRepository.GetByIdAsync(_user.Id);

            // Assert
            Assert.Equal(_user, result);
        }

        [Fact]
        public async Task GetByIdAsync_NotExistingId_ReturnsNull()
        {
            // Arrange
            var mockSet = new Mock<DbSet<User>>();
            mockSet.Setup(s => s.FindAsync(99)).ReturnsAsync((User?)null);
            _mockContext.Setup(x => x.Users).Returns(mockSet.Object);

            // Act
            var result = await _userRepository.GetByIdAsync(99);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task PostAsync_ValidUser_AddsAndSavesUser()
        {
            // Arrange
            var mockSet = new Mock<DbSet<User>>();
            _mockContext.Setup(x => x.Users).Returns(mockSet.Object);

            // Act
            var result = await _userRepository.PostAsync(_user);

            // Assert
            Assert.Equal(_user, result);
            mockSet.Verify(s => s.AddAsync(_user, It.IsAny<CancellationToken>()), Times.Once);
            _mockContext.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task PostAsync_SaveFails_ThrowsDbUpdateException()
        {
            // Arrange
            _mockContext.Setup(x => x.Users).Returns(new Mock<DbSet<User>>().Object);
            _mockContext.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new DbUpdateException());

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _userRepository.PostAsync(_user));
        }

        [Fact]
        public async Task PutAsync_ValidUser_UpdatesAndSavesUser()
        {
            // Arrange
            var mockSet = new Mock<DbSet<User>>();
            _mockContext.Setup(x => x.Users).Returns(mockSet.Object);

            // Act
            await _userRepository.PutAsync(_user.Id, _user);

            // Assert
            mockSet.Verify(s => s.Update(_user), Times.Once);
            _mockContext.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task PutAsync_UserWithoutId_SetsIdFromRoute()
        {
            // Arrange
            var userFromRequest = new User { FirstName = "Miriam", LastName = "Cohen", Email = "test@example.com", Password = "password" };
            var mockSet = new Mock<DbSet<User>>();
            _mockContext.Setup(x => x.Users).Returns(mockSet.Object);

            // Act
            await _userRepository.PutAsync(5, userFromRequest);

            // Assert
            Assert.Equal(5, userFromRequest.Id);
            mockSet.Verify(s => s.Update(It.Is<User>(u => u.Id == 5)), Times.Once);
        }

        [Fact]
        public async Task PutAsync_SaveFails_ThrowsDbUpdateException()
        {
            // Arrange
            _mockContext.Setup(x => x.Users).Returns(new Mock<DbSet<User>>().Object);
            _mockContext.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new DbUpdateException());

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _userRepository.PutAsync(_user.Id, _user));
        }
    }
}
