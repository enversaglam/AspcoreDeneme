using Microsoft.AspNetCore.Mvc;

namespace web.Controllers
{
    public class ProductController : Controller
    {
        // GET: ProductController
        public IActionResult list()
        {
            return View();
        }

    }
}
