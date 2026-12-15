namespace ShopNest.API.Models.Domain
{
    public class Payment
    {
        public Guid Id { get; set; }
        public string Provider { get; set; } = string.Empty;  
        public PaymentStatus Status { get; set; } = PaymentStatus.PENDING;
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid OrderId { get; set; }
        public Order Order { get; set; } = null!;
    }
}