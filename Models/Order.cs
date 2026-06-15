namespace PrintServiceApi.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public List<OrderItem> OrderItems { get; set; } = new();
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = "Pending";
        public required string ShippingAddress { get; set; }
    }
}
