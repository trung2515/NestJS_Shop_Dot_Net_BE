using Microsoft.EntityFrameworkCore;
using ShopNest.API.Data;
using ShopNest.API.Models.Domain;

namespace ShopNest.API.Repositories
{
    public class SQLCategoryRepository : ICategoryRepository
    {
        private readonly ShopNestDbContext dbContext;

        public SQLCategoryRepository(ShopNestDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await dbContext.Categories.OrderBy(c => c.Name).ToListAsync();
        }
    }
}