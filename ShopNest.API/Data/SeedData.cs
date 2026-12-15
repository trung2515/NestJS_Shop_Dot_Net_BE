using Microsoft.EntityFrameworkCore;
using ShopNest.API.Models.Domain;

namespace ShopNest.API.Data
{
    public static class SeedData
    {
        private static readonly DateTime SeedDate = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc);

        private static readonly Guid PhonesId      = Guid.Parse("10000000-0000-0000-0000-000000000001");
        private static readonly Guid LaptopsId     = Guid.Parse("10000000-0000-0000-0000-000000000002");
        private static readonly Guid AccessoriesId = Guid.Parse("10000000-0000-0000-0000-000000000003");

        public static void Seed(ModelBuilder modelBuilder)
        {
            // 1. Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = PhonesId, Name = "Phones", Slug = "phones", Description = "Latest smartphones" },
                new Category { Id = LaptopsId, Name = "Laptops", Slug = "laptops", Description = "Laptops for study and work" },
                new Category { Id = AccessoriesId, Name = "Accessories", Slug = "accessories", Description = "Headphones, chargers, and keyboards" }
            );

            // 2. Products
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000001"),
                    Name = "Galaxy Nova 12", Slug = "galaxy-nova-12", Brand = "Samsung",
                    Description = "AMOLED 120Hz smartphone with a 50MP camera and 5000mAh battery.",
                    Price = 12990000, Stock = 25, CategoryId = PhonesId,
                    CreatedAt = SeedDate, UpdatedAt = SeedDate
                },
                new Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000002"),
                    Name = "ThinkBook Pro 14", Slug = "thinkbook-pro-14", Brand = "Lenovo",
                    Description = "Slim laptop for IT students with 16GB RAM and a 512GB SSD.",
                    Price = 18990000, Stock = 9, CategoryId = LaptopsId,
                    CreatedAt = SeedDate, UpdatedAt = SeedDate
                },
                new Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000003"),
                    Name = "iPhone Air 15", Slug = "iphone-air-15", Brand = "Apple",
                    Description = "Premium smartphone with a fast chip, strong camera, and rich ecosystem.",
                    Price = 21990000, Stock = 12, CategoryId = PhonesId,
                    CreatedAt = SeedDate, UpdatedAt = SeedDate
                },
                new Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000004"),
                    Name = "Pixel Vision 8", Slug = "pixel-vision-8", Brand = "Google",
                    Description = "AI-first Android phone with clean software and dependable night photos.",
                    Price = 16990000, Stock = 18, CategoryId = PhonesId,
                    CreatedAt = SeedDate, UpdatedAt = SeedDate
                },
                new Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000005"),
                    Name = "Xiaomi Redmi Turbo", Slug = "xiaomi-redmi-turbo", Brand = "Xiaomi",
                    Description = "Value smartphone with fast charging, large display, and smooth performance.",
                    Price = 7490000, Stock = 34, CategoryId = PhonesId,
                    CreatedAt = SeedDate, UpdatedAt = SeedDate
                },
                new Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000006"),
                    Name = "Oppo Reno Glow", Slug = "oppo-reno-glow", Brand = "Oppo",
                    Description = "Slim phone focused on portrait photography and long battery life.",
                    Price = 8990000, Stock = 21, CategoryId = PhonesId,
                    CreatedAt = SeedDate, UpdatedAt = SeedDate
                },
                new Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000007"),
                    Name = "ZenBook Studio 15", Slug = "zenbook-studio-15", Brand = "Asus",
                    Description = "Creator laptop with a sharp display and stable performance.",
                    Price = 24990000, Stock = 7, CategoryId = LaptopsId,
                    CreatedAt = SeedDate, UpdatedAt = SeedDate
                },
                new Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000008"),
                    Name = "MacBook Air M3 13", Slug = "macbook-air-m3-13", Brand = "Apple",
                    Description = "Lightweight laptop with all-day battery life and a quiet fanless design.",
                    Price = 27990000, Stock = 11, CategoryId = LaptopsId,
                    CreatedAt = SeedDate, UpdatedAt = SeedDate
                },
                new Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000009"),
                    Name = "Dell XPS 13 Plus", Slug = "dell-xps-13-plus", Brand = "Dell",
                    Description = "Compact premium ultrabook with a bright display and strong build quality.",
                    Price = 32990000, Stock = 8, CategoryId = LaptopsId,
                    CreatedAt = SeedDate, UpdatedAt = SeedDate
                },
                new Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000010"),
                    Name = "ROG Strix G16", Slug = "rog-strix-g16", Brand = "Asus",
                    Description = "Gaming laptop with high-refresh display, RGB keyboard, and RTX graphics.",
                    Price = 38990000, Stock = 5, CategoryId = LaptopsId,
                    CreatedAt = SeedDate, UpdatedAt = SeedDate
                },
                new Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000011"),
                    Name = "AirBuds Lite", Slug = "airbuds-lite", Brand = "SoundMax",
                    Description = "Bluetooth earbuds with noise reduction and a compact charging case.",
                    Price = 990000, Stock = 48, CategoryId = AccessoriesId,
                    CreatedAt = SeedDate, UpdatedAt = SeedDate
                },
                new Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000012"),
                    Name = "MechKey K87", Slug = "mechkey-k87", Brand = "KeyLab",
                    Description = "TKL mechanical keyboard with hot-swap switches, white LED, and USB-C.",
                    Price = 1590000, Stock = 6, CategoryId = AccessoriesId,
                    CreatedAt = SeedDate, UpdatedAt = SeedDate
                },
                new Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000013"),
                    Name = "Studio Headphones Pro", Slug = "studio-headphones-pro", Brand = "SoundMax",
                    Description = "Over-ear headphones with soft cushions and deep bass for focused work.",
                    Price = 2490000, Stock = 19, CategoryId = AccessoriesId,
                    CreatedAt = SeedDate, UpdatedAt = SeedDate
                },
                new Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000014"),
                    Name = "Ergo Mouse M2", Slug = "ergo-mouse-m2", Brand = "LogiTech",
                    Description = "Wireless ergonomic mouse with silent clicks and adjustable DPI.",
                    Price = 690000, Stock = 42, CategoryId = AccessoriesId,
                    CreatedAt = SeedDate, UpdatedAt = SeedDate
                },
                new Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000015"),
                    Name = "USB-C GaN Charger 65W", Slug = "usb-c-gan-charger-65w", Brand = "Anker",
                    Description = "Compact fast charger for phones, tablets, and ultrabooks.",
                    Price = 890000, Stock = 30, CategoryId = AccessoriesId,
                    CreatedAt = SeedDate, UpdatedAt = SeedDate
                },
                new Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000016"),
                    Name = "4K Webcam ClearView", Slug = "4k-webcam-clearview", Brand = "AverMedia",
                    Description = "Sharp webcam with autofocus and clear video calls for hybrid work.",
                    Price = 1790000, Stock = 14, CategoryId = AccessoriesId,
                    CreatedAt = SeedDate, UpdatedAt = SeedDate
                }
            );

            // 3. Product images
            modelBuilder.Entity<ProductImage>().HasData(
                new ProductImage { Id = Guid.Parse("30000000-0000-0000-0000-000000000001"), ProductId = Guid.Parse("20000000-0000-0000-0000-000000000001"), IsPrimary = true,
                    Url = "https://images.unsplash.com/photo-1592899677977-9c10ca588bbd?auto=format&fit=crop&w=900&q=80" },
                new ProductImage { Id = Guid.Parse("30000000-0000-0000-0000-000000000002"), ProductId = Guid.Parse("20000000-0000-0000-0000-000000000002"), IsPrimary = true,
                    Url = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?auto=format&fit=crop&w=900&q=80" },
                new ProductImage { Id = Guid.Parse("30000000-0000-0000-0000-000000000003"), ProductId = Guid.Parse("20000000-0000-0000-0000-000000000003"), IsPrimary = true,
                    Url = "https://images.unsplash.com/photo-1510557880182-3d4d3cba35a5?auto=format&fit=crop&w=900&q=80" },
                new ProductImage { Id = Guid.Parse("30000000-0000-0000-0000-000000000004"), ProductId = Guid.Parse("20000000-0000-0000-0000-000000000004"), IsPrimary = true,
                    Url = "https://images.unsplash.com/photo-1611791484670-ce19b801d192?auto=format&fit=crop&w=900&q=80" },
                new ProductImage { Id = Guid.Parse("30000000-0000-0000-0000-000000000005"), ProductId = Guid.Parse("20000000-0000-0000-0000-000000000005"), IsPrimary = true,
                    Url = "https://images.unsplash.com/photo-1601784551446-20c9e07cdbdb?auto=format&fit=crop&w=900&q=80" },
                new ProductImage { Id = Guid.Parse("30000000-0000-0000-0000-000000000006"), ProductId = Guid.Parse("20000000-0000-0000-0000-000000000006"), IsPrimary = true,
                    Url = "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?auto=format&fit=crop&w=900&q=80" },
                new ProductImage { Id = Guid.Parse("30000000-0000-0000-0000-000000000007"), ProductId = Guid.Parse("20000000-0000-0000-0000-000000000007"), IsPrimary = true,
                    Url = "https://images.unsplash.com/photo-1541807084-5c52b6b3adef?auto=format&fit=crop&w=900&q=80" },
                new ProductImage { Id = Guid.Parse("30000000-0000-0000-0000-000000000008"), ProductId = Guid.Parse("20000000-0000-0000-0000-000000000008"), IsPrimary = true,
                    Url = "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?auto=format&fit=crop&w=900&q=80" },
                new ProductImage { Id = Guid.Parse("30000000-0000-0000-0000-000000000009"), ProductId = Guid.Parse("20000000-0000-0000-0000-000000000009"), IsPrimary = true,
                    Url = "https://images.unsplash.com/photo-1593642632823-8f785ba67e45?auto=format&fit=crop&w=900&q=80" },
                new ProductImage { Id = Guid.Parse("30000000-0000-0000-0000-000000000010"), ProductId = Guid.Parse("20000000-0000-0000-0000-000000000010"), IsPrimary = true,
                    Url = "https://images.unsplash.com/photo-1603302576837-37561b2e2302?auto=format&fit=crop&w=900&q=80" },
                new ProductImage { Id = Guid.Parse("30000000-0000-0000-0000-000000000011"), ProductId = Guid.Parse("20000000-0000-0000-0000-000000000011"), IsPrimary = true,
                    Url = "https://images.unsplash.com/photo-1606220945770-b5b6c2c55bf1?auto=format&fit=crop&w=900&q=80" },
                new ProductImage { Id = Guid.Parse("30000000-0000-0000-0000-000000000012"), ProductId = Guid.Parse("20000000-0000-0000-0000-000000000012"), IsPrimary = true,
                    Url = "https://images.unsplash.com/photo-1587829741301-dc798b83add3?auto=format&fit=crop&w=900&q=80" },
                new ProductImage { Id = Guid.Parse("30000000-0000-0000-0000-000000000013"), ProductId = Guid.Parse("20000000-0000-0000-0000-000000000013"), IsPrimary = true,
                    Url = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?auto=format&fit=crop&w=900&q=80" },
                new ProductImage { Id = Guid.Parse("30000000-0000-0000-0000-000000000014"), ProductId = Guid.Parse("20000000-0000-0000-0000-000000000014"), IsPrimary = true,
                    Url = "https://images.unsplash.com/photo-1527814050087-3793815479db?auto=format&fit=crop&w=900&q=80" },
                new ProductImage { Id = Guid.Parse("30000000-0000-0000-0000-000000000015"), ProductId = Guid.Parse("20000000-0000-0000-0000-000000000015"), IsPrimary = true,
                    Url = "https://images.unsplash.com/photo-1621972750749-0fbb1abb7736?auto=format&fit=crop&w=900&q=80" },
                new ProductImage { Id = Guid.Parse("30000000-0000-0000-0000-000000000016"), ProductId = Guid.Parse("20000000-0000-0000-0000-000000000016"), IsPrimary = true,
                    Url = "https://images.unsplash.com/photo-1587826080692-f439cd0b70da?auto=format&fit=crop&w=900&q=80" }
            );

            // 4. Users. PasswordHash là BCrypt đã băm sẵn:
            //    admin = "Admin123!", các customer = "Customer123!"
            const string adminHash    = "$2a$10$uyTL/8RNnr7F3M0JxUh7redmJnHQhLftCVUt3c5UaRSRgMheq8L9i";
            const string customerHash = "$2a$10$2N1qLS8LxHqxAeGHmY2pB.fUKAmgeDvNGRlC4B1zVlt2zxHm4JTFK";

            var adminId = Guid.Parse("a0000000-0000-0000-0000-000000000001");
            var linhId  = Guid.Parse("a0000000-0000-0000-0000-000000000002");
            var minhId  = Guid.Parse("a0000000-0000-0000-0000-000000000003");
            var anId    = Guid.Parse("a0000000-0000-0000-0000-000000000004");

            modelBuilder.Entity<User>().HasData(
                new User { Id = adminId, FullName = "ShopNest Admin", Email = "admin@shopnest.com", PasswordHash = adminHash,
                           Role = UserRole.ADMIN, Phone = "0900000001", CreatedAt = SeedDate, UpdatedAt = SeedDate },
                new User { Id = linhId, FullName = "Nguyen Khanh Linh", Email = "linh@example.com", PasswordHash = customerHash,
                           Role = UserRole.CUSTOMER, Phone = "0900000002", CreatedAt = SeedDate, UpdatedAt = SeedDate },
                new User { Id = minhId, FullName = "Tran Duc Minh", Email = "minh@example.com", PasswordHash = customerHash,
                           Role = UserRole.CUSTOMER, Phone = "0900000003", CreatedAt = SeedDate, UpdatedAt = SeedDate },
                new User { Id = anId, FullName = "Le Bao An", Email = "an@example.com", PasswordHash = customerHash,
                           Role = UserRole.CUSTOMER, Phone = "0900000004", CreatedAt = SeedDate, UpdatedAt = SeedDate }
            );

            // 5. Mỗi customer có sẵn 1 giỏ hàng
            modelBuilder.Entity<Cart>().HasData(
                new Cart { Id = Guid.Parse("40000000-0000-0000-0000-000000000001"), UserId = linhId, CreatedAt = SeedDate },
                new Cart { Id = Guid.Parse("40000000-0000-0000-0000-000000000002"), UserId = minhId, CreatedAt = SeedDate },
                new Cart { Id = Guid.Parse("40000000-0000-0000-0000-000000000003"), UserId = anId,   CreatedAt = SeedDate }
            );
        }
    }
}
