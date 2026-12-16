namespace SliceAndCo.Models
{
    public static class OrderStatuses
    {
        public const string Pending = "Pending";
        public const string Baking = "Baking";
        public const string OutForDelivery = "Out for Delivery";
        public const string Completed = "Completed";
        public const string Cancelled = "Cancelled";

        public static readonly string[] All =
        [
            Pending,
            Baking,
            OutForDelivery,
            Completed,
            Cancelled
        ];

        public static bool IsValid(string? status) =>
            !string.IsNullOrWhiteSpace(status) && All.Contains(status, StringComparer.Ordinal);

        public static bool IsClosed(string? status) =>
            status is Completed or Cancelled;

        public static bool CanTransition(string? current, string? next)
        {
            if (!IsValid(current) || !IsValid(next) || current == next)
            {
                return false;
            }

            return current switch
            {
                Pending => next is Baking or Cancelled,
                Baking => next is OutForDelivery or Cancelled,
                OutForDelivery => next is Completed,
                _ => false
            };
        }

        public static string[] NextStatuses(string? current) => current switch
        {
            Pending => [Baking, Cancelled],
            Baking => [OutForDelivery, Cancelled],
            OutForDelivery => [Completed],
            _ => []
        };

        public static string CssClass(string? status) => status switch
        {
            Pending => "status-pending",
            Baking => "status-baking",
            OutForDelivery => "status-delivery",
            Completed => "status-completed",
            Cancelled => "status-cancelled",
            _ => "status-pending"
        };

        public static int Progress(string? status) => status switch
        {
            Pending => 15,
            Baking => 45,
            OutForDelivery => 75,
            Completed => 100,
            Cancelled => 0,
            _ => 0
        };
    }

    public static class PaymentMethods
    {
        public const string CashOnDelivery = "COD";
        public const string Card = "Card";

        public static bool IsValid(string? method) =>
            method is CashOnDelivery or Card;

        public static string Label(string? method) => method switch
        {
            Card => "Card",
            CashOnDelivery => "Cash on delivery",
            _ => "Unknown"
        };
    }

    public static class PaymentStatuses
    {
        public const string Unpaid = "Unpaid";
        public const string Paid = "Paid";
        public const string Refunded = "Refunded";

        public static string CssClass(string? status) => status switch
        {
            Paid => "status-paid",
            Refunded => "status-refunded",
            _ => "status-cod"
        };
    }
}
