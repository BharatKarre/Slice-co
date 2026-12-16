namespace SliceAndCo.Dtos
{
    public class DashboardDto
    {
        public int TodayOrders { get; set; }
        public int YesterdayOrders { get; set; }
        public int TodayRevenue { get; set; }
        public int YesterdayRevenue { get; set; }
        public int TotalOrders { get; set; }
        public int TotalRevenue { get; set; }
        public int Pending { get; set; }
        public int Baking { get; set; }
        public int OutForDelivery { get; set; }
        public int CompletedToday { get; set; }

        public List<OrderDto> ActiveOrders { get; set; } = new();
        public List<PopularItemDto> PopularItems { get; set; } = new();
        public List<string> SalesLabels { get; set; } = new();
        public List<int> SalesValues { get; set; } = new();

        public int InKitchen => Pending + Baking;
        public int OrdersTrend => PercentChange(TodayOrders, YesterdayOrders);
        public int RevenueTrend => PercentChange(TodayRevenue, YesterdayRevenue);

        public string OrdersTrendLabel =>
            TodayOrders == 0 && YesterdayOrders == 0
                ? "No orders yet"
                : YesterdayOrders == 0
                    ? "New today"
                    : $"{Signed(OrdersTrend)}% vs yesterday";

        public string RevenueTrendLabel =>
            TodayRevenue == 0 && YesterdayRevenue == 0
                ? "No revenue yet"
                : YesterdayRevenue == 0
                    ? "New today"
                    : $"{Signed(RevenueTrend)}% vs yesterday";

        public string OrdersTrendClass => TrendClass(TodayOrders == 0 && YesterdayOrders == 0, OrdersTrend);
        public string RevenueTrendClass => TrendClass(TodayRevenue == 0 && YesterdayRevenue == 0, RevenueTrend);

        private static int PercentChange(int current, int previous)
        {
            if (previous == 0)
            {
                return current > 0 ? 100 : 0;
            }

            return (int)Math.Round((current - previous) / (double)previous * 100);
        }

        private static string Signed(int value) => value > 0 ? $"+{value}" : value.ToString();

        private static string TrendClass(bool noData, int trend) =>
            noData || trend == 0 ? "trend-flat" : trend > 0 ? "trend-up" : "trend-down";
    }

    public class PopularItemDto
    {
        public string Name { get; set; } = null!;
        public string Subtitle { get; set; } = null!;
        public int Quantity { get; set; }
        public int SharePercent { get; set; }
        public string Icon { get; set; } = "🍽️";
    }
}
