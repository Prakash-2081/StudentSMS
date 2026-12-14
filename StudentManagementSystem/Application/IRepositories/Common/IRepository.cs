namespace Application.IRepositories.Common
{
    public interface IRepository<T> where T: class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> AddAsync(T entity);
        Task<bool> DeleteAsync(Guid id);
        Task<T> UpdateAsync(T entity);
        Task<T> GetByIdAsync(Guid id);
    }
}
