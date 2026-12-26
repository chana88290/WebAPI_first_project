using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using WebAPI.Controllers;

namespace TestProject
{
    public class CategoriesControllerUnitTesting
    {
        private readonly Mock<ICategoryService> _mockCategoryService;
        private readonly Mock<IMapper> _mockMapper;
        private readonly CategoriesController _categoriesController;

        // xUnit creates a new instance per test, so every test gets fresh mocks.
        public CategoriesControllerUnitTesting()
        {
            _mockCategoryService = new Mock<ICategoryService>();
            _mockMapper = new Mock<IMapper>();
            _categoriesController = new CategoriesController(_mockCategoryService.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task Get_CategoriesExist_ReturnsOkWithCategories()
        {
            // Arrange
            var categories = new List<Category>
            {
                new Category { Id = 1, CategoryName = "Books" },
                new Category { Id = 2, CategoryName = "Games" }
            };
            var categoriesDTO = new List<CategoryDTO>
            {
                new CategoryDTO(1, "Books"),
                new CategoryDTO(2, "Games")
            };
            _mockCategoryService.Setup(s => s.GetAsync()).ReturnsAsync(categories);
            _mockMapper.Setup(m => m.Map<IEnumerable<CategoryDTO>>(categories)).Returns(categoriesDTO);

            // Act
            var result = await _categoriesController.Get();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(categoriesDTO, okResult.Value);
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsOkWithEmptyList()
        {
            // Arrange
            var noCategories = new List<Category>();
            _mockCategoryService.Setup(s => s.GetAsync()).ReturnsAsync(noCategories);
            _mockMapper.Setup(m => m.Map<IEnumerable<CategoryDTO>>(noCategories)).Returns(new List<CategoryDTO>());

            // Act
            var result = await _categoriesController.Get();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Empty(Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(okResult.Value));
        }

        [Fact]
        public async Task Get_ServiceReturnsNull_ReturnsNotFound()
        {
            // Arrange
            _mockCategoryService.Setup(s => s.GetAsync()).ReturnsAsync((List<Category>?)null);

            // Act
            var result = await _categoriesController.Get();

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }
    }
}
