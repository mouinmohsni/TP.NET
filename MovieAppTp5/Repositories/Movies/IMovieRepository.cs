
using MovieAppTp5.Models;
using MovieAppTp5.Repositories.Base;


namespace MovieAppTp5.Repositories.Movies
{
    public interface IMovieRepository : IGenericRepository<Movie>
    {
        IEnumerable<Movie> GetMoviesWithGenres();
    }
}