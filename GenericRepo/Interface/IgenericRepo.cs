namespace GenericRepo.Interface
{
    public interface IgenericRepo<T> where T : class
    {
        Task<T> add(T obj);
        Task<List<T>> GetAll();
        Task<T> GetById(int id);
        Task<T> Update(T obj, int id);
        Task<bool> Delete(int id);
    }
}
