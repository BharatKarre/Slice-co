using System.ComponentModel.DataAnnotations;

namespace SliceAndCo.Models
{
    public class OrderModel
    {
        [Key]
        public int id { get; set; }

        [Required, StringLength(20)]
        public string OrderNumber { get; set; } = null!;

        public int UserId { get; set; }
        public UserModel User { get; set; } = null!;

        [Required, StringLength(120)]
        public string CustomerName { get; set; } = null!;

        [Required, StringLength(30)]
        public string CustomerPhone { get; set; } = null!;

        [Required, StringLength(400)]
        public string DeliveryAddress { get; set; } = null!;

        [StringLength(500)]
        public string? Notes { get; set; }

        [Required, StringLength(30)]
        public string Status { get; set; } = OrderStatuses.Pending;

        [Required, StringLength(20)]
        public string PaymentMethod { get; set; } = PaymentMethods.CashOnDelivery;

        [Required, StringLength(20)]
        public string PaymentStatus { get; set; } = PaymentStatuses.Unpaid;

        public int Subtotal { get; set; }
        public int DeliveryFee { get; set; }
        public int Total { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? CompletedAt { get; set; }

        public List<OrderItemModel> Items { get; set; } = new();
    }
}
