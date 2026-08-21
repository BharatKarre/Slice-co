using FirstMVCWebApp.Data;
using FirstMVCWebApp.Dtos;
using FirstMVCWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FirstMVCWebApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;
        private readonly Microsoft.Extensions.Configuration.IConfiguration _configuration;

        // Constructor injection for dependencies
        public AuthController(AppDbContext context, Microsoft.Extensions.Configuration.IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        public IActionResult Login()
        {
            ViewBag.SuccessMessage = TempData["SuccessMessage"];  //Controller -> ViewBag -> View
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }
        public async Task<IActionResult> CreateUser(UserDto userDto)
        {
            if (string.IsNullOrEmpty(userDto.Email))
            {
                ViewBag.ErrorMessage = "Email is required.";
            }
            if (string.IsNullOrEmpty(userDto.Password))
            {
                ViewBag.ErrorMessage = "Password is required.";
            }
            if (string.IsNullOrEmpty(userDto.UserName))
            {
                ViewBag.ErrorMessage = "Username is required.";
            }
            if (!string.IsNullOrEmpty(ViewBag.ErrorMessage))
            {
                return View("Register");
            }
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == userDto.Email);
            if (existingUser == null)
            {
                var newUser = new UserModel
                {
                    UserName = userDto.UserName,
                    Email = userDto.Email,
                    Password = userDto.Password
                };
                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();
            }
            else
            {
                //Manage Else if user already exists
                ViewBag.ErrorMessage = "The user with the same email already exist. kindly register with different email.";  //Controller -> ViewBag -> View
                return View("Register");
            }

            //By This Method you can redirect to Login page however the URL remains the same as the previous page. This is because the RedirectToAction method performs a server-side redirect, which means that the server sends a response to the client with a new URL to request. However, the browser does not update the URL in the address bar, so it still shows the previous URL.
            //return View("Login");
            //This will look for Login IActionResult in the same controller and redirect to it. This will also update the URL in the address bar to reflect the new page.
            TempData["SuccessMessage"] = "User Registered Successfully. Enter details here to login.";
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> LoginUser(UserDto userDto)
        {
            // Implementation for handling login logic
            if (string.IsNullOrEmpty(userDto.Email))
            {
                ViewBag.ErrorMessage = "Email is required.";
            }
            if (string.IsNullOrEmpty(userDto.Password))
            {
                ViewBag.ErrorMessage = "Password is required.";
            }
            if (!string.IsNullOrEmpty(ViewBag.ErrorMessage))
            {
                return View("Login");
            }
            var userExists = await _context.Users.FirstOrDefaultAsync(u => u.Email == userDto.Email && u.Password == userDto.Password);
            if (userExists != null)
            {
                var token = GenerateJwtToken(userDto);

                if (string.IsNullOrEmpty(token))
                    throw new InvalidOperationException("Error occured while generating token.");

                Response.Cookies.Append("jwk_token", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTime.UtcNow.AddMinutes(30)
                });
                TempData["LoginSuccess"] = "User Logged In Successfully.";
                if (userExists.Admin == true)
                {
                    return RedirectToAction("Home", "Dashboard");
                }
                else
                {
                    UserDto userDtoForRedirect = new UserDto
                    {
                        id = userExists.id,
                        FirstName = userExists.FirstName,
                        LastName = userExists.LastName,
                        UserName = userExists.UserName,
                        Email = userExists.Email,
                        Password = userExists.Password,
                        Phone = userExists.Phone,
                        Admin = userExists.Admin,
                        Active = userExists.Active,
                        CreatedAt = userExists.CreatedAt,
                        UpdatedAt = userExists.UpdatedAt,
                        Remarks = userExists.Remarks
                    };
                    return RedirectToAction("Landing", "Dashboard", userDtoForRedirect);
                }

            }
            else
            {
                // Login failed
                ViewBag.ErrorMessage = "Invalid email or password.";
                return View("Login");
            }
        }

        public IActionResult LogoutUser()
        {
            // Clear the JWT token cookie
            Response.Cookies.Delete("jwk_token");
            // Redirect to the login page or any other page after logout
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Profile(int userId, int? editAddressId)
        {
            // Implementation for displaying user profile
            var userExists = await _context.Users.FirstOrDefaultAsync(u => u.id == userId);
            if (userExists == null)
            {
                return NotFound();
            }
            var userAddresses = await _context.Addresses.Where(a => a.UserId == userId).ToListAsync();

            // Map addresses to DTOs
            var addressDtos = userAddresses.Select(a => new AddressDto
            {
                id = a.id,
                UserId = a.UserId,
                Address1 = a.Address1,
                Address2 = a.Address2,
                City = a.City,
                ZipCode = a.ZipCode,
                Remarks = a.Remarks,
                Active = a.Active,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt
            }).ToList();

            ProfileDto profileDtoForRedirect = new ProfileDto
            {
                id = userExists.id,
                FirstName = userExists.FirstName,
                LastName = userExists.LastName,
                UserName = userExists.UserName,
                Email = userExists.Email,
                Password = userExists.Password,
                Phone = userExists.Phone,
                Admin = userExists.Admin,
                Active = userExists.Active,
                CreatedAt = userExists.CreatedAt,
                UpdatedAt = userExists.UpdatedAt,
                Remarks = userExists.Remarks,
                JoinedDate = userExists.CreatedAt.ToString("MMM yyyy"),
                TotalOrders = 0,
                TotalSpent = 0,
                LastOrdered = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm"),
                Addresses = addressDtos
            };

            if (editAddressId.HasValue)
            {
                var toEdit = addressDtos.FirstOrDefault(a => a.id == editAddressId.Value);
                if (toEdit != null)
                {
                    profileDtoForRedirect.SelectedAddress = toEdit;
                }
            }

            return View("Profile", profileDtoForRedirect);
        }

        public async Task<IActionResult> SaveProfile(ProfileDto profileDto)
        {
            // Implementation for displaying user profile
            var userExists = await _context.Users.FirstOrDefaultAsync(u => u.id == profileDto.id);
            if (userExists == null)
            {
                return NotFound();
            }
            userExists.FirstName = profileDto.FirstName;
            userExists.LastName = profileDto.LastName;
            userExists.Phone = profileDto.Phone;
            userExists.Remarks = profileDto.Remarks;
            userExists.UpdatedAt = DateTime.UtcNow;
            _context.Update(userExists);
            await _context.SaveChangesAsync();
            return RedirectToAction("Profile", new { userId = profileDto.id });
        }

        //[HttpPost]
        public async Task<IActionResult> SaveAddress(Dtos.AddressDto addressDto)
        {
            if (addressDto == null)
                return BadRequest();
            // Map DTO to model
            var addressModel = new AddressModel
            {
                UserId = addressDto.UserId,
                Address1 = addressDto.Address1,
                Address2 = addressDto.Address2,
                City = addressDto.City,
                ZipCode = addressDto.ZipCode,
                Remarks = addressDto.Remarks,
                Active = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.Addresses.Add(addressModel);
            await _context.SaveChangesAsync();

            return RedirectToAction("Profile", new { userId = addressDto.UserId });
        }

        [HttpPost]
        public async Task<IActionResult> EditAddress(Dtos.AddressDto addressDto)
        {
            if (addressDto == null)
                return BadRequest();

            var existing = await _context.Addresses.FirstOrDefaultAsync(a => a.id == addressDto.id);
            if (existing == null)
                return NotFound();

            existing.Address1 = addressDto.Address1;
            existing.Address2 = addressDto.Address2;
            existing.City = addressDto.City;
            existing.ZipCode = addressDto.ZipCode;
            existing.Remarks = addressDto.Remarks;
            existing.UpdatedAt = DateTime.UtcNow;

            _context.Addresses.Update(existing);
            await _context.SaveChangesAsync();

            return RedirectToAction("Profile", new { userId = addressDto.UserId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAddress(int id)
        {
            var existing = await _context.Addresses.FirstOrDefaultAsync(a => a.id == id);
            if (existing == null) return NotFound();

            _context.Addresses.Remove(existing);
            await _context.SaveChangesAsync();

            return RedirectToAction("Profile", new { userId = existing.UserId });
        }

        public async Task<IActionResult> SaveSecurity(ProfileDto profileDto)
        {
            // Implementation for displaying user profile
            var userExists = await _context.Users.FirstOrDefaultAsync(u => u.id == profileDto.id);
            if (userExists == null)
            {
                return NotFound();
            }
            userExists.Password = profileDto.Password;
            userExists.UpdatedAt = DateTime.UtcNow;
            _context.Update(userExists);
            await _context.SaveChangesAsync();
            return RedirectToAction("Profile", new { userId = profileDto.id });
        }

        public async Task<IActionResult> BacktoLanding(int id)
        {
            var userExists = await _context.Users.FirstOrDefaultAsync(u => u.id == id);
            if (userExists == null) return NotFound();

            var userDtoForRedirect = new UserDto
            {
                id = userExists.id,
                FirstName = userExists.FirstName,
                LastName = userExists.LastName,
                UserName = userExists.UserName,
                Email = userExists.Email,
                Password = userExists.Password,
                Phone = userExists.Phone,
                Admin = userExists.Admin,
                Active = userExists.Active,
                CreatedAt = userExists.CreatedAt,
                UpdatedAt = userExists.UpdatedAt,
                Remarks = userExists.Remarks
            };

            return RedirectToAction("Landing", "Dashboard", userDtoForRedirect);
        }

        private string GenerateJwtToken(UserDto userDto)
        {
            // Implementation for generating JWT token
            // You can use libraries like System.IdentityModel.Tokens.Jwt to create the token
            var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var secret = _configuration["Jwt:Key"];
            if (string.IsNullOrEmpty(secret))
                throw new InvalidOperationException("JWT secret is not configured.");
            var key = System.Text.Encoding.UTF8.GetBytes(secret);

            // Make sure to include necessary claims and sign the token with a secret key
            var tokenDescriptor = new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor
            {
                Subject = new System.Security.Claims.ClaimsIdentity(new[]
                {
                    new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Email, userDto.Email)
                }),
                Expires = DateTime.UtcNow.AddMinutes(30), // Set token expiration time
                SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(
                    new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key),
                    Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token); // Replace with actual token generation logic
        }
    }
}
