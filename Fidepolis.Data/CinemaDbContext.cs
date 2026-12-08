using Fidepolis.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fidepolis.Data;

public sealed class CinemaDbContext(DbContextOptions<CinemaDbContext> options) : DbContext(options)
{
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Showtime> Showtimes => Set<Showtime>();
    public DbSet<Purchase> Purchases => Set<Purchase>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Showtime>()
            .HasOne<Movie>()
            .WithMany()
            .HasForeignKey(showtime => showtime.MovieId);

        // El codigo de confirmacion identifica cada compra
        modelBuilder.Entity<Purchase>().HasKey(purchase => purchase.Code);

        modelBuilder.Entity<Purchase>()
            .HasOne<Showtime>()
            .WithMany()
            .HasForeignKey(purchase => purchase.ShowtimeId);
    }
}
