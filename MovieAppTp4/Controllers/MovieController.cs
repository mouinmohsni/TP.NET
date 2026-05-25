using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MovieAppTp4.Models;
using MovieAppTp4.Repositories;
using MovieAppTp4.Service;


namespace MovieAppTp4.Controllers;

public class MovieController : Controller
{
     //private readonly IMovieRepository _movieRepository;
    private readonly IGenreService _genreService;

    private readonly IMovieService _movieService;

     public MovieController(IMovieService movieService,IGenreService genreService)
    {
        _genreService = genreService;
        _movieService = movieService;
    }
    public IActionResult Index(string sortOrder, int? pageNumber)
    {
        var movies = _movieService.GetMoviesWithGenres();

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
        var movie = _movieService.GetById(id);
        if (movie == null) return NotFound();
        return View(movie);
    }

    public IActionResult Create()
    {
        var genre = _genreService.GetAll();
         ViewBag.genre = genre.Select(m => new SelectListItem()
            {
                Text = m.Name,
                Value = m.Id.ToString()
            });

        return View();
    }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Create(Movie movie ,IFormFile? file)
        {
            Console.WriteLine("--- DÉBUT DE L'ACTION CREATE ---");
    
    if (file == null) {
        Console.WriteLine("ERREUR : Le fichier est NULL !");
    } else {
        Console.WriteLine($"FICHIER REÇU : {file.FileName}, Taille : {file.Length} octets");
    }
         
            if(!ModelState.IsValid)
            {
                var genre = _genreService.GetAll();
                ViewBag.genre = genre.Select(m => new SelectListItem()
                {
                    Text = m.Name,
                    Value = m.Id.ToString()
                });


                ViewBag.Errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage).ToList();


                return View();
            }

            if (file != null && file.Length > 0)
            {
                // 1. Définir le dossier de destination (wwwroot/images)
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                
                // Créer le dossier s'il n'existe pas
                if (!Directory.Exists(uploadsFolder)) 
                {
                    Directory.CreateDirectory(uploadsFolder);
                }
                                // 2. Créer un nom de fichier unique pour éviter les doublons
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // 3. Copier le fichier sur le serveur
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }
                 Console.WriteLine("===========> IMAGE REÇUE : " + file.FileName);
                // 4. Enregistrer le NOM du fichier dans le modèle Movie
                movie.PhotoPath = uniqueFileName;
            }else 
            {
                // AJOUTEZ CELLE-CI POUR VOIR SI ÇA ÉCHOUE
                Console.WriteLine("================> AUCUN FICHIER REÇU !");
            }

           

            _movieService.Insert(movie);
            _movieService.Save();

            return RedirectToAction(nameof(Index));
        }


}