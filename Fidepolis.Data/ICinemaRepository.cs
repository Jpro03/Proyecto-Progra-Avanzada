using Fidepolis.Entities;
namespace Fidepolis.Data;
public interface ICinemaRepository
{
    IReadOnlyList<Movie> GetMovies();
    IReadOnlyList<Showtime> GetShowtimes();
    IReadOnlyList<Purchase> GetPurchases();
    void AddPurchase(Purchase purchase);
    void UpdatePurchase(Purchase purchase);
}
