using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;

namespace TestProject
{
    public class CategoryRepositoryIntegrationTests : IClassFixture<DatabaseFixture>
    {
        private readonly StoreDBContext _dbContext;
        private readonly CategoryRepository _categoryRepository;

        public CategoryRepositoryIntegrationTests(DatabaseFixture databaseFixture)
        {
            _dbContext = databaseFixture.Context;
            // The context is shared by all tests in this class; start each test with an empty tracker.
            _dbContext.ChangeTracker.Clear();
            _categoryRepository = new CategoryRepository(_dbContext);
        }

        private static Category CreateCategory()
        {
            return new Category { CategoryName = $"cat{Guid.NewGuid().ToString("N")[..8]}" };
        }

        [Fact]
        public async Task GetAsync_CategoriesExist_ReturnsSavedCategories()
        {
            // Arrange
            var books = CreateCategory();
            var games = CreateCategory();
            _dbContext.Categories.AddRange(books, games);
            await _dbContext.SaveChangesAsync();
            _dbContext.ChangeTracker.Clear();

            // Act
            var result = await _categoryRepository.GetAsync();

            // Assert
            var resultIds = result.Select(c => c.Id).ToList();
            Assert.Contains(books.Id, resultIds);
            Assert.Contains(games.Id, resultIds);
        }

        [Fact]
        public async Task GetAsync_NoCategories_ReturnsEmptyList()
        {
            // Arrange
            // Other tests in this class share the database, so empty the table explicitly.
            await _dbContext.Categories.ExecuteDeleteAsync();

            // Act
            var result = await _categoryRepository.GetAsync();

            // Assert
            Assert.Empty(result);
        }
    }
}
