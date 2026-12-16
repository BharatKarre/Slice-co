using System.ComponentModel.DataAnnotations;

namespace SliceAndCo.Models
{
    public class MenuItemModel
    {
        [Key]
        public int id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = null!;

        [StringLength(300)]
        public string? Description { get; set; }

        [Range(1, 999999)]
        public int Price { get; set; }

        public int CategoryId { get; set; }
        public MenuCategoryModel? Category { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        [StringLength(300)]
        public string? ImagePath { get; set; }

        [StringLength(40)]
        public string? Tag { get; set; }

        public bool IsAvailable { get; set; } = true;
        public int DisplayOrder { get; set; }
        public bool Active { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
