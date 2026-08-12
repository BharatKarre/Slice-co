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
            List<CustomerDto> customerList = new List<CustomerDto>();
            if(userList.Count > 0)
            {
                foreach (var user in userList) 
                {
                    var customer = new CustomerDto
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
                    customerList.Add(customer);
                }
            }
            return View(customerList);
        }
    }
}
