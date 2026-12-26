using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using WebAPI.Controllers;

namespace TestProject
{
    public class ProductsControllerUnitTesting
    {
        private readonly Product _pen;
        private readonly ProductDTO _penDTO;
        private readonly Mock<IProductService> _mockProductService;
        private readonly Mock<IMapper> _mockMapper;
        private readonly ProductsController _productsController;

        // xUnit creates a new instance per test, so every test gets fresh mocks.
        public ProductsControllerUnitTesting()
        {
            _pen = new Product { Id = 1, ProductName = "Pen", CategoryId = 1, Category = new Category { Id = 1, CategoryName = "Books" }, Price = 20, Description = "blue ink", ImageName = "pen.png" };
            _penDTO = new ProductDTO(_pen.Id, _pen.ProductName, _pen.Category.CategoryName, _pen.Price, _pen.Description, _pen.ImageName);

            _mockProductService = new Mock<IProductService>();
            _mockMapper = new Mock<IMapper>();
            _mockMapper.Setup(m => m.Map<ProductDTO>(_pen)).Returns(_penDTO);
            _productsController = new ProductsController(_mockProductService.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task Get_ProductsFound_ReturnsOkWithProducts()
        {
            // Arrange
            var categoriesId = new int?[] { 1 };
            var products = new List<Product> { _pen };
            var productsDTO = new List<ProductDTO> { _penDTO };
            _mockProductService.Setup(s => s.GetAsync("Pen", "ink", categoriesId, 10, 50, 0, 0)).ReturnsAsync(products);
            _mockMapper.Setup(m => m.Map<IEnumerable<ProductDTO>>(products)).Returns(productsDTO);

            // Act
            var result = await _productsController.Get("Pen", "ink", categoriesId, 10, 50, 0, 0);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(productsDTO, okResult.Value);
            _mockProductService.Verify(s => s.GetAsync("Pen", "ink", categoriesId, 10, 50, 0, 0), Times.Once);
        }

        [Fact]
        public async Task Get_NoProductsFound_ReturnsOkWithEmptyList()
        {
            // Arrange
            var noCategories = Array.Empty<int?>();
            var noProducts = new List<Product>();
            _mockProductService.Setup(s => s.GetAsync("Laptop", null, noCategories, null, null, 0, 0)).ReturnsAsync(noProducts);
            _mockMapper.Setup(m => m.Map<IEnumerable<ProductDTO>>(noProducts)).Returns(new List<ProductDTO>());

            // Act
            var result = await _productsController.Get("Laptop", null, noCategories, null, null, 0, 0);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Empty(Assert.IsAssignableFrom<IEnumerable<ProductDTO>>(okResult.Value));
        }

        [Fact]
        public async Task Get_ServiceReturnsNull_ReturnsNotFound()
        {
            // Arrange
            var noCategories = Array.Empty<int?>();
            _mockProductService.Setup(s => s.GetAsync(null, null, noCategories, null, null, 0, 0))
                .ReturnsAsync((IEnumerable<Product>?)null);

            // Act
            var result = await _productsController.Get(null, null, noCategories, null, null, 0, 0);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsOkWithProduct()
        {
            // Arrange
            _mockProductService.Setup(s => s.GetByIdAsync(_pen.Id)).ReturnsAsync(_pen);

            // Act
            var result = await _productsController.Get(_pen.Id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(_penDTO, okResult.Value);
        }

        [Fact]
        public async Task GetById_NotExistingId_ReturnsNotFound()
        {
            // Arrange
            _mockProductService.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((Product?)null);

            // Act
            var result = await _productsController.Get(99);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }
    }
}
