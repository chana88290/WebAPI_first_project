using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;

namespace TestProject
{
    public class ProductRepositoryIntegrationTests : IClassFixture<DatabaseFixture>
    {
        private readonly StoreDBContext _dbContext;
        private readonly ProductRepository _productRepository;

        public ProductRepositoryIntegrationTests(DatabaseFixture databaseFixture)
        {
            _dbContext = databaseFixture.Context;
            // The context is shared by all tests in this class; start each test with an empty tracker.
            _dbContext.ChangeTracker.Clear();
            _productRepository = new ProductRepository(_dbContext);
        }

        // Each test gets its own category, so its searches see only its own products.
        private async Task<(Category category, Product pen, Product puzzle, Product book)> SeedProductsAsync()
        {
            var category = new Category { CategoryName = $"cat{Guid.NewGuid().ToString("N")[..8]}" };
            var book = new Product { ProductName = "Book", Category = category, Price = 100, Description = "hard cover", ImageName = "book.png" };
            var puzzle = new Product { ProductName = "Puzzle", Category = category, Price = 50, Description = "1000 pieces", ImageName = "puzzle.png" };
            var pen = new Product { ProductName = "Pen", Category = category, Price = 20, Description = "blue ink", ImageName = "pen.png" };

            _dbContext.Products.AddRange(book, puzzle, pen);
            await _dbContext.SaveChangesAsync();
            _dbContext.ChangeTracker.Clear();
            return (category, pen, puzzle, book);
        }

        private Task<IEnumerable<Product>> GetProductsAsync(int categoryId, string? name = null,
            int? minPrice = null, int? maxPrice = null, int position = 0, int skip = 0)
        {
            return _productRepository.GetAsync(name, null, new int?[] { categoryId }, minPrice, maxPrice, position, skip);
        }

        [Fact]
        public async Task GetAsync_OnlyCategoryFilter_ReturnsProductsOrderedByPrice()
        {
            // Arrange
            var (category, pen, puzzle, book) = await SeedProductsAsync();

            // Act
            var result = await GetProductsAsync(category.Id);

            // Assert
            Assert.Equal(new[] { pen.Id, puzzle.Id, book.Id }, result.Select(p => p.Id));
        }

        [Fact]
        public async Task GetAsync_FilterByNameInLowerCase_ReturnsMatchingProducts()
        {
            // Arrange
            var (category, _, puzzle, _) = await SeedProductsAsync();

            // Act
            var result = await GetProductsAsync(category.Id, name: "puz");

            // Assert
            Assert.Equal(new[] { puzzle.Id }, result.Select(p => p.Id));
        }

        [Fact]
        public async Task GetAsync_PriceRangeOnBoundaries_IncludesBoundaryPrices()
        {
            // Arrange
            var (category, _, puzzle, book) = await SeedProductsAsync();

            // Act
            var result = await GetProductsAsync(category.Id, minPrice: 50, maxPrice: 100);

            // Assert
            Assert.Equal(new[] { puzzle.Id, book.Id }, result.Select(p => p.Id));
        }

        [Fact]
        public async Task GetAsync_SecondPage_ReturnsRemainingProducts()
        {
            // Arrange
            var (category, _, _, book) = await SeedProductsAsync();

            // Act
            var result = await GetProductsAsync(category.Id, position: 2, skip: 2);

            // Assert
            Assert.Equal(new[] { book.Id }, result.Select(p => p.Id));
        }

        [Fact]
        public async Task GetAsync_NoMatchingName_ReturnsEmptyList()
        {
            // Arrange
            var (category, _, _, _) = await SeedProductsAsync();

            // Act
            var result = await GetProductsAsync(category.Id, name: "Laptop");

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAsync_NotExistingCategory_ReturnsEmptyList()
        {
            // Arrange
            await SeedProductsAsync();

            // Act
            var result = await GetProductsAsync(-1);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsProductWithCategory()
        {
            // Arrange
            var (category, pen, _, _) = await SeedProductsAsync();

            // Act
            var result = await _productRepository.GetByIdAsync(pen.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Pen", result.ProductName.Trim());
            Assert.NotNull(result.Category);
            Assert.Equal(category.CategoryName, result.Category.CategoryName.Trim());
        }

        [Fact]
        public async Task GetByIdAsync_NotExistingId_ReturnsNull()
        {
            // Act
            var result = await _productRepository.GetByIdAsync(-1);

            // Assert
            Assert.Null(result);
        }
    }
}
