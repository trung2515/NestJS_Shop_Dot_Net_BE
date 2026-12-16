using Microsoft.EntityFrameworkCore;
using ShopNest.API.Data;
using ShopNest.API.Exceptions;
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
        public async Task<Product> CreateAsync(Product product)
        {
            // Kiểm tra trước để trả lỗi dễ hiểu, thay vì để DB ném lỗi khóa ngoại/unique
            if (!await dbContext.Categories.AnyAsync(c => c.Id == product.CategoryId))
                throw new NotFoundException("Category not found");

            if (await dbContext.Products.AnyAsync(p => p.Slug == product.Slug))
                throw new ConflictException("Slug already exists");

            await dbContext.Products.AddAsync(product);   // đánh dấu "sẽ INSERT"
            await dbContext.SaveChangesAsync();           // lúc này mới chạy SQL

            return (await GetByIdAsync(product.Id))!;     // nạp lại kèm Category + Images
        }

        public async Task<Product> UpdateAsync(Guid id, Product product)
        {
            var existing = await dbContext.Products
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id)
                ?? throw new NotFoundException("Product not found");

            if (!await dbContext.Categories.AnyAsync(c => c.Id == product.CategoryId))
                throw new NotFoundException("Category not found");

            // Gán từng field mới vào bản ghi cũ. EF tự biết field nào đổi để UPDATE
            existing.Name = product.Name;
            existing.Slug = product.Slug;
            existing.Brand = product.Brand;
            existing.Description = product.Description;
            existing.Price = product.Price;
            existing.Stock = product.Stock;
            existing.IsActive = product.IsActive;
            existing.CategoryId = product.CategoryId;
            existing.UpdatedAt = DateTime.UtcNow;

            // Thay toàn bộ ảnh (giống bản Nest)
            existing.Images.Clear();
            existing.Images.AddRange(product.Images);

            await dbContext.SaveChangesAsync();
            return (await GetByIdAsync(id))!;
        }

        public async Task<Product> SoftDeleteAsync(Guid id)
        {
            var product = await dbContext.Products
                .FirstOrDefaultAsync(p => p.Id == id)
                ?? throw new NotFoundException("Product not found");

            // Xóa mềm: chỉ ẩn sản phẩm, KHÔNG xóa dòng trong DB (giữ lịch sử đơn hàng)
            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();
            return (await GetByIdAsync(id))!;
        }
    }
}