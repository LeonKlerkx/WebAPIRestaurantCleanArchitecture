using CleanArchitectureRestaurant.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitectureRestaurant.Infrastructure.Persistence;

internal class RestaurantDbContext(DbContextOptions<RestaurantDbContext> options) : DbContext(options)
{
    internal DbSet<Restaurant> Restaurants { get; set; }
    internal DbSet<Dish> Dishes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Restaurant>()
            .OwnsOne(r => r.Address); // één adres hoort bij één restaurant. Er wordt géén aparte tabel van de klasse Address gemaakt.

        modelBuilder.Entity<Restaurant>()
            .HasMany(r => r.Dishes) // één restaurant heeft meerdere dishes.
            .WithOne() // één dish heeft één restaurant. veel-op-één relatie.
            .HasForeignKey(d => d.RestaurantId);
    }
}
