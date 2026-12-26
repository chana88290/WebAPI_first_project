using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.EntityFrameworkCore;
using Repositories;

namespace TestProject
{
    public class ProductRepositoryUnitTesting
    {
        private readonly Product _book;
        private readonly Product _puzzle;
        private readonly Product _pen;
        private readonly Mock<StoreDBContext> _mockContext;
        private readonly ProductRepository _productRepository;

        // xUnit creates a new instance per test, so every test gets a fresh table.
        public ProductRepositoryUnitTesting()
        {
            var books = new Category { Id = 1, CategoryName = "Books" };
            var games = new Category { Id = 2, CategoryName = "Games" };

            _book = new Product { Id = 1, ProductName = "Book", CategoryId = books.Id, Category = books, Price = 100, Description = "hard cover", ImageName = "book.png" };
            _puzzle = new Product { Id = 2, ProductName = "Puzzle", CategoryId = games.Id, Category = games, Price = 50, Description = "1000 pieces", ImageName = "puzzle.png" };
            _pen = new Product { Id = 3, ProductName = "Pen", CategoryId = books.Id, Category = books, Price = 20, Description = "blue ink", ImageName = "pen.png" };

            _mockContext = new Mock<StoreDBContext>(new DbContextOptions<StoreDBContext>());
            _mockContext.Setup(x => x.Products).ReturnsDbSet(new List<Product> { _book, _puzzle, _pen });
            _productRepository = new ProductRepository(_mockContext.Object);
        }

        // GetAsync has 7 parameters; this keeps each test focused on the one filter it checks.
        private Task<IEnumerable<Product>> GetProductsAsync(string? name = null, string? desc = null, int?[]? categoriesId = null,
            int? minPrice = null, int? maxPrice = null, int position = 0, int skip = 0)
        {
            return _productRepository.GetAsync(name, desc, categoriesId ?? Array.Empty<int?>(), minPrice, maxPrice, position, skip);
        }

        [Fact]
        public async Task GetAsync_NoFilters_ReturnsAllProductsOrderedByPrice()
        {
            // Act
            var result = await GetProductsAsync();

            // Assert
            Assert.Equal(new List<Product> { _pen, _puzzle, _book }, result);
        }

        [Fact]
        public async Task GetAsync_FilterByName_ReturnsMatchingProducts()
        {
            // Act
            var result = await GetProductsAsync(name: "Puz");

            // Assert
            Assert.Equal(new List<Product> { _puzzle }, result);
        }

        [Fact]
        public async Task GetAsync_FilterByDescription_ReturnsMatchingProducts()
        {
            // Act
            var result = await GetProductsAsync(desc: "ink");

            // Assert
            Assert.Equal(new List<Product> { _pen }, result);
        }

        [Fact]
        public async Task GetAsync_FilterByCategory_ReturnsProductsOfCategory()
        {
            // Act
            var result = await GetProductsAsync(categoriesId: new int?[] { 1 });

            // Assert
            Assert.Equal(new List<Product> { _pen, _book }, result);
        }

        [Fact]
        public async Task GetAsync_FilterByPriceRange_ReturnsProductsInRange()
        {
            // Act
            var result = await GetProductsAsync(minPrice: 30, maxPrice: 80);

            // Assert
            Assert.Equal(new List<Product> { _puzzle }, result);
        }

        [Fact]
        public async Task GetAsync_NoMatchingName_ReturnsEmptyList()
        {
            // Act
            var result = await GetProductsAsync(name: "Laptop");

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAsync_NotExistingCategory_ReturnsEmptyList()
        {
            // Act
            var result = await GetProductsAsync(categoriesId: new int?[] { 99 });

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAsync_FirstPage_ReturnsFirstProducts()
        {
            // Act
            var result = await GetProductsAsync(position: 1, skip: 2);

            // Assert
            Assert.Equal(new List<Product> { _pen, _puzzle }, result);
        }

        [Fact]
        public async Task GetAsync_SecondPage_ReturnsRemainingProducts()
        {
            // Act
            var result = await GetProductsAsync(position: 2, skip: 2);

            // Assert
            Assert.Equal(new List<Product> { _book }, result);
        }

        [Fact]
        public async Task GetAsync_PageAfterLast_ReturnsEmptyList()
        {
            // Act
            var result = await GetProductsAsync(position: 3, skip: 2);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsProduct()
        {
            // Act
            var result = await _productRepository.GetByIdAsync(_puzzle.Id);

            // Assert
            Assert.Equal(_puzzle, result);
        }

        [Fact]
        public async Task GetByIdAsync_NotExistingId_ReturnsNull()
        {
            // Act
            var result = await _productRepository.GetByIdAsync(99);

            // Assert
            Assert.Null(result);
        }
    }
}
