using Microsoft.EntityFrameworkCore;
using SliceAndCo.Data;
using SliceAndCo.Dtos;

namespace SliceAndCo.Services
{
    public class MenuCatalogService(AppDbContext context)
    {
        public MenuCatalogDto Build(bool includeUnavailable)
        {
            var categories = context.MenuCategories.AsNoTracking()
                .Where(c => c.Active)
                .OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name)
                .Select(c => new MenuCategoryDto
                {
                    id = c.id,
                    Name = c.Name,
                    Slug = c.Slug
                })
                .ToList();

            var itemsQuery = context.MenuItems.AsNoTracking()
                .Where(i => i.Active && i.Category != null && i.Category.Active);

            if (!includeUnavailable)
            {
                itemsQuery = itemsQuery.Where(i => i.IsAvailable);
            }

            var items = itemsQuery
                .OrderBy(i => i.Category!.DisplayOrder)
                .ThenBy(i => i.DisplayOrder)
                .ThenBy(i => i.Name)
                .Select(i => new MenuItemDto
                {
                    id = i.id,
                    Name = i.Name,
                    Description = i.Description,
                    Price = i.Price,
                    CategoryId = i.CategoryId,
                    CategoryName = i.Category!.Name,
                    CategorySlug = i.Category!.Slug,
                    ImageUrl = i.ImageUrl,
                    ImagePath = i.ImagePath,
                    Tag = i.Tag,
                    IsAvailable = i.IsAvailable,
                    DisplayOrder = i.DisplayOrder
                })
                .ToList();

            foreach (var category in categories)
            {
                category.ItemCount = items.Count(i => i.CategoryId == category.id);
            }

            return new MenuCatalogDto
            {
                Categories = categories,
                Items = items
            };
        }
    }
}
