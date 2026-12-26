using Entities;
using Moq;
using Repositories;
using Service;

namespace TestProject
{
    public class ProductServiceUnitTesting
    {
        private readonly Product _pen;
        private readonly Mock<IProductRepository> _mockRepository;
        private readonly ProductService _productService;

        // xUnit creates a new instance per test, so every test gets a fresh mock.
        public ProductServiceUnitTesting()
        {
            _pen = new Product { Id = 1, ProductName = "Pen", CategoryId = 1, Price = 20, Description = "blue ink", ImageName = "pen.png" };
            _mockRepository = new Mock<IProductRepository>();
            _productService = new ProductService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetAsync_ProductsFound_ReturnsProducts()
        {
            // Arrange
            var categoriesId = new int?[] { 1 };
            var products = new List<Product> { _pen };
            _mockRepository.Setup(r => r.GetAsync("Pen", "ink", categoriesId, 10, 50, 0, 0)).ReturnsAsync(products);

            // Act
            var result = await _productService.GetAsync("Pen", "ink", categoriesId, 10, 50, 0, 0);

            // Assert
            Assert.Equal(products, result);
            _mockRepository.Verify(r => r.GetAsync("Pen", "ink", categoriesId, 10, 50, 0, 0), Times.Once);
        }

        [Fact]
        public async Task GetAsync_NoProducts_ReturnsEmptyList()
        {
            // Arrange
            var noCategories = Array.Empty<int?>();
            _mockRepository.Setup(r => r.GetAsync("Laptop", null, noCategories, null, null, 0, 0)).ReturnsAsync(new List<Product>());

            // Act
            var result = await _productService.GetAsync("Laptop", null, noCategories, null, null, 0, 0);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsProduct()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(_pen.Id)).ReturnsAsync(_pen);

            // Act
            var result = await _productService.GetByIdAsync(_pen.Id);

            // Assert
            Assert.Equal(_pen, result);
        }

        [Fact]
        public async Task GetByIdAsync_NotExistingId_ReturnsNull()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Product?)null);

            // Act
            var result = await _productService.GetByIdAsync(99);

            // Assert
            Assert.Null(result);
        }
    }
}
