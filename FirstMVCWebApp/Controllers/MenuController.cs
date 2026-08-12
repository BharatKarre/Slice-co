using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FirstMVCWebApp.Controllers
{
    [Authorize]
    public class MenuController : Controller
    {
        public IActionResult Menu()
        {
            return View();
        }
    }
}
