using Microsoft.AspNetCore.Mvc;
using AspNetCoreFirstApp.Models ;

namespace AspCoreFirstApp2526.Controllers
{
 public class MovieController : Controller
    {
 // GET: /<controller>/
        public IActionResult Index(){

            Movie movie = new Movie { Id = 1, Name = "Movie 1"};

            List<Movie> movies = new List<Movie>()
            { 
                movie,
                new Movie { Id=2, Name="Movie 2" },
                new Movie { Id=3, Name="Movie 3" },
                new Movie { Id=4, Name="Movie 4" },
            };

            return View(movies);
        }

        public IActionResult Edit(int id)
        {
        return Content("Test Id " + id);
        }

        [Route("Movie/released/{year}/{month}")]
        public IActionResult ByRelease(int year ,int month)
        {
            return Content("le mois est " + month + " l'anne est "+year);
        }

        public IActionResult Detail( int id)
        {
            var film = Movie.GetMovies().FirstOrDefault(m => m.Id == id);
            if (film == null)
                {
                    return NotFound(); // Affiche une erreur 404 si l'ID n'existe pas
                }

            return View(film);
        }
    }
}