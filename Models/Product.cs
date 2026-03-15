namespace EcommerceApp.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public decimal Price { get; set; }

        public string? Description { get; set; }

        /// <summary>Optional image path (e.g. /images/products/xyz.jpg). Null for products without an image.</summary>
        public string? ImageUrl { get; set; }
    }
}