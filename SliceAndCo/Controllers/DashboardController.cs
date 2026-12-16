using SliceAndCo.Data;
using SliceAndCo.Dtos;
using SliceAndCo.Models;
using SliceAndCo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace SliceAndCo.Controllers
{
    [Authorize]
    public class DashboardController(MenuCatalogService _catalog, OrderService _orders, AppDbContext _context) : Controller
    {
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Home()
        {
            ViewBag.SuccessMessage = TempData["LoginSuccess"];  //Controller -> ViewBag -> View
            var dashboard = await _orders.GetDashboardAsync();
            return View(dashboard);
        }

        public async Task<IActionResult> Landing(int id)
        {
            ViewBag.SuccessMessage = TempData["LoginSuccess"];  //Controller -> ViewBag -> View

            if (id <= 0 && int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var claimId))
            {
                id = claimId;
            }

            var user = await _context.Users
                .Where(u => u.id == id)
                .Select(u => new UserDto
                {
                    id = u.id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    UserName = u.UserName,
                    Email = u.Email,
                    Phone = u.Phone,
                    Admin = u.Admin,
                    Active = u.Active
                })
                .FirstOrDefaultAsync();

            var latestOrder = user is null ? null : _orders.GetLatestOrder(user.id);

            var menu = _catalog.Build(includeUnavailable: false);

            var features = await _context.LandingFeatures
                .AsNoTracking()
                .Where(f => f.Active)
                .OrderBy(f => f.DisplayOrder)
                .ThenBy(f => f.id)
                .Select(f => new LandingFeatureDto
                {
                    Icon = f.Icon,
                    Title = f.Title,
                    Description = f.Description
                })
                .ToListAsync();

            var completedOrders = await _context.Orders
                .AsNoTracking()
                .Where(o => o.Status == OrderStatuses.Completed && o.CompletedAt != null)
                .Select(o => new { o.CreatedAt, CompletedAt = o.CompletedAt!.Value })
                .ToListAsync();

            int? averageDeliveryMinutes = completedOrders.Count > 0
                ? Math.Max(1, (int)Math.Round(completedOrders.Average(o =>
                    Math.Max(0, (o.CompletedAt - o.CreatedAt).TotalMinutes))))
                : null;

            var address = await _context.Addresses
                .Where(a => a.UserId == id && a.Active)
                .OrderByDescending(a => a.UpdatedAt)
                .FirstOrDefaultAsync();

            var defaultAddress = address is null
                ? null
                : string.Join(", ", new[]
                    {
                        address.Address1,
                        address.Address2,
                        address.City,
                        address.ZipCode > 0 ? address.ZipCode.ToString() : null
                    }
                    .Where(part => !string.IsNullOrWhiteSpace(part)));

            return View(new LandingViewModel
            {
                User = user,
                Menu = menu,
                LatestOrder = latestOrder,
                DefaultAddress = defaultAddress,
                Features = features,
                OrdersDelivered = completedOrders.Count,
                AverageDeliveryMinutes = averageDeliveryMinutes,
                MenuItemCount = menu.Items.Count,
                DeliveryFee = OrderService.DeliveryFee
            });
        }
    }
}
