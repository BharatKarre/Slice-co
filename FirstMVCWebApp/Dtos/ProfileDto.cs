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
        public List<AddressDto> Addresses { get; set; } = new List<AddressDto>();
        public AddressDto? SelectedAddress { get; set; }
    }

    public class AddressDto
    {
        public int id { get; set; }
        public int UserId { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? City { get; set; }
        public int ZipCode { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? Remarks { get; set; }
    }
}
