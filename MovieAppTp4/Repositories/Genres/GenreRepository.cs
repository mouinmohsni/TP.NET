using Microsoft.EntityFrameworkCore;
using MovieAppTp4.Models;
using MovieAppTp4.Repositories.Base;

namespace MovieAppTp4.Repositories.Genres

{

    public class GenreRepository : GenericRepository<Genre>,IGenreRepository
    {
         private readonly ApplicationdbContext _context;
        public GenreRepository(ApplicationdbContext context) : base(context)
        {
            _context = context;
        }
        
    }

}