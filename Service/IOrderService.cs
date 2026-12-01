using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public interface IOrderService
    {
        Task<Order?> GetByIdAsync(int id);
        Task<Order> PostAsync(Order order);
    }
}
