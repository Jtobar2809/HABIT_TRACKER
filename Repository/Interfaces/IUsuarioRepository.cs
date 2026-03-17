using System.Collections.Generic;
using System.Threading.Tasks;
using Repository.Modelos;

namespace Repository.Interfaces
{
    /// <summary>
    /// Specific repository interface for the Usuario entity.
    /// </summary>
    public interface IUsuarioRepository : IGenericRepository<Usuario>
    {
        /// <summary>Finds a user by their email address.</summary>
        Task<Usuario?> FindByEmailAsync(string email);

        /// <summary>Returns true if a user with the given email exists.</summary>
        Task<bool> ExistsAsync(string email);
    }
}