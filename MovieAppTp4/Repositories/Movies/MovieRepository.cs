using Microsoft.EntityFrameworkCore;
using MovieAppTp4.Models;
using MovieAppTp4.Repositories.Base;


namespace MovieAppTp4.Repositories.Movies{
    public class MovieRepository : GenericRepository<Movie>, IMovieRepository
    {
        private readonly ApplicationdbContext _context;

        public MovieRepository(ApplicationdbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<Movie> GetMoviesWithGenres()
        {
            // Ici on peut enfin utiliser .Include() !
            return _context.Movies.Include(m => m.Genre).ToList();
        }
    }
}