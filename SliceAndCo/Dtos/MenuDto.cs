using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace SliceAndCo.Dtos
{
    public class MenuCatalogDto
    {
        public List<MenuCategoryDto> Categories { get; set; } = new();
        public List<MenuItemDto> Items { get; set; } = new();
        public int TotalItems => Items.Count;
        public int AvailableItems => Items.Count(i => i.IsAvailable);
    }

    public class MenuCategoryDto
    {
        public int id { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public int ItemCount { get; set; }
    }

    public class MenuItemDto
    {
        public int id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public int Price { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public string? CategorySlug { get; set; }
        public string? ImageUrl { get; set; }
        public string? ImagePath { get; set; }
        public string ImageSrc => !string.IsNullOrWhiteSpace(ImagePath) ? ImagePath!
            : !string.IsNullOrWhiteSpace(ImageUrl) ? ImageUrl!
            : DefaultMenuImage;
        public const string DefaultMenuImage = "/images/menu-placeholder.svg";
        public string? Tag { get; set; }
        public bool IsAvailable { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class MenuItemFormDto
    {
        public int id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = null!;

        [StringLength(300)]
        public string? Description { get; set; }

        [Range(1, 999999)]
        public int Price { get; set; }

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public IFormFile? ImageFile { get; set; }

        public bool RemoveUploadedImage { get; set; }

        [StringLength(40)]
        public string? Tag { get; set; }

        public bool IsAvailable { get; set; } = true;
        public int DisplayOrder { get; set; }
    }

    public class LandingViewModel
    {
        public UserDto? User { get; set; }
        public MenuCatalogDto Menu { get; set; } = new();
        public OrderDto? LatestOrder { get; set; }
        public string? DefaultAddress { get; set; }
        public List<LandingFeatureDto> Features { get; set; } = new();
        public int OrdersDelivered { get; set; }
        public int? AverageDeliveryMinutes { get; set; }
        public int MenuItemCount { get; set; }
        public int DeliveryFee { get; set; }
    }

    public class LandingFeatureDto
    {
        public string Icon { get; set; } = "bi-fire";
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
    }
}
