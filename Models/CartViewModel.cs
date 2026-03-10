using System.Collections.Generic;
using System.Linq;

namespace EcommerceApp.Models
{
    public class CartViewModel
    {
        public List<CartItem> Items { get; set; } = new();

        public decimal Total =>
            Items.Sum(i => (i.Product?.Price ?? 0) * i.Quantity);
    }
}

