using Microsoft.EntityFrameworkCore;

namespace Lab11.Northwind
{
    public class NorthwindContext : DbContext
    {
        public DbSet<Product> Products { get; set; } = null!;

        public NorthwindContext(DbContextOptions<NorthwindContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().ToTable("Products").HasKey(p => p.ProductId);
            base.OnModelCreating(modelBuilder);
        }
    }
}

