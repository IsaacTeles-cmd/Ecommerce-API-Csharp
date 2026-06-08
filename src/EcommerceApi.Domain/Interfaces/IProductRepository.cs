using EcommerceApi.Domain.Entities;

namespace EcommerceApi.Domain.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetActiveAsync();
    Task<(IEnumerable<Product> Items, int Total)> GetPagedAsync(
        int page, int pageSize, string? search, Guid? categoryId);
}