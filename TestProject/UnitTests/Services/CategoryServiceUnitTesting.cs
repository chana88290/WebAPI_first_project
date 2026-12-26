using Entities;
using Moq;
using Repositories;
using Service;

namespace TestProject
{
    public class CategoryServiceUnitTesting
    {
        private readonly Mock<ICategoryRepository> _mockRepository;
        private readonly CategoryService _categoryService;

        // xUnit creates a new instance per test, so every test gets a fresh mock.
        public CategoryServiceUnitTesting()
        {
            _mockRepository = new Mock<ICategoryRepository>();
            _categoryService = new CategoryService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetAsync_CategoriesExist_ReturnsAllCategories()
        {
            // Arrange
            var categories = new List<Category>
            {
                new Category { Id = 1, CategoryName = "Books" },
                new Category { Id = 2, CategoryName = "Games" }
            };
            _mockRepository.Setup(r => r.GetAsync()).ReturnsAsync(categories);

            // Act
            var result = await _categoryService.GetAsync();

            // Assert
            Assert.Equal(categories, result);
            _mockRepository.Verify(r => r.GetAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAsync_NoCategories_ReturnsEmptyList()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetAsync()).ReturnsAsync(new List<Category>());

            // Act
            var result = await _categoryService.GetAsync();

            // Assert
            Assert.Empty(result);
        }
    }
}
