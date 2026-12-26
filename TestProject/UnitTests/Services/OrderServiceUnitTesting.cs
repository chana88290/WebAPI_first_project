using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Repositories;
using Service;

namespace TestProject
{
    public class OrderServiceUnitTesting
    {
        private readonly Order _order;
        private readonly Mock<IOrderRepository> _mockRepository;
        private readonly OrderService _orderService;

        // xUnit creates a new instance per test, so every test gets a fresh order and mocks.
        public OrderServiceUnitTesting()
        {
            _order = new Order { Id = 1, UserId = 1, OrderDate = new DateOnly(2026, 12, 24), OrderSum = 150 };
            _mockRepository = new Mock<IOrderRepository>();
            _orderService = new OrderService(_mockRepository.Object, new Mock<ILogger<OrderService>>().Object);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsOrder()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(_order.Id)).ReturnsAsync(_order);

            // Act
            var result = await _orderService.GetByIdAsync(_order.Id);

            // Assert
            Assert.Equal(_order, result);
        }

        [Fact]
        public async Task GetByIdAsync_NotExistingId_ReturnsNull()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Order?)null);

            // Act
            var result = await _orderService.GetByIdAsync(99);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task PostAsync_ValidOrder_SavesAndReturnsOrder()
        {
            // Arrange
            _mockRepository.Setup(r => r.PostAsync(_order)).ReturnsAsync(_order);

            // Act
            var result = await _orderService.PostAsync(_order);

            // Assert
            Assert.Equal(_order, result);
            _mockRepository.Verify(r => r.PostAsync(_order), Times.Once);
        }

        [Fact]
        public async Task PostAsync_RepositoryFails_ThrowsDbUpdateException()
        {
            // Arrange
            _mockRepository.Setup(r => r.PostAsync(_order)).ThrowsAsync(new DbUpdateException());

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _orderService.PostAsync(_order));
        }
    }
}
