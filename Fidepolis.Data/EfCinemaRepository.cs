using Fidepolis.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fidepolis.Data;

public sealed class EfCinemaRepository(CinemaDbContext db) : ICinemaRepository
{
    public IReadOnlyList<Movie> GetMovies() => db.Movies.AsNoTracking().ToList();

    public IReadOnlyList<Showtime> GetShowtimes() => db.Showtimes.AsNoTracking().ToList();

    public IReadOnlyList<Purchase> GetPurchases() => db.Purchases.AsNoTracking().ToList();

    public void AddPurchase(Purchase purchase)
    {
        db.Purchases.Add(purchase);
        db.SaveChanges();
    }

    public void UpdatePurchase(Purchase purchase)
    {
        db.Purchases.Update(purchase);
        db.SaveChanges();
    }
}
