using EcommerceApp.Data;
using EcommerceApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApp.Services
{
    public class ProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllProducts()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product?> GetProductById(int id)
        {
            return await _context.Products.FindAsync(id);
        }

        public async Task AddProduct(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }

        /// <param name="product">Form data (name, price, description). Not attached to context.</param>
        /// <param name="newImageUrl">If set, use this as ImageUrl; if null, keep existing ImageUrl.</param>
        public async Task UpdateProduct(Product product, string? newImageUrl = null)
        {
            var existing = await _context.Products.FindAsync(product.Id);
            if (existing == null) return;
            existing.Name = product.Name;
            existing.Price = product.Price;
            existing.Description = product.Description;
            existing.ImageUrl = newImageUrl ?? existing.ImageUrl;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }
    }
}