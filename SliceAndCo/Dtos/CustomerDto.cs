using System.ComponentModel.DataAnnotations;

namespace SliceAndCo.Dtos
{
    public class CustomerDto
    {
        public List<CustomerDetailDto> customerList { get; set; } = new List<CustomerDetailDto>();
        public CustomerSummaryDto summary { get; set; } = new CustomerSummaryDto();
    }
    public class CustomerDetailDto
    {
        public int id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public bool Admin { get; set; }
        public bool Active { get; set; }
        public int TotalOrders { get; set; }
        public string JoinedDate { get; set; }
        public Decimal TotalSpent { get; set; }
        public string LastOrdered { get; set; }
        public string? Remarks { get; set; }
    }
    public class CustomerSummaryDto
    {
        public int TotalCustomers { get; set; }
        public int ActiveThisMonth { get; set; }
        public int VipMembers { get; set; }
        public decimal AvgSpend { get; set; }
    }

    public class CreateCustomerDto
    {
        [Required, StringLength(120)]
        public string FullName { get; set; } = null!;

        [Required, EmailAddress, StringLength(200)]
        public string Email { get; set; } = null!;

        [Required, StringLength(30)]
        public string Phone { get; set; } = null!;

        [StringLength(400)]
        public string? Address { get; set; }
    }
}
