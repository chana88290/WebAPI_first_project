using Entities;
using Microsoft.Extensions.Logging;
using Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class OrderService : IOrderService
    {
        private readonly ILogger<OrderService> _logger;
        private readonly IOrderRepository _orderRepository;
        public OrderService(IOrderRepository orderRepository, ILogger<OrderService> logger)
        {
            _orderRepository = orderRepository;
            _logger = logger;
        }
        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _orderRepository.GetByIdAsync(id);
        }
        public async Task<Order> PostAsync(Order order)
        {
            Order newOrder = await _orderRepository.PostAsync(order);
            _logger.LogInformation("User {UserId} placed order {OrderId}", newOrder.UserId, newOrder.Id);
            return newOrder;
        }
    }
}
