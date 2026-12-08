using Fidepolis.Business;
using Fidepolis.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
namespace Fidepolis.Web.Controllers;
public sealed class MoviesController(ICinemaService cinema) : Controller
{
    [HttpGet]
    public IActionResult Index(string? search, string? genre) => View(new CatalogVm
    {
        Search = search ?? "", Genre = genre ?? "", Genres = cinema.Genres(), Movies = cinema.SearchMovies(search, genre)
    });
    [HttpGet]
    public IActionResult Details(int id)
    {
        var movie = cinema.FindMovie(id);
        if (movie is null) return NotFound();
        return View(new MovieDetailVm { Movie = movie, Showtimes = cinema.GetShowtimesWithAvailability(id) });
    }
}
