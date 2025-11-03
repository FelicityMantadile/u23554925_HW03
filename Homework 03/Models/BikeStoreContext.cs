using DocumentFormat.OpenXml.Drawing.Charts;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace Homework_03.Models
{
    // Corrected class name (singular "BikeStoreContext")
    public class BikeStoreContext : DbContext
    {
        public BikeStoreContext() : base("name=BikeStoreContext")
        {
            // Performance tuning
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;
        }

        // ======== PRODUCTION SCHEMA ========
        public virtual DbSet<Brand> Brands { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Stock> Stocks { get; set; }

        // ======== SALES SCHEMA ========
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<Staff> StaffMembers { get; set; }
        public virtual DbSet<Store> Stores { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderItem> OrderItems { get; set; }

        // ======== REPORTS (Bonus Feature) ========
        public virtual DbSet<ReportDescription> ReportDescriptions { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Remove pluralization
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            // Map to SQL schemas
            modelBuilder.Entity<Brand>().ToTable("brands", "production");
            modelBuilder.Entity<Category>().ToTable("categories", "production");
            modelBuilder.Entity<Product>().ToTable("products", "production");
            modelBuilder.Entity<Stock>().ToTable("stocks", "production");

            modelBuilder.Entity<Customer>().ToTable("customers", "sales");
            modelBuilder.Entity<Staff>().ToTable("staffs", "sales");
            modelBuilder.Entity<Store>().ToTable("stores", "sales");
            modelBuilder.Entity<Order>().ToTable("orders", "sales");
            modelBuilder.Entity<OrderItem>().ToTable("order_items", "sales");

            // Optional: for your report descriptions table (no schema in SQL script)
            modelBuilder.Entity<ReportDescription>().ToTable("ReportDescriptions");
        }
    }
}
