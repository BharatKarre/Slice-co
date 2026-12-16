using Microsoft.EntityFrameworkCore;
using SliceAndCo.Data;
using SliceAndCo.Dtos;
using SliceAndCo.Models;

namespace SliceAndCo.Services
{
    public class OrderService(AppDbContext context)
    {
        public const int DeliveryFee = 4;

        public OrderListDto GetAdminOrders()
        {
            var orders = QueryOrders()
                .OrderByDescending(o => o.CreatedAt)
                .ToList()
                .Select(Map)
                .ToList();

            return new OrderListDto
            {
                Orders = orders,
                Stats = BuildStats(orders)
            };
        }

        public List<OrderDto> GetCustomerOrders(int userId)
        {
            return QueryOrders()
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToList()
                .Select(Map)
                .ToList();
        }

        public OrderDto? GetLatestOrder(int userId)
        {
            var order = QueryOrders()
                .Where(o => o.UserId == userId && o.Status != OrderStatuses.Cancelled)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefault();

            return order is null ? null : Map(order);
        }

        public async Task<DashboardDto> GetDashboardAsync()
        {
            var now = DateTime.Now;
            var today = now.Date;
            var tomorrow = today.AddDays(1);
            var yesterday = today.AddDays(-1);

            var todayOrders = await context.Orders
                .AsNoTracking()
                .Where(o => o.CreatedAt >= today && o.CreatedAt < tomorrow && o.Status != OrderStatuses.Cancelled)
                .Select(o => new { o.CreatedAt, o.Total })
                .ToListAsync();

            var yesterdayRevenue = await context.Orders
                .AsNoTracking()
                .Where(o => o.CreatedAt >= yesterday && o.CreatedAt < today && o.Status != OrderStatuses.Cancelled)
                .SumAsync(o => (int?)o.Total) ?? 0;

            var statusCounts = await context.Orders
                .AsNoTracking()
                .GroupBy(o => o.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count);

            var billableOrders = context.Orders
                .AsNoTracking()
                .Where(o => o.Status != OrderStatuses.Cancelled);

            var dashboard = new DashboardDto
            {
                TodayOrders = todayOrders.Count,
                TodayRevenue = todayOrders.Sum(o => o.Total),
                YesterdayOrders = await context.Orders
                    .AsNoTracking()
                    .CountAsync(o => o.CreatedAt >= yesterday && o.CreatedAt < today && o.Status != OrderStatuses.Cancelled),
                YesterdayRevenue = yesterdayRevenue,
                TotalOrders = await billableOrders.CountAsync(),
                TotalRevenue = await billableOrders.SumAsync(o => (int?)o.Total) ?? 0,
                Pending = statusCounts.GetValueOrDefault(OrderStatuses.Pending),
                Baking = statusCounts.GetValueOrDefault(OrderStatuses.Baking),
                OutForDelivery = statusCounts.GetValueOrDefault(OrderStatuses.OutForDelivery),
                CompletedToday = await context.Orders
                    .AsNoTracking()
                    .CountAsync(o => o.CompletedAt >= today && o.CompletedAt < tomorrow)
            };

            dashboard.ActiveOrders = (await QueryOrders()
                    .Where(o => o.Status == OrderStatuses.Pending
                        || o.Status == OrderStatuses.Baking
                        || o.Status == OrderStatuses.OutForDelivery)
                    .OrderByDescending(o => o.CreatedAt)
                    .Take(4)
                    .ToListAsync())
                .Select(Map)
                .ToList();

            var popularRows = await context.OrderItems
                .AsNoTracking()
                .Where(i => i.Order != null && i.Order.Status != OrderStatuses.Cancelled)
                .GroupBy(i => new { i.MenuItemId, i.ItemName })
                .Select(g => new
                {
                    g.Key.MenuItemId,
                    g.Key.ItemName,
                    Quantity = g.Sum(i => i.Quantity)
                })
                .OrderByDescending(x => x.Quantity)
                .Take(4)
                .ToListAsync();

            if (popularRows.Count > 0)
            {
                var menuItemIds = popularRows.Select(r => r.MenuItemId).ToList();
                var categories = await context.MenuItems
                    .AsNoTracking()
                    .Where(m => menuItemIds.Contains(m.id))
                    .Select(m => new { m.id, CategoryName = m.Category != null ? m.Category.Name : null })
                    .ToDictionaryAsync(x => x.id, x => x.CategoryName);

                var maxQuantity = popularRows.Max(r => r.Quantity);

                dashboard.PopularItems = popularRows.Select(row =>
                {
                    categories.TryGetValue(row.MenuItemId, out var category);
                    return new PopularItemDto
                    {
                        Name = row.ItemName,
                        Subtitle = string.IsNullOrWhiteSpace(category) ? "Menu item" : category,
                        Quantity = row.Quantity,
                        SharePercent = maxQuantity > 0
                            ? (int)Math.Round(row.Quantity * 100.0 / maxQuantity)
                            : 0,
                        Icon = PopularIcon(category)
                    };
                }).ToList();
            }

            var startHour = 11;
            var endHour = 22;

            if (todayOrders.Count > 0)
            {
                var firstHour = todayOrders.Min(o => o.CreatedAt.Hour);
                var lastHour = todayOrders.Max(o => o.CreatedAt.Hour);

                startHour = Math.Max(0, firstHour - 1);
                endHour = Math.Min(23, lastHour + 1);

                // Keep the chart readable when there is only a small cluster of orders.
                if (endHour - startHour < 7)
                {
                    endHour = Math.Min(23, endHour + (7 - (endHour - startHour)));

                    if (endHour - startHour < 7)
                    {
                        startHour = Math.Max(0, endHour - 7);
                    }
                }
            }

            for (var hour = startHour; hour <= endHour; hour++)
            {
                dashboard.SalesLabels.Add(HourLabel(hour));
                dashboard.SalesValues.Add(todayOrders
                    .Where(o => o.CreatedAt.Hour == hour)
                    .Sum(o => o.Total));
            }

            return dashboard;
        }

