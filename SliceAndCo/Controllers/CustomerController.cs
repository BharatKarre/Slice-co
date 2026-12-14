using SliceAndCo.Data;
using SliceAndCo.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace SliceAndCo.Controllers
{
    [Authorize]
    public class CustomerController(AppDbContext _context) : Controller
    {
        public IActionResult Customer()
        {
            var userList = _context.Users.AsNoTracking().ToList();
            var addressByUser = _context.Addresses.AsNoTracking()
                .Where(a => a.Active)
                .GroupBy(a => a.UserId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(a => a.UpdatedAt).First());

            var customerList = new CustomerDto();

            foreach (var user in userList)
            {
                addressByUser.TryGetValue(user.id, out var address);
                var addressText = address is null
                    ? "No address on file"
                    : string.Join(", ", new[] { address.Address2, address.City }
                        .Where(part => !string.IsNullOrWhiteSpace(part)));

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
                    TotalOrders = 0,
                    TotalSpent = 0,
                    LastOrdered = "No orders yet",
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
    }
}
