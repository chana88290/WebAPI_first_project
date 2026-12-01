using Entities;

namespace Repositories
{
    public class OrderRepository : IOrderRepository
    {
        StoreDBContext _dBContext;

        public OrderRepository(StoreDBContext dbContext)
        {
            _dBContext = dbContext;
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _dBContext.Orders.FindAsync(id);
        }

        public async Task<Order> PostAsync(Order order)
        {
            await _dBContext.Orders.AddAsync(order);
            await _dBContext.SaveChangesAsync();
            return order;
        }
    }
}
