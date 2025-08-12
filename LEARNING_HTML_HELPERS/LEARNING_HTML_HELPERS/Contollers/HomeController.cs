using Microsoft.AspNetCore.Mvc;

namespace LEARNING_HTML_HELPERS.Contollers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
