using System.ComponentModel.DataAnnotations;

namespace SliceAndCo.Models
{
    public class MenuCategoryModel
    {
        [Key]
        public int id { get; set; }

        [Required, StringLength(60)]
        public string Name { get; set; } = null!;

        [Required, StringLength(60)]
        public string Slug { get; set; } = null!;

        [StringLength(250)]
        public string? Description { get; set; }

        public int DisplayOrder { get; set; }
        public bool Active { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<MenuItemModel> Items { get; set; } = new List<MenuItemModel>();
    }
}