        public async Task<(OrderModel? Order, string? Error)> CreateOrderAsync(
            int userId,
            PlaceOrderDto dto,
            List<CartItemRequestDto> cart)
        {
            if (string.IsNullOrWhiteSpace(dto.CustomerName)
                || string.IsNullOrWhiteSpace(dto.CustomerPhone)
                || string.IsNullOrWhiteSpace(dto.DeliveryAddress))
            {
                return (null, "Name, phone number and delivery address are required.");
            }

            if (!PaymentMethods.IsValid(dto.PaymentMethod))
            {
                return (null, "Choose a valid payment method.");
            }

            var normalizedCart = cart
                .Where(c => c.MenuItemId > 0 && c.Quantity > 0)
                .GroupBy(c => c.MenuItemId)
                .Select(g => new CartItemRequestDto
                {
                    MenuItemId = g.Key,
                    Quantity = Math.Min(g.Sum(c => c.Quantity), 99)
                })
                .ToList();

            if (normalizedCart.Count == 0)
            {
                return (null, "Your cart is empty.");
            }

            var menuItemIds = normalizedCart.Select(c => c.MenuItemId).ToList();
            var menuItems = await context.MenuItems
                .Where(i => menuItemIds.Contains(i.id) && i.Active && i.IsAvailable)
                .ToDictionaryAsync(i => i.id);

            if (menuItems.Count != menuItemIds.Count)
            {
                return (null, "One or more items are no longer available. Please refresh the menu and try again.");
            }

            var now = DateTime.Now;
            var order = new OrderModel
            {
                UserId = userId,
                CustomerName = dto.CustomerName.Trim(),
                CustomerPhone = dto.CustomerPhone.Trim(),
                DeliveryAddress = dto.DeliveryAddress.Trim(),
                Notes = string.IsNullOrWhiteSpace(dto.Notes) ? null : dto.Notes.Trim(),
                Status = OrderStatuses.Pending,
                PaymentMethod = dto.PaymentMethod,
                PaymentStatus = dto.PaymentMethod == PaymentMethods.Card
                    ? PaymentStatuses.Paid
                    : PaymentStatuses.Unpaid,
                DeliveryFee = DeliveryFee,
                CreatedAt = now,
                UpdatedAt = now,
                OrderNumber = $"TMP-{Guid.NewGuid():N}"[..16]
            };

            foreach (var line in normalizedCart)
            {
                var menuItem = menuItems[line.MenuItemId];
                var quantity = Math.Clamp(line.Quantity, 1, 99);
                order.Items.Add(new OrderItemModel
                {
                    MenuItemId = menuItem.id,
                    ItemName = menuItem.Name,
                    UnitPrice = menuItem.Price,
                    Quantity = quantity,
                    LineTotal = menuItem.Price * quantity
                });
            }

            order.Subtotal = order.Items.Sum(i => i.LineTotal);
            order.Total = order.Subtotal + order.DeliveryFee;

            await using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                context.Orders.Add(order);
                await context.SaveChangesAsync();

                order.OrderNumber = $"SC-{1000 + order.id}";
                await context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            return (order, null);
        }

