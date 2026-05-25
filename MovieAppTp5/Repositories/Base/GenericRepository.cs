using Microsoft.EntityFrameworkCore;
using MovieAppTp5.Models;

namespace MovieAppTp5.Repositories.Base
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly ApplicationdbContext _context; // Votre DbContext
        private readonly DbSet<T> _dbSet;

        public GenericRepository(ApplicationdbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>(); // On récupère la table correspondant au type T
        }
        public IEnumerable<T> GetAll()
        {
            return _dbSet.ToList();
        }

        public T? GetById(object id)
        {
            return _dbSet.Find(id);

        }

        public void Insert(T obj)
        {
            _dbSet.Add(obj);
        }

        public void Update(T obj)
        {
            _dbSet.Attach(obj);
            _context.Entry(obj).State = EntityState.Modified;
        }

        public void Delete(object id)
        {
            T? existing = _dbSet.Find(id);
            if (existing != null)
            {
                _dbSet.Remove(existing);
            }
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}