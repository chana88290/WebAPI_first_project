using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;

namespace TestProject
{
    public class OrderRepositoryIntegrationTests : IClassFixture<DatabaseFixture>
    {
        private readonly StoreDBContext _dbContext;
        private readonly OrderRepository _orderRepository;

        public OrderRepositoryIntegrationTests(DatabaseFixture databaseFixture)
        {
            _dbContext = databaseFixture.Context;
            // The context is shared by all tests in this class; start each test with an empty tracker.
            _dbContext.ChangeTracker.Clear();
            _orderRepository = new OrderRepository(_dbContext);
        }

        // An order must belong to an existing user (foreign key Orders.UserId).
        private async Task<User> SeedUserAsync()
        {
            var user = new User { Email = $"user{Guid.NewGuid().ToString("N")[..8]}@test.com", FirstName = "Miriam", LastName = "Cohen", Password = "password" };
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();
            _dbContext.ChangeTracker.Clear();
            return user;
        }

        // An order item must point to an existing product (foreign key OrderItems.ProductId).
        private async Task<Product> SeedProductAsync()
        {
            var category = new Category { CategoryName = $"cat{Guid.NewGuid().ToString("N")[..8]}" };
            var product = new Product { ProductName = "Pen", Category = category, Price = 20, Description = "blue ink", ImageName = "pen.png" };
            _dbContext.Products.Add(product);
            await _dbContext.SaveChangesAsync();
            _dbContext.ChangeTracker.Clear();
            return product;
        }

        private static Order CreateOrder(int userId)
        {
            return new Order { UserId = userId, OrderDate = new DateOnly(2026, 12, 26), OrderSum = 150 };
        }

        [Fact]
        public async Task PostAsync_ValidOrder_SavesOrderToDatabase()
        {
            // Arrange
            var user = await SeedUserAsync();
            var order = CreateOrder(user.Id);

            // Act
            var result = await _orderRepository.PostAsync(order);

            // Assert
            Assert.NotEqual(0, result.Id);
            _dbContext.ChangeTracker.Clear();
            var savedOrder = await _dbContext.Orders.FindAsync(result.Id);
            Assert.NotNull(savedOrder);
            Assert.Equal(user.Id, savedOrder.UserId);
            Assert.Equal(150, savedOrder.OrderSum);
        }

        [Fact]
        public async Task PostAsync_OrderWithItems_SavesItemsWithOrderId()
        {
            // Arrange
            var user = await SeedUserAsync();
            var product = await SeedProductAsync();
            var order = CreateOrder(user.Id);
            order.OrderItems.Add(new OrderItem { ProductId = product.Id, Quantity = 1 });
            order.OrderItems.Add(new OrderItem { ProductId = product.Id, Quantity = 3 });

            // Act
            var result = await _orderRepository.PostAsync(order);

            // Assert
            _dbContext.ChangeTracker.Clear();
            var savedItems = await _dbContext.OrderItems.Where(i => i.OrderId == result.Id).ToListAsync();
            Assert.Equal(2, savedItems.Count);
            Assert.Equal(new[] { 1, 3 }, savedItems.Select(i => i.Quantity).OrderBy(q => q));
        }

        [Fact]
        public async Task PostAsync_NotExistingUser_ThrowsDbUpdateException()
        {
            // Arrange
            var order = CreateOrder(-1);

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _orderRepository.PostAsync(order));
        }

        [Fact]
        public async Task PostAsync_ItemWithNotExistingProduct_ThrowsDbUpdateException()
        {
            // Arrange
            var user = await SeedUserAsync();
            var order = CreateOrder(user.Id);
            order.OrderItems.Add(new OrderItem { ProductId = -1, Quantity = 1 });

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _orderRepository.PostAsync(order));
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsOrder()
        {
            // Arrange
            var user = await SeedUserAsync();
            var order = CreateOrder(user.Id);
            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync();
            _dbContext.ChangeTracker.Clear();

            // Act
            var result = await _orderRepository.GetByIdAsync(order.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(user.Id, result.UserId);
            Assert.Equal(new DateOnly(2026, 12, 26), result.OrderDate);
        }

        [Fact]
        public async Task GetByIdAsync_NotExistingId_ReturnsNull()
        {
            // Act
            var result = await _orderRepository.GetByIdAsync(-1);

            // Assert
            Assert.Null(result);
        }
    }
}
