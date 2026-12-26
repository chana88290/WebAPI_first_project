using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Repositories;

namespace TestProject
{
    public class OrderRepositoryUnitTesting
    {
        private readonly Order _order;
        private readonly Mock<StoreDBContext> _mockContext;
        private readonly OrderRepository _orderRepository;

        // xUnit creates a new instance per test, so every test gets a fresh order and context.
        public OrderRepositoryUnitTesting()
        {
            _order = new Order
            {
                Id = 1,
                UserId = 1,
                OrderDate = new DateOnly(2026, 12, 23),
                OrderSum = 150,
                OrderItems = new List<OrderItem>
                {
                    new OrderItem { Id = 1, ProductId = 1, OrderId = 1, Quantity = 1 },
                    new OrderItem { Id = 2, ProductId = 2, OrderId = 1, Quantity = 2 }
                }
            };
            _mockContext = new Mock<StoreDBContext>(new DbContextOptions<StoreDBContext>());
            _orderRepository = new OrderRepository(_mockContext.Object);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsOrder()
        {
            // Arrange
            var mockSet = new Mock<DbSet<Order>>();
            mockSet.Setup(s => s.FindAsync(_order.Id)).ReturnsAsync(_order);
            _mockContext.Setup(x => x.Orders).Returns(mockSet.Object);

            // Act
            var result = await _orderRepository.GetByIdAsync(_order.Id);

            // Assert
            Assert.Equal(_order, result);
        }

        [Fact]
        public async Task GetByIdAsync_NotExistingId_ReturnsNull()
        {
            // Arrange
            var mockSet = new Mock<DbSet<Order>>();
            mockSet.Setup(s => s.FindAsync(99)).ReturnsAsync((Order?)null);
            _mockContext.Setup(x => x.Orders).Returns(mockSet.Object);

            // Act
            var result = await _orderRepository.GetByIdAsync(99);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task PostAsync_ValidOrder_AddsAndSavesOrder()
        {
            // Arrange
            var mockSet = new Mock<DbSet<Order>>();
            _mockContext.Setup(x => x.Orders).Returns(mockSet.Object);

            // Act
            var result = await _orderRepository.PostAsync(_order);

            // Assert
            Assert.Equal(_order, result);
            mockSet.Verify(s => s.AddAsync(_order, It.IsAny<CancellationToken>()), Times.Once);
            _mockContext.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task PostAsync_SaveFails_ThrowsDbUpdateException()
        {
            // Arrange
            _mockContext.Setup(x => x.Orders).Returns(new Mock<DbSet<Order>>().Object);
            _mockContext.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new DbUpdateException());

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _orderRepository.PostAsync(_order));
        }
    }
}
