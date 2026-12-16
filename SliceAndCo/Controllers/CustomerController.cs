using SliceAndCo.Data;
using SliceAndCo.Dtos;
using SliceAndCo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace SliceAndCo.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CustomerController(AppDbContext _context) : Controller
    {
        public IActionResult Customer()
        {
            ViewBag.CustomerToast = TempData["CustomerToast"];
            ViewBag.CustomerError = TempData["CustomerError"];

            var userList = _context.Users.AsNoTracking()
                .Where(u => !u.Admin)
                .ToList();
            var addressByUser = _context.Addresses.AsNoTracking()
                .Where(a => a.Active)
                .GroupBy(a => a.UserId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(a => a.UpdatedAt).First());

            var orderByUser = _context.Orders.AsNoTracking()
                .Where(o => o.Status != OrderStatuses.Cancelled)
                .GroupBy(o => o.UserId)
                .Select(g => new
                {
                    UserId = g.Key,
                    TotalOrders = g.Count(),
                    TotalSpent = g.Sum(o => o.Total),
                    LastOrdered = g.Max(o => o.CreatedAt)
                })
                .ToDictionary(x => x.UserId);

            var customerList = new CustomerDto();

            foreach (var user in userList)
            {
                addressByUser.TryGetValue(user.id, out var address);
                var addressText = "No address on file";

                if (address is not null)
                {
                    var parts = new[] { address.Address1, address.Address2, address.City }
                        .Where(part => !string.IsNullOrWhiteSpace(part))
                        .ToArray();

                    addressText = parts.Length > 0
                        ? string.Join(", ", parts)
                        : "Address on file";
                }

                orderByUser.TryGetValue(user.id, out var orderStats);

                customerList.customerList.Add(new CustomerDetailDto
                {
                    id = user.id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    UserName = user.UserName,
                    Email = user.Email,
                    Address = addressText,
                    Phone = user.Phone,
                    Admin = user.Admin,
                    Active = user.Active,
                    JoinedDate = user.CreatedAt.ToString("MMM yyyy"),
                    TotalOrders = orderStats?.TotalOrders ?? 0,
                    TotalSpent = orderStats?.TotalSpent ?? 0,
                    LastOrdered = orderStats is null
                        ? "No orders yet"
                        : orderStats.LastOrdered.ToString("dd MMM yyyy, hh:mm tt"),
                    Remarks = user.Remarks
                });
            }

            customerList.summary = new CustomerSummaryDto
            {
                TotalCustomers = userList.Count,
                ActiveThisMonth = userList.Count(u => u.Active && u.CreatedAt.Month == DateTime.UtcNow.Month && u.CreatedAt.Year == DateTime.UtcNow.Year),
                VipMembers = customerList.customerList.Count(c => c.TotalSpent >= 1000),
                AvgSpend = customerList.customerList.Count > 0
                    ? customerList.customerList.Average(c => c.TotalSpent)
                    : 0
            };

            return View(customerList);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCustomer(CreateCustomerDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["CustomerError"] = "Enter a valid full name, email address and phone number.";
                return RedirectToAction(nameof(Customer));
            }

            var email = dto.Email.Trim();

            if (await _context.Users.AnyAsync(u => u.Email == email))
            {
                TempData["CustomerError"] = "A customer with that email address already exists.";
                return RedirectToAction(nameof(Customer));
            }

            var nameParts = dto.FullName
                .Trim()
                .Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

            var baseUserName = email.Split('@')[0];
            var userName = baseUserName;
            var suffix = 1;

            while (await _context.Users.AnyAsync(u => u.UserName == userName))
            {
                userName = $"{baseUserName}{suffix++}";
            }

            var now = DateTime.Now;
            var temporaryPassword = $"Slice@{Random.Shared.Next(100000, 1000000)}";

            var user = new UserModel
            {
                FirstName = nameParts.ElementAtOrDefault(0),
                LastName = nameParts.Length > 1 ? nameParts[1] : null,
                UserName = userName,
                Email = email,
                Password = temporaryPassword,
                Phone = dto.Phone.Trim(),
                Admin = false,
                Active = true,
                CreatedAt = now,
                UpdatedAt = now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            if (!string.IsNullOrWhiteSpace(dto.Address))
            {
                _context.Addresses.Add(new AddressModel
                {
                    UserId = user.id,
                    Address1 = dto.Address.Trim(),
                    Active = true,
                    CreatedAt = now,
                    UpdatedAt = now
                });
                await _context.SaveChangesAsync();
            }

            TempData["CustomerToast"] = $"Customer added. Temporary password: {temporaryPassword}";
            return RedirectToAction(nameof(Customer));
        }
    }
}
