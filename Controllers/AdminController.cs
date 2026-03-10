using System.Threading.Tasks;
using EcommerceApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ProductService _productService;

        public AdminController(ProductService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Products()
        {
            var products = await _productService.GetAllProducts();
            return View(products);
        }
    }
}

