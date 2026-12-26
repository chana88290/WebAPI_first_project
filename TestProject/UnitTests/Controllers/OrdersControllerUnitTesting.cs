using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using WebAPI.Controllers;

namespace TestProject
{
    public class OrdersControllerUnitTesting
    {
        private readonly Order _order;
        private readonly OrderRequestDTO _orderRequestDTO;
        private readonly OrderResponseDTO _orderResponseDTO;
        private readonly Mock<IOrderService> _mockOrderService;
        private readonly OrdersController _ordersController;

        // xUnit creates a new instance per test, so every test gets fresh mocks.
        public OrdersControllerUnitTesting()
        {
            var orderDate = new DateOnly(2026, 12, 24);
            _order = new Order { Id = 1, UserId = 1, OrderDate = orderDate, OrderSum = 150 };
            _orderRequestDTO = new OrderRequestDTO(orderDate, _order.OrderSum, _order.UserId, new List<OrderItemRequestDTO>());
            _orderResponseDTO = new OrderResponseDTO(_order.Id, orderDate, _order.OrderSum, _order.UserId, new List<OrderItemResponseDTO>());

            _mockOrderService = new Mock<IOrderService>();
            var mockMapper = new Mock<IMapper>();
            mockMapper.Setup(m => m.Map<Order>(_orderRequestDTO)).Returns(_order);
            mockMapper.Setup(m => m.Map<OrderResponseDTO>(_order)).Returns(_orderResponseDTO);
            _ordersController = new OrdersController(_mockOrderService.Object, mockMapper.Object);
        }

        [Fact]
        public async Task Get_ExistingId_ReturnsOkWithOrder()
        {
            // Arrange
            _mockOrderService.Setup(s => s.GetByIdAsync(_order.Id)).ReturnsAsync(_order);

            // Act
            var result = await _ordersController.Get(_order.Id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(_orderResponseDTO, okResult.Value);
        }

        [Fact]
        public async Task Get_NotExistingId_ReturnsNotFound()
        {
            // Arrange
            _mockOrderService.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((Order?)null);

            // Act
            var result = await _ordersController.Get(99);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Post_ValidOrder_ReturnsCreatedAtGet()
        {
            // Arrange
            _mockOrderService.Setup(s => s.PostAsync(_order)).ReturnsAsync(_order);

            // Act
            var result = await _ordersController.Post(_orderRequestDTO);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(OrdersController.Get), createdResult.ActionName);
            Assert.Equal(_order.Id, createdResult.RouteValues!["id"]);
            Assert.Equal(_orderResponseDTO, createdResult.Value);
            _mockOrderService.Verify(s => s.PostAsync(_order), Times.Once);
        }

        [Fact]
        public async Task Post_ServiceReturnsNull_ReturnsBadRequest()
        {
            // Arrange
            _mockOrderService.Setup(s => s.PostAsync(_order)).ReturnsAsync((Order?)null);

            // Act
            var result = await _ordersController.Post(_orderRequestDTO);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }
    }
}
