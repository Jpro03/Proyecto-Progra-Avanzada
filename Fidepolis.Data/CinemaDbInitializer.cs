using Fidepolis.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fidepolis.Data;

public static class CinemaDbInitializer
{
    private const int DaysToGenerate = 7;
    private static readonly int[] Hours = [14, 18, 21];

    public static void Initialize(CinemaDbContext db)
    {
        // Crea la base de datos y aplica las migraciones pendientes
        db.Database.Migrate();

        if (!db.Movies.Any())
        {
            db.Movies.AddRange(
                new Movie(0, "Horizonte Infinito", "Ciencia ficción", "+12", 128, "Una tripulación descubre una señal misteriosa al borde del sistema solar y debe decidir si responde.", "/images/horizonte.svg"),
                new Movie(0, "La Última Llave", "Suspenso", "+15", 110, "Un antiguo secreto familiar aparece cuando una joven encuentra una llave que abre una habitación olvidada.", "/images/llave.svg"),
                new Movie(0, "Risas en Ruta", "Comedia", "Todo público", 96, "Tres amigos emprenden un viaje improvisado lleno de encuentros y situaciones inesperadas.", "/images/risas.svg"),
                new Movie(0, "Reino de Cristal", "Fantasía", "+7", 119, "Una aprendiz de guardiana deberá devolver la luz a un reino escondido entre montañas.", "/images/reino.svg"),
                new Movie(0, "El Caso del Faro", "Misterio", "+12", 104, "Una investigadora llega a un pueblo costero para descifrar extrañas pistas de un faro.", "/images/faro.svg"),
                new Movie(0, "A Toda Velocidad", "Acción", "+12", 115, "Una piloto novata compite contra el tiempo para recuperar un invento perdido.", "/images/velocidad.svg"));
            db.SaveChanges();
        }

        // Si ya no quedan funciones futuras se generan las de los proximos dias
        if (!db.Showtimes.Any(showtime => showtime.StartsAt > DateTime.Now))
        {
            AddShowtimes(db, DateTime.Today);
            db.SaveChanges();
        }
    }

    private static void AddShowtimes(CinemaDbContext db, DateTime firstDay)
    {
        var movies = db.Movies.ToList();
        for (var day = 0; day < DaysToGenerate; day++)
        {
            foreach (var movie in movies)
            {
                var hour = Hours[(movie.Id + day) % Hours.Length];
                var room = $"Sala {(movie.Id % 3) + 1}";
                var language = movie.Id % 2 == 0 ? "Subtitulada" : "Doblada";
                var price = 3200m + (movie.Id % 3) * 500m;
                db.Showtimes.Add(new Showtime(0, movie.Id, firstDay.AddDays(day).AddHours(hour), room, language, price));
            }
        }
    }
}
