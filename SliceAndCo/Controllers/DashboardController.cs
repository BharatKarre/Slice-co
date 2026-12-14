using SliceAndCo.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SliceAndCo.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        public IActionResult Home()
        {
            ViewBag.SuccessMessage = TempData["LoginSuccess"];  //Controller -> ViewBag -> View
            return View();
        }
        public IActionResult Landing(UserDto userDto)
        {
            ViewBag.SuccessMessage = TempData["LoginSuccess"];  //Controller -> ViewBag -> View
            return View(userDto);
        }
    }
}
