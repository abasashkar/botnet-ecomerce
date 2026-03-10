using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EcommerceApp.Data;
using EcommerceApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApp.Services
{
    public class CartService
    {
        private readonly AppDbContext _context;

        public CartService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CartItem>> GetCartItems()
        {
            return await _context.CartItems
                .Include(c => c.Product)
                .ToListAsync();
        }

        public async Task AddToCart(int productId)
        {
            var item = await _context.CartItems
                .FirstOrDefaultAsync(c => c.ProductId == productId);

            if (item != null)
            {
                item.Quantity++;
            }
            else
            {
                var cartItem = new CartItem
                {
                    ProductId = productId,
                    Quantity = 1
                };

                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();
        }

        public async Task RemoveFromCart(int id)
        {
            var item = await _context.CartItems.FindAsync(id);

            if (item != null)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        public async Task ClearCart()
        {
            var items = await _context.CartItems.ToListAsync();
            if (items.Count == 0)
            {
                return;
            }

            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();
        }

        public async Task<Order?> Checkout(string userId = "guest")
        {
            var items = await _context.CartItems
                .Include(c => c.Product)
                .ToListAsync();

            if (items.Count == 0)
            {
                return null;
            }

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow
            };

            _context.Orders.Add(order);
            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();

            return order;
        }
    }
}