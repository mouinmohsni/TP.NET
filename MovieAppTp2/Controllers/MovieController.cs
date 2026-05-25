using Microsoft.AspNetCore.Mvc;
namespace MovieAppTp2.Controllers;

using Microsoft.EntityFrameworkCore;
using MovieAppTp2.Models;

public class MovieController : Controller
{
     private readonly ApplicationdbContext _context;

     public MovieController(ApplicationdbContext context)
    {
        _context = context;
    }
    public IActionResult Index(string sortOrder, int? pageNumber)
    {
        var movies = _context.Movies.Include(m => m.Genre).AsQueryable();

        ViewBag.CurrentSort = sortOrder;
        movies = sortOrder == "name_desc" ? movies.OrderByDescending(m => m.Name) : movies.OrderBy(m => m.Name);

        int pageSize = 3; // Nombre de films par page
    int pageIndex = pageNumber ?? 1; // Si pas de page précisée, on prend la 1ère

    // Calcul du nombre total de pages
    int totalMovies = movies.Count();
    int totalPages = (int)Math.Ceiling(totalMovies / (double)pageSize);

    // On envoie les infos à la vue
    ViewBag.CurrentPage = pageIndex;
    ViewBag.TotalPages = totalPages;

    var paginatedMovies = movies
        .Skip((pageIndex - 1) * pageSize) // On saute les films des pages précédentes
        .Take(pageSize)                   // On prend seulement ceux de la page actuelle
        .ToList(); 


        return View(paginatedMovies);
    }
    public IActionResult Detail(int id)
    {
        var movie = _context.Movies.FirstOrDefault(m => m.Id == id);
        if (movie == null) return NotFound();
        return View(movie);
    }
}