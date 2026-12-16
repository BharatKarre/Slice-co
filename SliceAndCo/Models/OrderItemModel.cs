using System.ComponentModel.DataAnnotations;

namespace SliceAndCo.Models
{
    public class OrderItemModel
    {
        [Key]
        public int id { get; set; }

        public int OrderId { get; set; }
        public OrderModel? Order { get; set; }

        public int MenuItemId { get; set; }
        public MenuItemModel? MenuItem { get; set; }

        [Required, StringLength(100)]
        public string ItemName { get; set; } = null!;

        public int UnitPrice { get; set; }
        public int Quantity { get; set; }
        public int LineTotal { get; set; }
    }
}
