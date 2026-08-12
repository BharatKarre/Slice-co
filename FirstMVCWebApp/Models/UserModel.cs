using System.ComponentModel.DataAnnotations;

namespace FirstMVCWebApp.Models
{
    public class UserModel
    {
        [Key]
        public int id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string? Phone { get; set; }
        public bool Admin { get; set; } = false;
        public bool Active { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public string? Remarks { get; set; }
        
    }
}
