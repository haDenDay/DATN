namespace API.Domain.DTOs
{
    public class ProductDetailLiteDto
    {
        public string ProductDetailName { get; set; } = string.Empty;
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public List<string> ImageUrls { get; set; } = new();
    }
}
