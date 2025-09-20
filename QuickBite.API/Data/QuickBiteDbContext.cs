using Microsoft.EntityFrameworkCore;
using QuickBite.API.Models;

namespace QuickBite.API.Data
{
    /// <summary>
    /// Database context for QuickBite application
    /// </summary>
    public class QuickBiteDbContext : DbContext
    {
        public QuickBiteDbContext(DbContextOptions<QuickBiteDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Menu items table
        /// </summary>
        public DbSet<MenuItem> MenuItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure MenuItem entity with advanced SQLite optimizations
            modelBuilder.Entity<MenuItem>(entity =>
            {
                // Primary Key Configuration
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                
                // Name Configuration
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnType("NVARCHAR(100)");

                // Description Configuration
                entity.Property(e => e.Description)
                    .HasMaxLength(500)
                    .HasColumnType("NVARCHAR(500)");

                // Price Configuration with proper decimal precision for currency
                entity.Property(e => e.Price)
                    .IsRequired()
                    .HasColumnType("DECIMAL(10,2)")
                    .HasPrecision(10, 2);

                // Category Configuration
                entity.Property(e => e.Category)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnType("NVARCHAR(50)");

                // DietaryTag Configuration
                entity.Property(e => e.DietaryTag)
                    .HasMaxLength(100)
                    .HasColumnType("NVARCHAR(100)");

                // Timestamp Configuration
                entity.Property(e => e.CreatedAt)
                    .IsRequired()
                    .HasColumnType("DATETIME")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.UpdatedAt)
                    .IsRequired()
                    .HasColumnType("DATETIME")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                // IsAvailable Configuration
                entity.Property(e => e.IsAvailable)
                    .IsRequired()
                    .HasColumnType("BOOLEAN")
                    .HasDefaultValue(true);

                // OrderCount Configuration
                entity.Property(e => e.OrderCount)
                    .IsRequired()
                    .HasColumnType("INTEGER")
                    .HasDefaultValue(0);

                // AverageRating Configuration
                entity.Property(e => e.AverageRating)
                    .HasColumnType("DECIMAL(2,1)")
                    .HasPrecision(2, 1);

                // Indexes for better query performance
                entity.HasIndex(e => e.Category)
                    .HasDatabaseName("IX_MenuItems_Category");
                
                entity.HasIndex(e => e.DietaryTag)
                    .HasDatabaseName("IX_MenuItems_DietaryTag");
                
                entity.HasIndex(e => e.IsAvailable)
                    .HasDatabaseName("IX_MenuItems_IsAvailable");

                entity.HasIndex(e => e.Price)
                    .HasDatabaseName("IX_MenuItems_Price");

                // Composite index for category + availability
                entity.HasIndex(e => new { e.Category, e.IsAvailable })
                    .HasDatabaseName("IX_MenuItems_Category_IsAvailable");

                // Unique constraint on name (no duplicate menu item names)
                entity.HasIndex(e => e.Name)
                    .IsUnique()
                    .HasDatabaseName("IX_MenuItems_Name_Unique");

                // Table configuration
                entity.ToTable("MenuItems");
            });

            // Enhanced seed data with more comprehensive examples
            var seedData = new List<MenuItem>
            {
                new MenuItem
                {
                    Id = 1,
                    Name = "Classic Burger",
                    Description = "Juicy beef patty with lettuce, tomato, cheese, and special sauce",
                    Price = 12.99m,
                    Category = "Main Course",
                    DietaryTag = null,
                    IsAvailable = true,
                    OrderCount = 45,
                    AverageRating = 4.2m,
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-5)
                },
                new MenuItem
                {
                    Id = 2,
                    Name = "Caesar Salad",
                    Description = "Fresh romaine lettuce with parmesan cheese, croutons, and caesar dressing",
                    Price = 9.99m,
                    Category = "Salad",
                    DietaryTag = "Vegetarian",
                    IsAvailable = true,
                    OrderCount = 32,
                    AverageRating = 4.5m,
                    CreatedAt = DateTime.UtcNow.AddDays(-25),
                    UpdatedAt = DateTime.UtcNow.AddDays(-2)
                },
                new MenuItem
                {
                    Id = 3,
                    Name = "Vegan Buddha Bowl",
                    Description = "Quinoa, roasted vegetables, avocado, and tahini dressing",
                    Price = 14.99m,
                    Category = "Main Course",
                    DietaryTag = "Vegan",
                    IsAvailable = true,
                    OrderCount = 28,
                    AverageRating = 4.7m,
                    CreatedAt = DateTime.UtcNow.AddDays(-20),
                    UpdatedAt = DateTime.UtcNow.AddDays(-1)
                },
                new MenuItem
                {
                    Id = 4,
                    Name = "Gluten-Free Pizza",
                    Description = "Wood-fired pizza with gluten-free crust, fresh mozzarella, and basil",
                    Price = 16.99m,
                    Category = "Pizza",
                    DietaryTag = "Gluten-Free",
                    IsAvailable = true,
                    OrderCount = 19,
                    AverageRating = 4.3m,
                    CreatedAt = DateTime.UtcNow.AddDays(-15),
                    UpdatedAt = DateTime.UtcNow
                },
                new MenuItem
                {
                    Id = 5,
                    Name = "Spicy Thai Curry",
                    Description = "Aromatic red curry with coconut milk, vegetables, and jasmine rice",
                    Price = 13.99m,
                    Category = "Main Course",
                    DietaryTag = "Spicy",
                    IsAvailable = false, // Currently not available
                    OrderCount = 41,
                    AverageRating = 4.6m,
                    CreatedAt = DateTime.UtcNow.AddDays(-35),
                    UpdatedAt = DateTime.UtcNow.AddDays(-3)
                }
            };

            modelBuilder.Entity<MenuItem>().HasData(seedData);
        }
    }
}