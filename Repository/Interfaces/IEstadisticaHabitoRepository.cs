using System.Collections.Generic;
using System.Threading.Tasks;
using Repository.Modelos;

namespace Repository.Interfaces
{
    /// <summary>
    /// Specific repository interface for the EstadisticaHabito entity.
    /// </summary>
    public interface IEstadisticaHabitoRepository : IGenericRepository<EstadisticaHabito>
    {
        /// <summary>Returns the statistics for a specific habit.</summary>
        Task<EstadisticaHabito?> FindByHabitoAsync(int id_habito);

        /// <summary>Returns true if statistics already exist for a given habit.</summary>
        Task<bool> ExistsAsync(int id_habito);
    }

    
}