using MovieAppTp5.Models;
namespace MovieAppTp5.Service

{
    public interface IGenreService
    {

         public IEnumerable<Genre> GetAll();

        public Genre? GetById(object id);

        public void Insert(Genre genre);

        public void update(Genre genre);
        

        public void Save();

        public void Delete(object id);
    }
}