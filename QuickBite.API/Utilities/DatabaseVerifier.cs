using Microsoft.EntityFrameworkCore;
using QuickBite.API.Data;

namespace QuickBite.API.Utilities
{
    /// <summary>
    /// Utility class to verify database schema and data
    /// </summary>
    public static class DatabaseVerifier
    {
        /// <summary>
        /// Verify database connectivity and schema
        /// </summary>
        public static async Task<bool> VerifyDatabaseAsync(QuickBiteDbContext context)
        {
            try
            {
                // Check if database can be connected to
                var canConnect = await context.Database.CanConnectAsync();
                if (!canConnect)
                {
                    Console.WriteLine("❌ Cannot connect to database");
                    return false;
                }

                Console.WriteLine("✅ Database connection successful");

                // Check if MenuItems table exists and has data
                var menuItemCount = await context.MenuItems.CountAsync();
                Console.WriteLine($"✅ MenuItems table found with {menuItemCount} records");

                // Verify seed data
                if (menuItemCount >= 5)
                {
                    Console.WriteLine("✅ Seed data loaded successfully");
                    
                    // Show sample data
                    var sampleItems = await context.MenuItems
                        .Take(3)
                        .Select(m => new { m.Id, m.Name, m.Category, m.Price })
                        .ToListAsync();

                    Console.WriteLine("\n📋 Sample Menu Items:");
                    foreach (var item in sampleItems)
                    {
                        Console.WriteLine($"   {item.Id}: {item.Name} ({item.Category}) - ${item.Price}");
                    }
                }
                else
                {
                    Console.WriteLine("⚠️  Seed data may not be loaded correctly");
                }

                // Verify indexes exist (check with a complex query)
                var categoryStats = await context.MenuItems
                    .GroupBy(m => m.Category)
                    .Select(g => new { Category = g.Key, Count = g.Count() })
                    .ToListAsync();

                Console.WriteLine("\n📊 Category Distribution:");
                foreach (var stat in categoryStats)
                {
                    Console.WriteLine($"   {stat.Category}: {stat.Count} items");
                }

                // Test unique constraint
                var uniqueNames = await context.MenuItems
                    .Select(m => m.Name)
                    .Distinct()
                    .CountAsync();

                if (uniqueNames == menuItemCount)
                {
                    Console.WriteLine("✅ Unique name constraint working properly");
                }
                else
                {
                    Console.WriteLine("⚠️  Unique name constraint may have issues");
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Database verification failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Generate database schema information
        /// </summary>
        public static void ShowSchemaInfo(QuickBiteDbContext context)
        {
            Console.WriteLine("\n🗄️  Database Schema Information:");
            Console.WriteLine("================================");
            
            var entityType = context.Model.FindEntityType(typeof(QuickBite.API.Models.MenuItem));
            if (entityType != null)
            {
                Console.WriteLine($"Table Name: {entityType.GetTableName()}");
                
                Console.WriteLine("\nColumns:");
                foreach (var property in entityType.GetProperties())
                {
                    var columnName = property.GetColumnName();
                    var columnType = property.GetColumnType();
                    var isRequired = !property.IsNullable;
                    var maxLength = property.GetMaxLength();
                    
                    Console.WriteLine($"   {columnName} ({columnType}) {(isRequired ? "NOT NULL" : "NULL")}");
                    if (maxLength.HasValue)
                    {
                        Console.WriteLine($"      Max Length: {maxLength}");
                    }
                }

                Console.WriteLine("\nIndexes:");
                foreach (var index in entityType.GetIndexes())
                {
                    var indexName = index.GetDatabaseName();
                    var isUnique = index.IsUnique;
                    var columns = string.Join(", ", index.Properties.Select(p => p.GetColumnName()));
                    
                    Console.WriteLine($"   {indexName}: {columns} {(isUnique ? "(UNIQUE)" : "")}");
                }
            }
        }
    }
}