namespace GenericRepo.Interface
{
    public interface IgenericRepo<T> where T : class
    {
        Task add(T obj);
        Task<IEnumerable<T>> GetAll();
        Task<T> GetById(int id);
        Task Update(T obj);
        Task Delete(T obj);
        Task SaveChanges();
    }
}
