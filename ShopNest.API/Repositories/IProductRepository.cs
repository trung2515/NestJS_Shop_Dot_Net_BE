using ShopNest.API.Models.Domain;

namespace ShopNest.API.Repositories
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync(string? q, Guid? categoryId,
            decimal? minPrice, decimal? maxPrice, string? sort);
        Task<Product?> GetByIdAsync(Guid id);
        Task<Product> CreateAsync(Product product);
        Task<Product> UpdateAsync(Guid id, Product product);
        Task<Product> SoftDeleteAsync(Guid id);
    }
}