using GenericRepo.Interface;
using Microsoft.EntityFrameworkCore;

namespace GenericRepo.Service
{
    public class GenericRepo<T> : IgenericRepo<T> where T : class
    {
        private readonly ApiContext _apiContext;
        private DbSet<T> table = null;
        public GenericRepo(ApiContext apiContext)
        {
            _apiContext = apiContext;
            table = _apiContext.Set<T>();
        }

        public async Task<T> add(T obj)
        {
            if (obj != null)
            {
                var result = table.Add(obj);
                _apiContext.SaveChanges();
                return result.Entity;
            }
            return null;
        }

        public async Task<bool> Delete(int id)
        {
            var result = await table.FindAsync(id);
            if (result != null)
            {
                table.Remove(result);
                await _apiContext.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<List<T>> GetAll()
        {
            var result = await table.ToListAsync();
            if (result != null)
            {
                return result;
            }
            return null;
        }

        public async Task<T> GetById(int id)
        {
            var result = await table.FindAsync(id);
            if (result != null)
            {
                return result;
            }
            return null;
        }

        public async Task<T> Update(T obj, int id)
        {
            var existing = await table.FindAsync(id);
            if (existing != null)
            {
                _apiContext.Entry(existing).CurrentValues.SetValues(obj);
                await _apiContext.SaveChangesAsync();
                return existing;
            }
            return null;
        }
    }
}
