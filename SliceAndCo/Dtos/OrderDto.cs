using System.ComponentModel.DataAnnotations;
using SliceAndCo.Models;

namespace SliceAndCo.Dtos
{
    public class OrderItemDto
    {
        public int MenuItemId { get; set; }
        public string ItemName { get; set; } = null!;
        public int UnitPrice { get; set; }
        public int Quantity { get; set; }
        public int LineTotal { get; set; }
    }

    public class OrderDto
    {
        public int id { get; set; }
        public string OrderNumber { get; set; } = null!;
        public int UserId { get; set; }
        public string CustomerName { get; set; } = null!;
        public string CustomerPhone { get; set; } = null!;
        public string DeliveryAddress { get; set; } = null!;
        public string? Notes { get; set; }
        public string Status { get; set; } = OrderStatuses.Pending;
        public string PaymentMethod { get; set; } = PaymentMethods.CashOnDelivery;
        public string PaymentStatus { get; set; } = PaymentStatuses.Unpaid;
        public int Subtotal { get; set; }
        public int DeliveryFee { get; set; }
        public int Total { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();

        public string StatusClass => OrderStatuses.CssClass(Status);
        public string PaymentStatusClass => PaymentStatuses.CssClass(PaymentStatus);
        public string PaymentMethodLabel => PaymentMethods.Label(PaymentMethod);
        public int Progress => OrderStatuses.Progress(Status);
        public bool CanCancel => Status == OrderStatuses.Pending;
        public bool IsClosed => OrderStatuses.IsClosed(Status);
        public string CreatedAtDisplay => CreatedAt.ToString("dd MMM yyyy, hh:mm tt");
        public string ItemsSummary => Items.Count == 0
            ? "No items"
            : string.Join(", ", Items.Select(i => $"{i.Quantity}× {i.ItemName}"));
    }

    public class OrderStatsDto
    {
        public int Pending { get; set; }
        public int Baking { get; set; }
        public int OutForDelivery { get; set; }
        public int Completed { get; set; }
        public int Cancelled { get; set; }
        public int TodayOrders { get; set; }
        public int TodayRevenue { get; set; }
        public int TotalOrders => Pending + Baking + OutForDelivery + Completed + Cancelled;
    }

    public class OrderListDto
    {
        public List<OrderDto> Orders { get; set; } = new();
        public OrderStatsDto Stats { get; set; } = new();
    }

    public class PlaceOrderDto
    {
        [Required, StringLength(120)]
        public string CustomerName { get; set; } = null!;

        [Required, StringLength(30)]
        public string CustomerPhone { get; set; } = null!;

        [Required, StringLength(400)]
        public string DeliveryAddress { get; set; } = null!;

        [Required]
        public string PaymentMethod { get; set; } = PaymentMethods.CashOnDelivery;

        [StringLength(500)]
        public string? Notes { get; set; }

        [Required]
        public string CartJson { get; set; } = null!;
    }

    public class CartItemRequestDto
    {
        public int MenuItemId { get; set; }
        public int Quantity { get; set; }
    }
}
