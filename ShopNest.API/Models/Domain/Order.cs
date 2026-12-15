namespace ShopNest.API.Models.Domain
{
    public class Order
    {
        public Guid Id { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.PENDING;
        public decimal TotalAmount { get; set; }
        public string ShippingAddress { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public List<OrderItem> Items { get; set; } = new();

        public Payment? Payment { get; set; }
    }
}