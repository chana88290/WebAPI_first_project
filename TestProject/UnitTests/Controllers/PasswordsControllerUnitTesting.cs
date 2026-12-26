using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using WebAPI.Controllers;

namespace TestProject
{
    public class PasswordsControllerUnitTesting
    {
        private readonly Mock<IStrongPassword> _mockStrongPassword;
        private readonly PasswordsController _passwordsController;

        // xUnit creates a new instance per test, so every test gets a fresh mock.
        public PasswordsControllerUnitTesting()
        {
            _mockStrongPassword = new Mock<IStrongPassword>();
            _passwordsController = new PasswordsController(_mockStrongPassword.Object);
        }

        [Theory]
        [InlineData("Kx9#mQ2!vLp7$wZ", 4)]
        [InlineData("123456", 0)]
        [InlineData("", 0)]
        public void Post_AnyPassword_ReturnsOkWithScore(string password, int expectedScore)
        {
            // Arrange
            _mockStrongPassword.Setup(s => s.GetStrongPassword(password)).Returns(expectedScore);

            // Act
            var result = _passwordsController.Post(password);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedScore, okResult.Value);
            _mockStrongPassword.Verify(s => s.GetStrongPassword(password), Times.Once);
        }
    }
}
