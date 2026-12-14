namespace WebAPI.Models.DTOs.Products
{
    public class ProductResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int UnitInStock { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int Discount { get; set; }
    }
}