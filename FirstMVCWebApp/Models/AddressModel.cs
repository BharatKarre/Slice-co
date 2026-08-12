using System.ComponentModel.DataAnnotations;

namespace FirstMVCWebApp.Models
{
    public class AddressModel
    {
        [Key]
        public int id { get; set; }
        public int UserId { get; set; } 
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? City { get; set; }
        public int ZipCode { get; set; }
        public bool Active { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public string? Remarks { get; set; }
    }
}
