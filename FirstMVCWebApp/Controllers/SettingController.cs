using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FirstMVCWebApp.Controllers
{
    [Authorize]
    public class SettingController : Controller
    {
        public IActionResult Setting()
        {
            return View();
        }
    }
}
