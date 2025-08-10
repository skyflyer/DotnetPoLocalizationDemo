using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;


namespace PoLocalizationDemo.Lib.Controllers
{
    public class DemoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
