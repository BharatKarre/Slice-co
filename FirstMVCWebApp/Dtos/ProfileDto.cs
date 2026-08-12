namespace FirstMVCWebApp.Dtos
{
    public class ProfileDto
    {
        public int id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string UserName { get; set; } 
        public string Email { get; set; } 
        public string Password { get; set; } 
        public string? Phone { get; set; }
        public bool Admin { get; set; } 
        public bool Active { get; set; } 
        public int TotalOrders { get; set; }
        public string JoinedDate { get; set; }
        public Decimal TotalSpent { get; set; }
        public string LastOrdered { get; set; }
        public DateTime CreatedAt { get; set; } 
        public DateTime UpdatedAt { get; set; } 
        public string? Remarks { get; set; }
    }
}
