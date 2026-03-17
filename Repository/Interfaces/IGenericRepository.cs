using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    /// <summary>
    /// Generic repository interface with common CRUD operations.
    /// </summary>
    public interface IGenericRepository<T> where T : class
    {
        /// <summary>Returns all entities.</summary>
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>Returns a single entity by its primary key.</summary>
        Task<T?> GetByIdAsync(int id);

        /// <summary>Inserts a new entity.</summary>
        Task<int> AddAsync(T entity);

        /// <summary>Updates an existing entity.</summary>
        Task<int> UpdateAsync(T entity);

        /// <summary>Deletes an entity by its primary key.</summary>
        Task<int> DeleteAsync(int id);
    }
}