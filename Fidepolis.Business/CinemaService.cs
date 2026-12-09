using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Fidepolis.Data;
using Fidepolis.Entities;
namespace Fidepolis.Business;
public sealed class CinemaService(ICinemaRepository repository) : ICinemaService
{
    private const int SeatsPerRoom = 40;
    private const int MaxSeatsPerPurchase = 6;

    private static readonly object PurchaseLock = new();
    private static readonly Regex SeatPattern = new("^[A-E][1-8]$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    public IReadOnlyList<Movie> SearchMovies(string? text, string? genre) => repository.GetMovies()
        .Where(m => (string.IsNullOrWhiteSpace(text) || m.Title.Contains(text.Trim(), StringComparison.OrdinalIgnoreCase))
                 && (string.IsNullOrWhiteSpace(genre) || string.Equals(m.Genre, genre, StringComparison.OrdinalIgnoreCase)))
        .ToList();
    public IReadOnlyList<string> Genres() => repository.GetMovies().Select(m => m.Genre).Distinct().OrderBy(x => x).ToList();
    public Movie? FindMovie(int id) => repository.GetMovies().FirstOrDefault(m => m.Id == id);
    public Showtime? FindShowtime(int id) => repository.GetShowtimes().FirstOrDefault(s => s.Id == id);
    public IReadOnlyList<Showtime> MovieShowtimes(int movieId) => repository.GetShowtimes().Where(s => s.MovieId == movieId && IsOpen(s)).OrderBy(s => s.StartsAt).ToList();

    // Una funcion se puede elegir si no ha comenzado y no esta agotada
    public IReadOnlyList<ShowtimeAvailability> GetShowtimesWithAvailability(int movieId) =>
        MovieShowtimes(movieId)
            .Select(showtime => new ShowtimeAvailability(showtime, IsOpen(showtime) && Occupied(showtime.Id).Count < SeatsPerRoom))
            .ToList();

    public bool IsOpen(Showtime s) => s.StartsAt > DateTime.Now;
    public IReadOnlySet<string> Occupied(int showtimeId) => repository.GetPurchases().Where(p => p.ShowtimeId == showtimeId && !p.IsCanceled).SelectMany(p => p.Seats).ToHashSet(StringComparer.Ordinal);
    public IReadOnlyList<string> ParseSeats(string? csv) => (csv ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(x => x.ToUpperInvariant()).ToList();

    // Quita de la seleccion los asientos que ya estan ocupados y respeta el maximo por compra
    public IReadOnlyList<string> CleanSelection(int showtimeId, string? selected)
{
    var occupied = Occupied(showtimeId);

    return ParseSeats(selected)
        .Where(seat => SeatPattern.IsMatch(seat))
        .Distinct(StringComparer.Ordinal)
        .Where(seat => !occupied.Contains(seat))
        .Take(MaxSeatsPerPurchase)
        .ToList();
}

    public decimal CalculateTotal(Showtime showtime, int seatCount) => showtime.Price * seatCount;

    public string? ValidateSelection(int showtimeId, IReadOnlyList<string> seats)
    {
        var showtime = FindShowtime(showtimeId);
        if (showtime is null) return "La función no existe.";
        if (!IsOpen(showtime)) return "La función ya comenzó.";
        if (seats.Count < 1 || seats.Count > MaxSeatsPerPurchase) return $"Seleccioná entre 1 y {MaxSeatsPerPurchase} asientos.";
        if (seats.Any(seat => !SeatPattern.IsMatch(seat)) ||
        seats.Distinct(StringComparer.Ordinal).Count() != seats.Count)
        {
            return "La selección de asientos no es válida.";
        }
        var occupied = Occupied(showtimeId);
        if (seats.Any(seat => occupied.Contains(seat)))
            return "Uno o más asientos ya están ocupados. Volvé a seleccionar.";
        return null;
    }
    public (Purchase?, string?) Buy(int showtimeId, IReadOnlyList<string> seats, string name, string email)
    {
        lock (PurchaseLock)
        {
            var error = ValidateSelection(showtimeId, seats);
            if (error is not null) return (null, error);
            var showtime = FindShowtime(showtimeId)!;
            var purchases = repository.GetPurchases().ToList();
            string code;
            do { code = "FID-" + Convert.ToHexString(RandomNumberGenerator.GetBytes(5)); }
            while (purchases.Any(p => p.Code == code));
            var purchase = new Purchase
            {
                Code = code, ShowtimeId = showtimeId, Seats = seats.OrderBy(s => s).ToList(),
                BuyerName = name.Trim(), BuyerEmail = email.Trim(), PricePerSeat = showtime.Price,
                Total = CalculateTotal(showtime, seats.Count), PurchasedAt = DateTime.Now
            };
            repository.AddPurchase(purchase);
            return (purchase, null);
        }
    }
    public Purchase? FindPurchase(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return null;
        lock (PurchaseLock) return repository.GetPurchases().FirstOrDefault(p => p.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase));
    }
    // Solo se puede cancelar una compra activa cuya funcion no ha comenzado
    public bool CanCancel(Purchase purchase)
    {
        var showtime = FindShowtime(purchase.ShowtimeId);
        return !purchase.IsCanceled && showtime is not null && IsOpen(showtime);
    }

    public bool Cancel(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return false;
        lock (PurchaseLock)
        {
            var purchases = repository.GetPurchases().ToList();
            var purchase = purchases.FirstOrDefault(p => p.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase));
            if (purchase is null || !CanCancel(purchase)) return false;
            purchase.IsCanceled = true;
            repository.UpdatePurchase(purchase);
            return true;
        }
    }
}
