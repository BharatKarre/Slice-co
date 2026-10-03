using FirstMVCWebApp.Data;
using FirstMVCWebApp.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FirstMVCWebApp.Controllers
{
    [Authorize]
    public class CustomerController(AppDbContext _context) : Controller
    {
        public IActionResult Customer()
        {
            var userList = _context.Users.ToList();
            CustomerDto customerList = new CustomerDto();
            customerList.customerList = new List<CustomerDetailDto>();
            customerList.summary = new CustomerSummaryDto();    
            if (userList.Count > 0)
            {
                foreach (var user in userList) 
                {
                    var customer = new CustomerDetailDto
                    {
                        id = user.id,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        UserName = user.UserName,
                        Email = user.Email,
                        Address = "Need to take from address table",
                        Phone = user.Phone,
                        Admin = user.Admin,
                        Active = user.Active,
                        JoinedDate = user.CreatedAt.ToString("MMM yyyy"),
                        TotalOrders = 0,
                        TotalSpent = 0,
                        LastOrdered = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm"),
                        Remarks = user.Remarks
                        //TotalOrders = _context.Orders.Count(o => o.UserId == user.id),
                        //TotalSpent = _context.Orders.Where(o => o.UserId == user.id).Sum(o => o.TotalAmount),
                        //LastOrdered = _context.Orders.Where(o => o.UserId == user.id).OrderByDescending(o => o.OrderDate).Select(o => o.OrderDate).FirstOrDefault()
                    };
                    var Summary = new CustomerSummaryDto
                    {
                        TotalCustomers = userList.Count,
                        ActiveThisMonth = userList.Count(u => u.Active && u.CreatedAt.Month == DateTime.UtcNow.Month && u.CreatedAt.Year == DateTime.UtcNow.Year),
                        VipMembers = userList.Count,
                        AvgSpend = userList.Count
                        //VipMembers = userList.Count(u => u.TotalSpent > 1000), 
                        //AvgSpend = userList.Average(u => u.TotalSpent)
                    };
                    customerList.customerList.Add(customer);
                    customerList.summary = Summary;

                }
            }
            return View(customerList);
        }
    }
}
