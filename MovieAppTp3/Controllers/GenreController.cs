using Microsoft.AspNetCore.Mvc;
using MovieAppTp3.Models;
namespace MovieAppTp2.Controllers
{
    public class GenreController : Controller
    {
        private readonly ApplicationdbContext _bd;
        public GenreController(ApplicationdbContext context)
        {
            _bd = context;
        }
        public IActionResult Index()
        {
            var genres = _bd.Genres.ToList();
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

            _bd.Genres.Add(genre);

            _bd.SaveChanges();

            // On redirige vers la liste pour voir le résultat
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(Guid id)
        {
            var genre = _bd.Genres.Find(id);

            if (genre == null) return NotFound();

            return View(genre);
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Genre genre)
        {
            _bd.Genres.Update(genre);
            _bd.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(Guid id)
        {
            var genre = _bd.Genres.Find(id);
            if (genre == null) return NotFound();
            
            return View(genre); 
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            var genre = _bd.Genres.Find(id);
            if (genre != null)
            {
                _bd.Genres.Remove(genre);
                _bd.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }



        public IActionResult DeleteDirect (Guid id)
        {
            var genre = _bd.Genres.Find(id);

            if (genre == null) return NotFound();

            _bd.Genres.Remove(genre);
            _bd.SaveChanges();

            return RedirectToAction(nameof(Index));
        }


        
    }
}