
using MovieAppTp4.Models;
using MovieAppTp4.Repositories.Base;


namespace MovieAppTp4.Repositories.Movies
{
    public interface IMovieRepository : IGenericRepository<Movie>
    {
        IEnumerable<Movie> GetMoviesWithGenres();
    }
}