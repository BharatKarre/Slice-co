using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SliceAndCo.Data;
using SliceAndCo.Dtos;
using SliceAndCo.Models;
using SliceAndCo.Services;

namespace SliceAndCo.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MenuController(AppDbContext _context, MenuCatalogService _catalog, IWebHostEnvironment _env) : Controller
    {
        private const long MaxImageBytes = 2 * 1024 * 1024;
        private const string UploadUrlPrefix = "/uploads/menu/";
        private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];

        public IActionResult Menu()
        {
            ViewBag.MenuToast = TempData["MenuToast"];
            return View(_catalog.Build(includeUnavailable: true));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(4 * 1024 * 1024)]
        public async Task<IActionResult> CreateItem(MenuItemFormDto dto)
        {
            await ValidateCategoryAsync(dto);
            ValidateImage(dto.ImageFile);

            if (!ModelState.IsValid)
            {
                ViewBag.OpenAddModal = true;
                return View("Menu", _catalog.Build(includeUnavailable: true));
            }

            var item = new MenuItemModel
            {
                Name = dto.Name.Trim(),
                Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
                Price = dto.Price,
                CategoryId = dto.CategoryId,
                ImageUrl = string.IsNullOrWhiteSpace(dto.ImageUrl) ? null : dto.ImageUrl.Trim(),
                ImagePath = dto.ImageFile is { Length: > 0 } ? await SaveImageAsync(dto.ImageFile) : null,
                Tag = string.IsNullOrWhiteSpace(dto.Tag) ? null : dto.Tag.Trim(),
                IsAvailable = dto.IsAvailable,
                DisplayOrder = dto.DisplayOrder,
                Active = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.MenuItems.Add(item);
            await _context.SaveChangesAsync();

            TempData["MenuToast"] = $"{item.Name} added to the menu.";
            return RedirectToAction(nameof(Menu));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(4 * 1024 * 1024)]
        public async Task<IActionResult> UpdateItem(MenuItemFormDto dto)
        {
            var item = await _context.MenuItems.FirstOrDefaultAsync(i => i.id == dto.id && i.Active);
            if (item == null)
            {
                return NotFound();
            }

            await ValidateCategoryAsync(dto);
            ValidateImage(dto.ImageFile);

            if (!ModelState.IsValid)
            {
                ViewBag.OpenEditItemId = dto.id;
                return View("Menu", _catalog.Build(includeUnavailable: true));
            }

            item.Name = dto.Name.Trim();
            item.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
            item.Price = dto.Price;
            item.CategoryId = dto.CategoryId;
            item.ImageUrl = string.IsNullOrWhiteSpace(dto.ImageUrl) ? null : dto.ImageUrl.Trim();
            item.Tag = string.IsNullOrWhiteSpace(dto.Tag) ? null : dto.Tag.Trim();
            item.IsAvailable = dto.IsAvailable;
            item.DisplayOrder = dto.DisplayOrder;

            if (dto.RemoveUploadedImage)
            {
                DeleteImage(item.ImagePath);
                item.ImagePath = null;
            }

            if (dto.ImageFile is { Length: > 0 })
            {
                DeleteImage(item.ImagePath);
                item.ImagePath = await SaveImageAsync(dto.ImageFile);
            }

            item.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["MenuToast"] = $"{item.Name} updated.";
            return RedirectToAction(nameof(Menu));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var item = await _context.MenuItems.FirstOrDefaultAsync(i => i.id == id && i.Active);
            if (item == null)
            {
                return NotFound();
            }

            item.Active = false;
            item.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            DeleteImage(item.ImagePath);
            item.ImagePath = null;
            await _context.SaveChangesAsync();

            TempData["MenuToast"] = $"{item.Name} removed from the menu.";
            return RedirectToAction(nameof(Menu));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleAvailability(int id, bool isAvailable)
        {
            var item = await _context.MenuItems.FirstOrDefaultAsync(i => i.id == id && i.Active);
            if (item == null)
            {
                return NotFound();
            }

            item.IsAvailable = isAvailable;
            item.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Json(new { ok = true, isAvailable = item.IsAvailable });
        }

        private async Task ValidateCategoryAsync(MenuItemFormDto dto)
        {
            if (!await _context.MenuCategories.AnyAsync(c => c.id == dto.CategoryId && c.Active))
            {
                ModelState.AddModelError(nameof(dto.CategoryId), "Choose a valid category.");
            }
        }

        private void ValidateImage(IFormFile? file)
        {
            if (file is null || file.Length == 0)
            {
                return;
            }

            if (file.Length > MaxImageBytes)
            {
                ModelState.AddModelError(nameof(MenuItemFormDto.ImageFile), "Image must be 2 MB or smaller.");
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedImageExtensions.Contains(extension))
            {
                ModelState.AddModelError(nameof(MenuItemFormDto.ImageFile), "Upload a JPG, PNG, GIF or WebP image.");
            }
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var fileName = $"{Guid.NewGuid():N}{extension}";
            var folder = UploadFolder();
            Directory.CreateDirectory(folder);

            await using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
            await file.CopyToAsync(stream);

            return $"{UploadUrlPrefix}{fileName}";
        }

        private void DeleteImage(string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath)
                || !imagePath.StartsWith(UploadUrlPrefix, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var fullPath = Path.Combine(UploadFolder(), Path.GetFileName(imagePath));
            try
            {
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
            }
            catch (IOException)
            {
                // A locked file should not block the menu update.
            }
        }

        private string UploadFolder()
        {
            var root = string.IsNullOrWhiteSpace(_env.WebRootPath)
                ? Path.Combine(_env.ContentRootPath, "wwwroot")
                : _env.WebRootPath;
            return Path.Combine(root, "uploads", "menu");
        }
    }
}
