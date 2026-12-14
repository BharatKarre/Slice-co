using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SliceAndCo.Controllers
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
