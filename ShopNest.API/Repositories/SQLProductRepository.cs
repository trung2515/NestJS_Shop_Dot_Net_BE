using Microsoft.EntityFrameworkCore;
using ShopNest.API.Data;
using ShopNest.API.Models.Domain;

namespace ShopNest.API.Repositories
{
    public class SQLProductRepository : IProductRepository
    {
        private readonly ShopNestDbContext dbContext;

        public SQLProductRepository(ShopNestDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<Product>> GetAllAsync(string? q, Guid? categoryId,
            decimal? minPrice, decimal? maxPrice, string? sort)
        {
            var query = dbContext.Products
                .Include(p => p.Category)     
                .Include(p => p.Images)      
                .Where(p => p.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var keyword = $"%{q.Trim()}%";   
                query = query.Where(p =>
                    EF.Functions.ILike(p.Name, keyword) ||
                    EF.Functions.ILike(p.Brand, keyword) ||
                    EF.Functions.ILike(p.Description, keyword));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            // Lọc theo khoảng giá: chỉ thêm điều kiện khi FE có gửi giá trị
            if (minPrice.HasValue)
            {
                query = query.Where(p => p.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
            }

            // Sắp xếp: switch expression, mỗi nhánh "giá trị => kết quả"
            query = sort switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "stock_asc" => query.OrderBy(p => p.Stock).ThenBy(p => p.Name),
                _ => query.OrderByDescending(p => p.CreatedAt)   // _ = mặc định ("newest" hoặc không gửi)
            };

            return await query.ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            return await dbContext.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);   
        }
    }
}