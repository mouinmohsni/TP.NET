
using MovieAppTp4.Models;

using MovieAppTp4.Repositories.Genres;

namespace MovieAppTp4.Service
{
    
    public class GenreService : IGenreService
    {
        private IGenreRepository _genreRepository ;

        public GenreService(IGenreRepository genreRepository)
        {
            _genreRepository = genreRepository ;
        }

       

         public IEnumerable<Genre> GetAll()
        {
            return _genreRepository.GetAll();
        }

        public Genre? GetById(object id)
        {
            return _genreRepository.GetById(id);
        }

        public void update(Genre genre)
        {
            _genreRepository.Update(genre);
        }

        public void Insert(Genre genre)
        {
            _genreRepository.Insert(genre);
        }

        public void Save()
        {
            _genreRepository.Save();
        }

        public void Delete(object id)
        {
            _genreRepository.Delete(id);
        }
    }
}