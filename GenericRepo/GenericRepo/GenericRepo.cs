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

        public async Task add(T obj)
        {
            var result = table.Add(obj);

        }

        public async Task Delete(T obj)
        {

            table.Remove(obj);

        }

        public async Task<IEnumerable<T>> GetAll()
        {
            return await table.ToListAsync();
        }

        public async Task<T> GetById(int id)
        {
            return await table.FindAsync(id);

        }

        public async Task Update(T obj)
        {
            table.Attach(obj);
            _apiContext.Entry(obj).State = EntityState.Modified;
        }

        public async Task SaveChanges()
        {
            await _apiContext.SaveChangesAsync();
        }
    }
}
