using System.ComponentModel.DataAnnotations;

namespace SliceAndCo.Models
{
    public class LandingFeatureModel
    {
        [Key]
        public int id { get; set; }

        [Required, StringLength(40)]
        public string Icon { get; set; } = "bi-fire";

        [Required, StringLength(80)]
        public string Title { get; set; } = null!;

        [Required, StringLength(220)]
        public string Description { get; set; } = null!;

        public int DisplayOrder { get; set; }
        public bool Active { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
