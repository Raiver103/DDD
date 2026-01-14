using DDD.Domain;
using Microsoft.EntityFrameworkCore;

namespace DDD.Infrastructure
{
    public class OrderDbContext : DbContext
    {
        public DbSet<Order> Orders { get; set; }

        public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>(b =>
            {
                b.ToTable("Orders");
                b.HasKey(x => x.Id);

                b.Property(x => x.Id).ValueGeneratedNever();

                b.OwnsOne(x => x.ShippingAddress, a =>
                {
                    a.Property(p => p.City).HasColumnName("ShippingCity");
                    a.Property(p => p.Street).HasColumnName("ShippingStreet");
                    a.Property(p => p.ZipCode).HasColumnName("ShippingZip");
                });

                b.HasMany(x => x.Items)
                 .WithOne()
                 .HasForeignKey("OrderId")
                 .OnDelete(DeleteBehavior.Cascade);

                var navigation = b.Metadata.FindNavigation(nameof(Order.Items));
                navigation?.SetPropertyAccessMode(PropertyAccessMode.Field);
            });

            modelBuilder.Entity<OrderItem>(b =>
            {
                b.ToTable("OrderItems");
                b.HasKey(x => x.Id);

                b.Property(x => x.Id).ValueGeneratedNever();

                b.OwnsOne(x => x.Price, m =>
                {
                    m.Property(p => p.Amount).HasColumnName("PriceAmount");
                    m.Property(p => p.Currency).HasColumnName("PriceCurrency");
                });
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
