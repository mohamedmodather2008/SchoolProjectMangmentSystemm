using Microsoft.EntityFrameworkCore;
using SchoolProjectMangmentSystemm.Interface;
using SchoolProjectMangmentSystemm.models;

namespace SchoolProjectMangmentSystemm.Repo
{
    public class GenricRepo<T> : IGenric<T> where T : class
    {
        private readonly AppDbContxt _db;
        private readonly DbSet<T> _dbSet;
        public GenricRepo(AppDbContxt db)
        {
            _db = db;
            _dbSet = _db.Set<T>();
            
        }
        public async Task Add(T item)
        {
           await _dbSet.AddAsync(item);
            await _db.SaveChangesAsync();
        }

        public async Task<List<T>> GetAll()
        {
           return await _dbSet.ToListAsync();
        }

        public async Task<T> GetById(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task Remove(int id)
        {
          var r = await _dbSet.FindAsync(id);
            if (r != null) 
            {

                _dbSet.Remove(r);
                await _db.SaveChangesAsync();
            
            }
        }

        public async Task update(T item)
        {
               _dbSet.Update(item);
            await _db.SaveChangesAsync();
        }
    }
}
