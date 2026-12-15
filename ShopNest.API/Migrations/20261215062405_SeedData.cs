using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ShopNest.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_order_items_products_product_id",
                table: "order_items");

            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "id", "description", "name", "slug" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), "Latest smartphones", "Phones", "phones" },
                    { new Guid("10000000-0000-0000-0000-000000000002"), "Laptops for study and work", "Laptops", "laptops" },
                    { new Guid("10000000-0000-0000-0000-000000000003"), "Headphones, chargers, and keyboards", "Accessories", "accessories" }
                });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "created_at", "email", "full_name", "password_hash", "phone", "role", "updated_at" },
                values: new object[,]
                {
                    { new Guid("a0000000-0000-0000-0000-000000000001"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "admin@shopnest.com", "ShopNest Admin", "$2a$10$uyTL/8RNnr7F3M0JxUh7redmJnHQhLftCVUt3c5UaRSRgMheq8L9i", "0900000001", "ADMIN", new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a0000000-0000-0000-0000-000000000002"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "linh@example.com", "Nguyen Khanh Linh", "$2a$10$2N1qLS8LxHqxAeGHmY2pB.fUKAmgeDvNGRlC4B1zVlt2zxHm4JTFK", "0900000002", "CUSTOMER", new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a0000000-0000-0000-0000-000000000003"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "minh@example.com", "Tran Duc Minh", "$2a$10$2N1qLS8LxHqxAeGHmY2pB.fUKAmgeDvNGRlC4B1zVlt2zxHm4JTFK", "0900000003", "CUSTOMER", new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a0000000-0000-0000-0000-000000000004"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "an@example.com", "Le Bao An", "$2a$10$2N1qLS8LxHqxAeGHmY2pB.fUKAmgeDvNGRlC4B1zVlt2zxHm4JTFK", "0900000004", "CUSTOMER", new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "carts",
                columns: new[] { "id", "created_at", "user_id" },
                values: new object[,]
                {
                    { new Guid("40000000-0000-0000-0000-000000000001"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("a0000000-0000-0000-0000-000000000002") },
                    { new Guid("40000000-0000-0000-0000-000000000002"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("a0000000-0000-0000-0000-000000000003") },
                    { new Guid("40000000-0000-0000-0000-000000000003"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("a0000000-0000-0000-0000-000000000004") }
                });

            migrationBuilder.InsertData(
                table: "products",
                columns: new[] { "id", "brand", "category_id", "created_at", "description", "is_active", "name", "price", "slug", "stock", "updated_at" },
                values: new object[,]
                {
                    { new Guid("20000000-0000-0000-0000-000000000001"), "Samsung", new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "AMOLED 120Hz smartphone with a 50MP camera and 5000mAh battery.", true, "Galaxy Nova 12", 12990000m, "galaxy-nova-12", 25, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20000000-0000-0000-0000-000000000002"), "Lenovo", new Guid("10000000-0000-0000-0000-000000000002"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Slim laptop for IT students with 16GB RAM and a 512GB SSD.", true, "ThinkBook Pro 14", 18990000m, "thinkbook-pro-14", 9, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20000000-0000-0000-0000-000000000003"), "Apple", new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Premium smartphone with a fast chip, strong camera, and rich ecosystem.", true, "iPhone Air 15", 21990000m, "iphone-air-15", 12, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20000000-0000-0000-0000-000000000004"), "Google", new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "AI-first Android phone with clean software and dependable night photos.", true, "Pixel Vision 8", 16990000m, "pixel-vision-8", 18, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20000000-0000-0000-0000-000000000005"), "Xiaomi", new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Value smartphone with fast charging, large display, and smooth performance.", true, "Xiaomi Redmi Turbo", 7490000m, "xiaomi-redmi-turbo", 34, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20000000-0000-0000-0000-000000000006"), "Oppo", new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Slim phone focused on portrait photography and long battery life.", true, "Oppo Reno Glow", 8990000m, "oppo-reno-glow", 21, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20000000-0000-0000-0000-000000000007"), "Asus", new Guid("10000000-0000-0000-0000-000000000002"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Creator laptop with a sharp display and stable performance.", true, "ZenBook Studio 15", 24990000m, "zenbook-studio-15", 7, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20000000-0000-0000-0000-000000000008"), "Apple", new Guid("10000000-0000-0000-0000-000000000002"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Lightweight laptop with all-day battery life and a quiet fanless design.", true, "MacBook Air M3 13", 27990000m, "macbook-air-m3-13", 11, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20000000-0000-0000-0000-000000000009"), "Dell", new Guid("10000000-0000-0000-0000-000000000002"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Compact premium ultrabook with a bright display and strong build quality.", true, "Dell XPS 13 Plus", 32990000m, "dell-xps-13-plus", 8, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20000000-0000-0000-0000-000000000010"), "Asus", new Guid("10000000-0000-0000-0000-000000000002"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Gaming laptop with high-refresh display, RGB keyboard, and RTX graphics.", true, "ROG Strix G16", 38990000m, "rog-strix-g16", 5, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20000000-0000-0000-0000-000000000011"), "SoundMax", new Guid("10000000-0000-0000-0000-000000000003"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Bluetooth earbuds with noise reduction and a compact charging case.", true, "AirBuds Lite", 990000m, "airbuds-lite", 48, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20000000-0000-0000-0000-000000000012"), "KeyLab", new Guid("10000000-0000-0000-0000-000000000003"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "TKL mechanical keyboard with hot-swap switches, white LED, and USB-C.", true, "MechKey K87", 1590000m, "mechkey-k87", 6, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20000000-0000-0000-0000-000000000013"), "SoundMax", new Guid("10000000-0000-0000-0000-000000000003"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Over-ear headphones with soft cushions and deep bass for focused work.", true, "Studio Headphones Pro", 2490000m, "studio-headphones-pro", 19, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20000000-0000-0000-0000-000000000014"), "LogiTech", new Guid("10000000-0000-0000-0000-000000000003"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Wireless ergonomic mouse with silent clicks and adjustable DPI.", true, "Ergo Mouse M2", 690000m, "ergo-mouse-m2", 42, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20000000-0000-0000-0000-000000000015"), "Anker", new Guid("10000000-0000-0000-0000-000000000003"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Compact fast charger for phones, tablets, and ultrabooks.", true, "USB-C GaN Charger 65W", 890000m, "usb-c-gan-charger-65w", 30, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20000000-0000-0000-0000-000000000016"), "AverMedia", new Guid("10000000-0000-0000-0000-000000000003"), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Sharp webcam with autofocus and clear video calls for hybrid work.", true, "4K Webcam ClearView", 1790000m, "4k-webcam-clearview", 14, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "product_images",
                columns: new[] { "id", "is_primary", "product_id", "url" },
                values: new object[,]
                {
                    { new Guid("30000000-0000-0000-0000-000000000001"), true, new Guid("20000000-0000-0000-0000-000000000001"), "https://images.unsplash.com/photo-1592899677977-9c10ca588bbd?auto=format&fit=crop&w=900&q=80" },
                    { new Guid("30000000-0000-0000-0000-000000000002"), true, new Guid("20000000-0000-0000-0000-000000000002"), "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?auto=format&fit=crop&w=900&q=80" },
                    { new Guid("30000000-0000-0000-0000-000000000003"), true, new Guid("20000000-0000-0000-0000-000000000003"), "https://images.unsplash.com/photo-1510557880182-3d4d3cba35a5?auto=format&fit=crop&w=900&q=80" },
                    { new Guid("30000000-0000-0000-0000-000000000004"), true, new Guid("20000000-0000-0000-0000-000000000004"), "https://images.unsplash.com/photo-1611791484670-ce19b801d192?auto=format&fit=crop&w=900&q=80" },
                    { new Guid("30000000-0000-0000-0000-000000000005"), true, new Guid("20000000-0000-0000-0000-000000000005"), "https://images.unsplash.com/photo-1601784551446-20c9e07cdbdb?auto=format&fit=crop&w=900&q=80" },
                    { new Guid("30000000-0000-0000-0000-000000000006"), true, new Guid("20000000-0000-0000-0000-000000000006"), "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?auto=format&fit=crop&w=900&q=80" },
                    { new Guid("30000000-0000-0000-0000-000000000007"), true, new Guid("20000000-0000-0000-0000-000000000007"), "https://images.unsplash.com/photo-1541807084-5c52b6b3adef?auto=format&fit=crop&w=900&q=80" },
                    { new Guid("30000000-0000-0000-0000-000000000008"), true, new Guid("20000000-0000-0000-0000-000000000008"), "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?auto=format&fit=crop&w=900&q=80" },
                    { new Guid("30000000-0000-0000-0000-000000000009"), true, new Guid("20000000-0000-0000-0000-000000000009"), "https://images.unsplash.com/photo-1593642632823-8f785ba67e45?auto=format&fit=crop&w=900&q=80" },
                    { new Guid("30000000-0000-0000-0000-000000000010"), true, new Guid("20000000-0000-0000-0000-000000000010"), "https://images.unsplash.com/photo-1603302576837-37561b2e2302?auto=format&fit=crop&w=900&q=80" },
                    { new Guid("30000000-0000-0000-0000-000000000011"), true, new Guid("20000000-0000-0000-0000-000000000011"), "https://images.unsplash.com/photo-1606220945770-b5b6c2c55bf1?auto=format&fit=crop&w=900&q=80" },
                    { new Guid("30000000-0000-0000-0000-000000000012"), true, new Guid("20000000-0000-0000-0000-000000000012"), "https://images.unsplash.com/photo-1587829741301-dc798b83add3?auto=format&fit=crop&w=900&q=80" },
                    { new Guid("30000000-0000-0000-0000-000000000013"), true, new Guid("20000000-0000-0000-0000-000000000013"), "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?auto=format&fit=crop&w=900&q=80" },
                    { new Guid("30000000-0000-0000-0000-000000000014"), true, new Guid("20000000-0000-0000-0000-000000000014"), "https://images.unsplash.com/photo-1527814050087-3793815479db?auto=format&fit=crop&w=900&q=80" },
                    { new Guid("30000000-0000-0000-0000-000000000015"), true, new Guid("20000000-0000-0000-0000-000000000015"), "https://images.unsplash.com/photo-1621972750749-0fbb1abb7736?auto=format&fit=crop&w=900&q=80" },
                    { new Guid("30000000-0000-0000-0000-000000000016"), true, new Guid("20000000-0000-0000-0000-000000000016"), "https://images.unsplash.com/photo-1587826080692-f439cd0b70da?auto=format&fit=crop&w=900&q=80" }
                });

            migrationBuilder.AddForeignKey(
                name: "fk_order_items_products_product_id",
                table: "order_items",
                column: "product_id",
                principalTable: "products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_order_items_products_product_id",
                table: "order_items");

            migrationBuilder.DeleteData(
                table: "carts",
                keyColumn: "id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "carts",
                keyColumn: "id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "carts",
                keyColumn: "id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "product_images",
                keyColumn: "id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "product_images",
                keyColumn: "id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "product_images",
                keyColumn: "id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "product_images",
                keyColumn: "id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "product_images",
                keyColumn: "id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "product_images",
                keyColumn: "id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "product_images",
                keyColumn: "id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "product_images",
                keyColumn: "id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000008"));

            migrationBuilder.DeleteData(
                table: "product_images",
                keyColumn: "id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000009"));

            migrationBuilder.DeleteData(
                table: "product_images",
                keyColumn: "id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000010"));

            migrationBuilder.DeleteData(
                table: "product_images",
                keyColumn: "id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000011"));

            migrationBuilder.DeleteData(
                table: "product_images",
                keyColumn: "id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000012"));

            migrationBuilder.DeleteData(
                table: "product_images",
                keyColumn: "id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000013"));

            migrationBuilder.DeleteData(
                table: "product_images",
                keyColumn: "id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000014"));

            migrationBuilder.DeleteData(
                table: "product_images",
                keyColumn: "id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000015"));

            migrationBuilder.DeleteData(
                table: "product_images",
                keyColumn: "id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000016"));

            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "id",
                keyValue: new Guid("a0000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000008"));

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000009"));

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000010"));

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000011"));

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000012"));

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000013"));

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000014"));

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000015"));

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000016"));

            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "id",
                keyValue: new Guid("a0000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "id",
                keyValue: new Guid("a0000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "id",
                keyValue: new Guid("a0000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000003"));

            migrationBuilder.AddForeignKey(
                name: "fk_order_items_products_product_id",
                table: "order_items",
                column: "product_id",
                principalTable: "products",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
