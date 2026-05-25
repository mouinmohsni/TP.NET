using MovieAppTp4.Models;
using MovieAppTp4.Repositories.Movies;




namespace MovieAppTp4.Service
{

    public class MovieService : IMovieService
    {
             private IMovieRepository _movieRepository ;

        public MovieService(IMovieRepository movieRepository)
        {
            _movieRepository=movieRepository;
        }

        public IEnumerable<Movie> GetMoviesWithGenres()
        {
           return _movieRepository.GetMoviesWithGenres();
        }

        public IEnumerable<Movie> GetAll()
        {
           return _movieRepository.GetAll();
        }

        public Movie? GetById(object id)
        {
            return _movieRepository.GetById(id);
        }

        public void Insert(Movie movie)
        {
            _movieRepository.Insert(movie);
        }

         public void update(Movie movie)
        {
            _movieRepository.Update(movie);
        }

        public void Save()
        {
            _movieRepository.Save();
        }

        public void Delete(object id)
        {
            _movieRepository.Delete(id);
        }

    }
}