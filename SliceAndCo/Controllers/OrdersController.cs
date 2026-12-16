using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SliceAndCo.Dtos;
using SliceAndCo.Services;

namespace SliceAndCo.Controllers
{
    [Authorize]
    public class OrdersController(OrderService _orders) : Controller
    {
        [Authorize(Roles = "Admin")]
        public IActionResult Orders()
        {
            return View(_orders.GetAdminOrders());
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var result = await _orders.UpdateStatusAsync(id, status);
            if (!result.Ok || result.Order is null)
            {
                return BadRequest(new { message = result.Error ?? "The order status could not be updated." });
            }

            return Json(new
            {
                ok = true,
                order = new
                {
                    id = result.Order.id,
                    status = result.Order.Status,
                    statusClass = result.Order.StatusClass,
                    paymentStatus = result.Order.PaymentStatus,
                    paymentStatusClass = result.Order.PaymentStatusClass
                },
                stats = _orders.GetAdminOrders().Stats
            });
        }

        [Authorize]
        public IActionResult MyOrders()
        {
            if (!TryGetUserId(out var userId))
            {
                return Forbid();
            }

            ViewBag.SuccessMessage = TempData["OrderSuccess"];
            ViewBag.ErrorMessage = TempData["OrderError"];
            return View(_orders.GetCustomerOrders(userId));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(PlaceOrderDto dto)
        {
            if (!TryGetUserId(out var userId))
            {
                return Unauthorized(new { message = "Sign in again to place your order." });
            }

            if (!ModelState.IsValid)
            {
                var message = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault();
                return BadRequest(new { message = message ?? "Check your delivery details and try again." });
            }

            List<CartItemRequestDto>? cart;
            try
            {
                cart = JsonSerializer.Deserialize<List<CartItemRequestDto>>(
                    dto.CartJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (JsonException)
            {
                return BadRequest(new { message = "Your cart could not be read. Please refresh and try again." });
            }

            if (cart is null || cart.Count == 0)
            {
                return BadRequest(new { message = "Your cart is empty." });
            }

            var (order, error) = await _orders.CreateOrderAsync(userId, dto, cart);
            if (order is null)
            {
                return BadRequest(new { message = error ?? "The order could not be placed." });
            }

            TempData["OrderSuccess"] = $"Order {order.OrderNumber} placed successfully. We are firing up the oven!";
            return Json(new
            {
                ok = true,
                orderNumber = order.OrderNumber,
                redirectUrl = Url.Action(nameof(MyOrders), "Orders")
            });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(int id)
        {
            if (!TryGetUserId(out var userId))
            {
                return Forbid();
            }

            var (ok, error) = await _orders.CancelCustomerOrderAsync(id, userId);
            TempData[ok ? "OrderSuccess" : "OrderError"] = ok
                ? "Your order has been cancelled."
                : error ?? "The order could not be cancelled.";

            return RedirectToAction(nameof(MyOrders));
        }

        private bool TryGetUserId(out int userId)
        {
            return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
        }
    }
}
