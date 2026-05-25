using Microsoft.AspNetCore.Mvc;
using MovieAppTp5.Models;
using MovieAppTp5.Service;
namespace MovieAppTp5.Controllers
{
    public class GenreController : Controller
    {
        private readonly IGenreService _genreService;
        public GenreController(IGenreService genreService)
        {
            _genreService = genreService;
        }
        public IActionResult Index()
        {
            var genres = _genreService.GetAll();
            return View(genres);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Genre genre)
        {
            // On génère un nouvel ID puisque c'est un Guid
            genre.Id = Guid.NewGuid();

            _genreService.Insert(genre);

           _genreService.Save();

            // On redirige vers la liste pour voir le résultat
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(Guid id)
        {
            var genre = _genreService.GetById(id);

            if (genre == null) return NotFound();

            return View(genre);
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Genre genre)
        {
            _genreService.update(genre);
            _genreService.Save();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(Guid id)
        {
            var genre = _genreService.GetById(id);
            if (genre == null) return NotFound();
            
            return View(genre); 
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            var genre = _genreService.GetById(id);
            if (genre != null)
            {
                _genreService.Delete(genre);
                _genreService.Save();
            }
            return RedirectToAction(nameof(Index));
        }



        public IActionResult DeleteDirect (Guid id)
        {
            var genre = _genreService.GetById(id);

            if (genre == null) return NotFound();

            _genreService.Delete(genre);
            _genreService.Save();

            return RedirectToAction(nameof(Index));
        }


        
    }
}