using MovieAppTp5.Models;
namespace MovieAppTp5.Service

{
    public interface IMovieService
    {
        public IEnumerable<Movie> GetMoviesWithGenres();

         public IEnumerable<Movie> GetAll();

        public Movie? GetById(object id);

        public void Insert(Movie movie);

         public void update(Movie movie);

        public void Save();

        public void Delete(object id);
    }
}