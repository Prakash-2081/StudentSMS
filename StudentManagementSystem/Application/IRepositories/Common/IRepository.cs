using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IRepositories.Common
{
    public interface IRepository<T> where T: class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> AddAsync(T entity);
        Task<string> DeleteAsync();
        T UpdateAsync();
    }
}
