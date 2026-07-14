using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync(int pageNumber = 1, int pageSize = 10);

        Task<T?> GetByIdAsync(int id);

        Task AddAsync(T entity);

        void UpdateAsync(T entity);

        void DeleteAsync(T entity);

        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
        Task<T?> GetByConditionAsync(Expression<Func<T, bool>> predicate);
    }
}
