using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using WebAPI.Controllers;

namespace TestProject
{
    public class UsersControllerUnitTesting
    {
        private readonly User _user;
        private readonly UserResponseDTO _userResponseDTO;
        private readonly UserRequestDTO _userRequestDTO;
        private readonly Mock<IUsersService> _mockUsersService;
        private readonly Mock<IMapper> _mockMapper;
        private readonly UsersController _usersController;

        // xUnit creates a new instance per test, so every test gets fresh mocks.
        public UsersControllerUnitTesting()
        {
            _user = new User { Id = 1, FirstName = "Miriam", LastName = "Cohen", Email = "test@example.com", Password = "Kx9#mQ2!vLp7$wZ" };
            _userResponseDTO = new UserResponseDTO(_user.Id, _user.Email, _user.FirstName, _user.LastName);
            _userRequestDTO = new UserRequestDTO(_user.Email, _user.FirstName, _user.LastName, _user.Password);

            _mockUsersService = new Mock<IUsersService>();
            _mockMapper = new Mock<IMapper>();
            _mockMapper.Setup(m => m.Map<User>(_userRequestDTO)).Returns(_user);
            _mockMapper.Setup(m => m.Map<UserResponseDTO>(_user)).Returns(_userResponseDTO);

            _usersController = new UsersController(_mockUsersService.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task Get_ExistingId_ReturnsOkWithUser()
        {
            // Arrange
            _mockUsersService.Setup(s => s.GetByIdAsync(_user.Id)).ReturnsAsync(_user);

            // Act
            var result = await _usersController.Get(_user.Id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(_userResponseDTO, okResult.Value);
        }

        [Fact]
        public async Task Get_NotExistingId_ReturnsNotFound()
        {
            // Arrange
            _mockUsersService.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((User?)null);

            // Act
            var result = await _usersController.Get(99);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Post_StrongPassword_ReturnsCreatedAtGet()
        {
            // Arrange
            _mockUsersService.Setup(s => s.PostAsync(_user)).ReturnsAsync(_user);

            // Act
            var result = await _usersController.Post(_userRequestDTO);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(UsersController.Get), createdResult.ActionName);
            Assert.Equal(_user.Id, createdResult.RouteValues!["id"]);
            Assert.Equal(_userResponseDTO, createdResult.Value);
        }

        [Fact]
        public async Task Post_WeakPassword_ReturnsBadRequest()
        {
            // Arrange
            _mockUsersService.Setup(s => s.PostAsync(_user)).ReturnsAsync((User?)null);

            // Act
            var result = await _usersController.Post(_userRequestDTO);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsOkWithUser()
        {
            // Arrange
            var loginDTO = new UserLoginDTO(_user.Email, _user.Password);
            var userlog = new Userlog { l_email = _user.Email, l_password = _user.Password };
            _mockMapper.Setup(m => m.Map<Userlog>(loginDTO)).Returns(userlog);
            _mockUsersService.Setup(s => s.PostLoginAsync(userlog)).ReturnsAsync(_user);

            // Act
            var result = await _usersController.Post(loginDTO);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(_userResponseDTO, okResult.Value);
        }

        [Fact]
        public async Task Login_InvalidCredentials_ReturnsNotFound()
        {
            // Arrange
            var loginDTO = new UserLoginDTO("invalid@example.com", "invalidpassword");
            var userlog = new Userlog { l_email = loginDTO.l_email, l_password = loginDTO.l_password };
            _mockMapper.Setup(m => m.Map<Userlog>(loginDTO)).Returns(userlog);
            _mockUsersService.Setup(s => s.PostLoginAsync(userlog)).ReturnsAsync((User?)null);

            // Act
            var result = await _usersController.Post(loginDTO);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Put_StrongPassword_ReturnsOkWithUpdatedUser()
        {
            // Arrange
            _mockUsersService.Setup(s => s.PutAsync(_user.Id, _user)).ReturnsAsync(_user);

            // Act
            var result = await _usersController.Put(_user.Id, _userRequestDTO);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(_userResponseDTO, okResult.Value);
        }

        [Fact]
        public async Task Put_WeakPassword_ReturnsBadRequest()
        {
            // Arrange
            _mockUsersService.Setup(s => s.PutAsync(_user.Id, _user)).ReturnsAsync((User?)null);

            // Act
            var result = await _usersController.Put(_user.Id, _userRequestDTO);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }
    }
}
