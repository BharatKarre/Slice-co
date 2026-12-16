using SliceAndCo.Models;
using Microsoft.EntityFrameworkCore;

namespace SliceAndCo.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options): DbContext(options)
    {
        public DbSet<UserModel> Users { get; set; }
        public DbSet<AddressModel> Addresses { get; set; }
        public DbSet<MenuCategoryModel> MenuCategories { get; set; }
        public DbSet<MenuItemModel> MenuItems { get; set; }
        public DbSet<OrderModel> Orders { get; set; }
        public DbSet<OrderItemModel> OrderItems { get; set; }
        public DbSet<LandingFeatureModel> LandingFeatures { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<MenuCategoryModel>(entity =>
            {
                entity.HasIndex(c => c.Slug).IsUnique();
            });

            modelBuilder.Entity<MenuItemModel>(entity =>
            {
                entity.HasOne(i => i.Category)
                    .WithMany(c => c.Items)
                    .HasForeignKey(i => i.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(i => new { i.Active, i.IsAvailable });

                entity.ToTable(t => t.HasCheckConstraint("CK_MenuItems_Price", "[Price] >= 0"));
            });

            modelBuilder.Entity<OrderModel>(entity =>
            {
                entity.HasIndex(o => o.OrderNumber).IsUnique();
                entity.HasIndex(o => new { o.UserId, o.CreatedAt });
                entity.HasIndex(o => new { o.Status, o.CreatedAt });

                entity.HasOne(o => o.User)
                    .WithMany()
                    .HasForeignKey(o => o.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Orders_Subtotal", "[Subtotal] >= 0");
                    t.HasCheckConstraint("CK_Orders_DeliveryFee", "[DeliveryFee] >= 0");
                    t.HasCheckConstraint("CK_Orders_Total", "[Total] >= 0");
                });
            });

            modelBuilder.Entity<OrderItemModel>(entity =>
            {
                entity.HasOne(i => i.Order)
                    .WithMany(o => o.Items)
                    .HasForeignKey(i => i.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(i => i.MenuItem)
                    .WithMany()
                    .HasForeignKey(i => i.MenuItemId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_OrderItems_UnitPrice", "[UnitPrice] >= 0");
                    t.HasCheckConstraint("CK_OrderItems_Quantity", "[Quantity] > 0");
                    t.HasCheckConstraint("CK_OrderItems_LineTotal", "[LineTotal] >= 0");
                });
            });

            modelBuilder.Entity<LandingFeatureModel>(entity =>
            {
                entity.HasIndex(f => new { f.Active, f.DisplayOrder });
            });

            var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            modelBuilder.Entity<MenuCategoryModel>().HasData(
                new MenuCategoryModel { id = 1, Name = "Pizzas", Slug = "pizzas", Description = "Hand-stretched, wood-fired pies", DisplayOrder = 1, Active = true, CreatedAt = seedDate, UpdatedAt = seedDate },
                new MenuCategoryModel { id = 2, Name = "Sides", Slug = "sides", Description = "Shareable sides and dips", DisplayOrder = 2, Active = true, CreatedAt = seedDate, UpdatedAt = seedDate },
                new MenuCategoryModel { id = 3, Name = "Drinks", Slug = "drinks", Description = "Chilled soft drinks", DisplayOrder = 3, Active = true, CreatedAt = seedDate, UpdatedAt = seedDate },
                new MenuCategoryModel { id = 4, Name = "Desserts", Slug = "desserts", Description = "Sweet finishes", DisplayOrder = 4, Active = true, CreatedAt = seedDate, UpdatedAt = seedDate });

            modelBuilder.Entity<MenuItemModel>().HasData(
                new MenuItemModel
                {
                    id = 1,
                    Name = "Pepperoni Feast",
                    Description = "Double pepperoni, mozzarella, tomato sauce",
                    Price = 15,
                    CategoryId = 1,
                    ImageUrl = "https://images.unsplash.com/photo-1628840042765-356cda07504e?w=600&auto=format&fit=crop&q=80",
                    Tag = "Hot",
                    IsAvailable = true,
                    DisplayOrder = 1,
                    Active = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new MenuItemModel
                {
                    id = 2,
                    Name = "Margherita Classic",
                    Description = "Fresh basil, mozzarella, olive oil",
                    Price = 13,
                    CategoryId = 1,
                    ImageUrl = "https://images.unsplash.com/photo-1604382354936-07c5d9983bd3?w=600&auto=format&fit=crop&q=80",
                    Tag = "Veg",
                    IsAvailable = true,
                    DisplayOrder = 2,
                    Active = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new MenuItemModel
                {
                    id = 3,
                    Name = "BBQ Chicken Supreme",
                    Description = "Grilled chicken, red onions, smoked bacon",
                    Price = 16,
                    CategoryId = 1,
                    ImageUrl = "https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?w=600&auto=format&fit=crop&q=80",
                    Tag = null,
                    IsAvailable = true,
                    DisplayOrder = 3,
                    Active = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new MenuItemModel
                {
                    id = 4,
                    Name = "Veggie Garden",
                    Description = "Bell peppers, red onions, mushrooms, black olives and sweet corn",
                    Price = 14,
                    CategoryId = 1,
                    ImageUrl = "https://images.unsplash.com/photo-1513104890138-7c749659a591?w=600&auto=format&fit=crop&q=80",
                    Tag = "Veg",
                    IsAvailable = true,
                    DisplayOrder = 4,
                    Active = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new MenuItemModel
                {
                    id = 5,
                    Name = "Garlic Breadsticks",
                    Description = "Baked dough brushed with garlic butter",
                    Price = 6,
                    CategoryId = 2,
                    ImageUrl = "https://images.unsplash.com/photo-1541592106381-b31e9677c0e5?w=600&auto=format&fit=crop&q=80",
                    Tag = "Side",
                    IsAvailable = false,
                    DisplayOrder = 1,
                    Active = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new MenuItemModel
                {
                    id = 6,
                    Name = "Garlic Wings (8pcs)",
                    Description = "Crispy chicken wings tossed in garlic butter and parmesan",
                    Price = 9,
                    CategoryId = 2,
                    ImageUrl = "https://images.unsplash.com/photo-1567620832903-9fc6debc209f?w=600&auto=format&fit=crop&q=80",
                    Tag = "Crispy",
                    IsAvailable = true,
                    DisplayOrder = 2,
                    Active = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new MenuItemModel
                {
                    id = 7,
                    Name = "Cheesy Garlic Bread",
                    Description = "Freshly baked bread topped with garlic butter and melted mozzarella",
                    Price = 6,
                    CategoryId = 2,
                    ImageUrl = "https://images.unsplash.com/photo-1619740455993-9e612b1af08a?w=600&auto=format&fit=crop&q=80",
                    Tag = "Shareable",
                    IsAvailable = true,
                    DisplayOrder = 3,
                    Active = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new MenuItemModel
                {
                    id = 8,
                    Name = "Coca-Cola (330ml)",
                    Description = "Chilled original taste soft drink",
                    Price = 3,
                    CategoryId = 3,
                    ImageUrl = "https://images.unsplash.com/photo-1622483767028-3f66f32aef97?w=600&auto=format&fit=crop&q=80",
                    Tag = null,
                    IsAvailable = true,
                    DisplayOrder = 1,
                    Active = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new MenuItemModel
                {
                    id = 9,
                    Name = "Choco Lava Cake",
                    Description = "Warm chocolate cake with a molten center",
                    Price = 5,
                    CategoryId = 4,
                    ImageUrl = "https://images.unsplash.com/photo-1606313564200-e75d5e30476c?w=600&auto=format&fit=crop&q=80",
                    Tag = "Popular",
                    IsAvailable = true,
                    DisplayOrder = 1,
                    Active = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                });

            modelBuilder.Entity<LandingFeatureModel>().HasData(
                new LandingFeatureModel
                {
                    id = 1,
                    Icon = "bi-egg-fried",
                    Title = "Dough made today",
                    Description = "Slow-proofed for 48 hours, stretched by hand every morning.",
                    DisplayOrder = 1,
                    Active = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new LandingFeatureModel
                {
                    id = 2,
                    Icon = "bi-fire",
                    Title = "Wood-fired flavour",
                    Description = "A 400°C stone oven gives every slice its blistered, smoky crust.",
                    DisplayOrder = 2,
                    Active = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new LandingFeatureModel
                {
                    id = 3,
                    Icon = "bi-bicycle",
                    Title = "Hot to your door",
                    Description = "Insulated delivery bags keep your pizza oven-hot all the way home.",
                    DisplayOrder = 3,
                    Active = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                });

        }
    }
}
