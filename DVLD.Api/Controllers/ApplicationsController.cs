using Microsoft.AspNetCore.Mvc;

namespace DVLD.Api.Controllers
{
    public class ApplicationsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
