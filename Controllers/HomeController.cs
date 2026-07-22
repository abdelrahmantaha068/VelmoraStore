using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Velmora.Models;
using Velmora.Service;
using Velmora.ViewModels;

namespace Velmora.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService _productService;

        public HomeController(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllProductsAsync();

            return View(products);
        }
    }
}
