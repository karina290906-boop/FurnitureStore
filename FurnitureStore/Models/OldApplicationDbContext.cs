using Microsoft.EntityFrameworkCore;

namespace FurnitureStore.Models
{
    public class OldApplicationDbContext : DbContext
    {
        public OldApplicationDbContext(DbContextOptions<OldApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Furniture> Furnitures { get; set; }

        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>().ToTable("Замовлення");

            base.OnModelCreating(modelBuilder);
        }
    }


}
