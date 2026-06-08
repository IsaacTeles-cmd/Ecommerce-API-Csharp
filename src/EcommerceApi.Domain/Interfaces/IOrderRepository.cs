using EcommerceApi.Domain.Entities;

namespace EcommerceApi.Domain.Interfaces;

public interface IOrderRepository : IRepository<Order>
{
    Task<IEnumerable<Order>> GetByUserIdAsync(Guid userId);
    Task<Order?> GetWithItemsAsync(Guid orderId);
}