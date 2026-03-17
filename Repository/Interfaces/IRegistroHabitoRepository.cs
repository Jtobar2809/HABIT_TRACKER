using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Repository.Modelos;

namespace Repository.Interfaces
{
    /// <summary>
    /// Specific repository interface for the RegistroHabito entity.
    /// </summary>
    public interface IRegistroHabitoRepository : IGenericRepository<RegistroHabito>
    {
        /// <summary>Returns all records for a specific habit.</summary>
        Task<IEnumerable<RegistroHabito>> FindByHabitoAsync(int id_habito);

        /// <summary>Returns all records for a habit within a date range.</summary>
        Task<IEnumerable<RegistroHabito>> FindByFechaRangoAsync(int id_habito, DateOnly desde, DateOnly hasta);

        /// <summary>Returns true if a record already exists for a habit on a given date.</summary>
        Task<bool> ExistsAsync(int id_habito, DateOnly fecha);
    }
}