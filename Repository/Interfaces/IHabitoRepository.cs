using System.Collections.Generic;
using System.Threading.Tasks;
using Repository.Modelos;

namespace Repository.Interfaces
{
    /// <summary>
    /// Specific repository interface for the Habito entity.
    /// </summary>
    public interface IHabitoRepository : IGenericRepository<Habito>
    {
        /// <summary>Returns all habits belonging to a specific user.</summary>
        Task<IEnumerable<Habito>> FindByUsuarioAsync(int id_usuario);

        /// <summary>Returns all active or inactive habits for a user.</summary>
        Task<IEnumerable<Habito>> FindByActivoAsync(int id_usuario, int activo);
    }
}