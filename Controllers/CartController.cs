using System.Threading.Tasks;
using EcommerceApp.Models;
using EcommerceApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApp.Controllers
{
    public class CartController : Controller
    {
        private readonly CartService _cartService;

        public CartController(CartService cartService)
        {
            _cartService = cartService;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _cartService.GetCartItems();
            var model = new CartViewModel
            {
                Items = items
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Add(int productId)
        {
            await _cartService.AddToCart(productId);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Remove(int id)
        {
            await _cartService.RemoveFromCart(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Clear()
        {
            await _cartService.ClearCart();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            await _cartService.Checkout();
            return RedirectToAction(nameof(CheckoutSuccess));
        }

        public IActionResult CheckoutSuccess()
        {
            return View();
        }
    }
}

