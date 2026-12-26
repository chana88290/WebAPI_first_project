using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.EntityFrameworkCore;
using Repositories;

namespace TestProject
{
    public class CategoryRepositoryUnitTesting
    {
        private readonly Category _books;
        private readonly Category _games;
        private readonly Mock<StoreDBContext> _mockContext;
        private readonly CategoryRepository _categoryRepository;

        // xUnit creates a new instance per test, so every test gets a fresh context.
        public CategoryRepositoryUnitTesting()
        {
            _books = new Category { Id = 1, CategoryName = "Books" };
            _games = new Category { Id = 2, CategoryName = "Games" };
            _mockContext = new Mock<StoreDBContext>(new DbContextOptions<StoreDBContext>());
            _categoryRepository = new CategoryRepository(_mockContext.Object);
        }

        [Fact]
        public async Task GetAsync_CategoriesExist_ReturnsAllCategories()
        {
            // Arrange
            _mockContext.Setup(x => x.Categories).ReturnsDbSet(new List<Category> { _books, _games });

            // Act
            var result = await _categoryRepository.GetAsync();

            // Assert
            Assert.Equal(new List<Category> { _books, _games }, result);
        }

        [Fact]
        public async Task GetAsync_NoCategories_ReturnsEmptyList()
        {
            // Arrange
            _mockContext.Setup(x => x.Categories).ReturnsDbSet(new List<Category>());

            // Act
            var result = await _categoryRepository.GetAsync();

            // Assert
            Assert.Empty(result);
        }
    }
}
