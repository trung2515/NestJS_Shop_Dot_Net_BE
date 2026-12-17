using Microsoft.EntityFrameworkCore;
using ShopNest.API.Data;
using ShopNest.API.Exceptions;
using ShopNest.API.Models.Domain;

namespace ShopNest.API.Repositories
{
    public class SQLUserRepository : IUserRepository
    {
        private readonly ShopNestDbContext dbContext;

        public SQLUserRepository(ShopNestDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            var normalized = email.Trim().ToLower();
            return await dbContext.Users.FirstOrDefaultAsync(u => u.Email == normalized);
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await dbContext.Users.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User> CreateAsync(User user)
        {
            user.Email = user.Email.Trim().ToLower();

            if (await dbContext.Users.AnyAsync(u => u.Email == user.Email))
                throw new ConflictException("Email already exists");

            // EF sinh Guid cho user.Id ngay lúc AddAsync, nên dòng dưới dùng được user.Id
            await dbContext.Users.AddAsync(user);
            await dbContext.Carts.AddAsync(new Cart { UserId = user.Id });

            // 1 lần SaveChanges = 1 transaction: lưu cả user lẫn cart, hoặc không lưu gì
            await dbContext.SaveChangesAsync();
            return user;
        }
    }
}
