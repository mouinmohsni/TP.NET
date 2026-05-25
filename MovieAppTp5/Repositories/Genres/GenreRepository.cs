using Microsoft.EntityFrameworkCore;
using MovieAppTp5.Models;
using MovieAppTp5.Repositories.Base;

namespace MovieAppTp5.Repositories.Genres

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