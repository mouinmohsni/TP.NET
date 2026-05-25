using MovieAppTp4.Models;
namespace MovieAppTp4.Service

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