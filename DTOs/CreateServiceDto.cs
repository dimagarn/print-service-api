namespace PrintServiceApi.DTOs
{
    public class CreateServiceDto
    {
        public required string Name { get; set; }
        public required decimal Price { get; set; }
    }
}
