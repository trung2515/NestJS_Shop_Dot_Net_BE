using ShopNest.API.Models.Domain;

namespace ShopNest.API.Repositories
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllAsync();
    }
}