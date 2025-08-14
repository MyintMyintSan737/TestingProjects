using Microsoft.AspNetCore.Mvc;

namespace ShoppingCartAPI.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
