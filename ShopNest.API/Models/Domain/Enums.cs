namespace ShopNest.API.Models.Domain
{
    public enum UserRole { CUSTOMER, ADMIN }
    public enum OrderStatus { PENDING, PAID, SHIPPED, CANCELLED }
    public enum PaymentStatus { PENDING, PAID, FAILED }
}