        public async Task<(bool Ok, string? Error, OrderDto? Order)> UpdateStatusAsync(int orderId, string newStatus)
        {
            if (!OrderStatuses.IsValid(newStatus))
            {
                return (false, "Choose a valid order status.", null);
            }

            var order = await context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.id == orderId);

            if (order is null)
            {
                return (false, "Order not found.", null);
            }

            if (!OrderStatuses.CanTransition(order.Status, newStatus))
            {
                return (false, $"An order cannot move from {order.Status} to {newStatus}.", null);
            }

            order.Status = newStatus;
            order.UpdatedAt = DateTime.Now;

            if (newStatus == OrderStatuses.Completed)
            {
                order.CompletedAt = DateTime.Now;
                if (order.PaymentMethod == PaymentMethods.CashOnDelivery
                    && order.PaymentStatus == PaymentStatuses.Unpaid)
                {
                    order.PaymentStatus = PaymentStatuses.Paid;
                }
            }

            if (newStatus == OrderStatuses.Cancelled && order.PaymentStatus == PaymentStatuses.Paid)
            {
                order.PaymentStatus = PaymentStatuses.Refunded;
            }

            await context.SaveChangesAsync();

            return (true, null, Map(order));
        }

        public async Task<(bool Ok, string? Error)> CancelCustomerOrderAsync(int orderId, int userId)
        {
            var order = await context.Orders
                .FirstOrDefaultAsync(o => o.id == orderId && o.UserId == userId);

            if (order is null)
            {
                return (false, "Order not found.");
            }

            if (order.Status != OrderStatuses.Pending)
            {
                return (false, "Only pending orders can be cancelled.");
            }

            order.Status = OrderStatuses.Cancelled;
            order.UpdatedAt = DateTime.Now;

            if (order.PaymentStatus == PaymentStatuses.Paid)
            {
                order.PaymentStatus = PaymentStatuses.Refunded;
            }

            await context.SaveChangesAsync();
            return (true, null);
        }

        private IQueryable<OrderModel> QueryOrders()
        {
            return context.Orders
                .AsNoTracking()
                .Include(o => o.Items);
        }

        private static OrderStatsDto BuildStats(List<OrderDto> orders)
        {
            var today = DateTime.Now.Date;

            return new OrderStatsDto
            {
                Pending = orders.Count(o => o.Status == OrderStatuses.Pending),
                Baking = orders.Count(o => o.Status == OrderStatuses.Baking),
                OutForDelivery = orders.Count(o => o.Status == OrderStatuses.OutForDelivery),
                Completed = orders.Count(o => o.Status == OrderStatuses.Completed),
                Cancelled = orders.Count(o => o.Status == OrderStatuses.Cancelled),
                TodayOrders = orders.Count(o => o.CreatedAt.Date == today && o.Status != OrderStatuses.Cancelled),
                TodayRevenue = orders
                    .Where(o => o.CreatedAt.Date == today && o.Status != OrderStatuses.Cancelled)
                    .Sum(o => o.Total)
            };
        }

        private static string PopularIcon(string? category)
        {
            var value = category?.ToLowerInvariant() ?? string.Empty;

            if (value.Contains("pizza")) return "🍕";
            if (value.Contains("side")) return "🧄";
            if (value.Contains("drink") || value.Contains("beverage")) return "🥤";
            if (value.Contains("dessert")) return "🍰";

            return "🍽️";
        }

        private static string HourLabel(int hour)
        {
            var suffix = hour < 12 ? "AM" : "PM";
            var display = hour % 12 == 0 ? 12 : hour % 12;
            return $"{display} {suffix}";
        }

        private static OrderDto Map(OrderModel order)
        {
            return new OrderDto
            {
                id = order.id,
                OrderNumber = order.OrderNumber,
                UserId = order.UserId,
                CustomerName = order.CustomerName,
                CustomerPhone = order.CustomerPhone,
                DeliveryAddress = order.DeliveryAddress,
                Notes = order.Notes,
                Status = order.Status,
                PaymentMethod = order.PaymentMethod,
                PaymentStatus = order.PaymentStatus,
                Subtotal = order.Subtotal,
                DeliveryFee = order.DeliveryFee,
                Total = order.Total,
                CreatedAt = order.CreatedAt,
                UpdatedAt = order.UpdatedAt,
                CompletedAt = order.CompletedAt,
                Items = order.Items
                    .OrderBy(i => i.id)
                    .Select(i => new OrderItemDto
                    {
                        MenuItemId = i.MenuItemId,
                        ItemName = i.ItemName,
                        UnitPrice = i.UnitPrice,
                        Quantity = i.Quantity,
                        LineTotal = i.LineTotal
                    })
                    .ToList()
            };
        }
    }
}
