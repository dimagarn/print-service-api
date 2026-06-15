namespace PrintServiceApi.Models
{
    public class OrderFile
    {
        public int Id { get; set; }
        public int OrderItemId { get; set; }
        public required string FileName { get; set; }
        public required string FilePath { get; set; }
        public DateTime UploadDate { get; set; } = DateTime.UtcNow;
        public User User { get; set; }
        public OrderItem OrderItem { get; set; }
    }
}
