using System.Collections.Generic;
using System.Threading.Tasks;
using Repository.Interfaces;
using Repository.Modelos;

namespace Repository.Repositories;

/// <summary>
/// Repository for the EstadisticaHabito entity.
/// Table: 'estadisticas_habito' | PK: 'id_estadistica'
/// </summary>
public class EstadisticaHabitoRepository : IEstadisticaHabitoRepository
{
    private readonly IDapperHelper _dapper;
    private const string Table = "estadisticas_habito";

    public EstadisticaHabitoRepository(IDapperHelper dapper)
    {
        _dapper = dapper;
    }

    public async Task<IEnumerable<EstadisticaHabito>> GetAllAsync()
    {
        var sql = $"SELECT * FROM {Table}";
        return await _dapper.QueryAsync<EstadisticaHabito>(sql);
    }

    public async Task<EstadisticaHabito?> GetByIdAsync(int id)
    {
        var sql = $"SELECT * FROM {Table} WHERE id_estadistica = @Id";
        return await _dapper.QueryFirstOrDefaultAsync<EstadisticaHabito>(sql, new { Id = id });
    }

    public async Task<int> AddAsync(EstadisticaHabito entity)
    {
        var sql = $@"INSERT INTO {Table} (id_habito, dias_cumplidos, racha_actual, porcentaje_c)
                     VALUES (@id_habito, @dias_cumplidos, @racha_actual, @porcentaje_c)";
        return await _dapper.ExecuteAsync(sql, entity);
    }

    public async Task<int> UpdateAsync(EstadisticaHabito entity)
    {
        var sql = $@"UPDATE {Table} SET
                        dias_cumplidos = @dias_cumplidos,
                        racha_actual   = @racha_actual,
                        porcentaje_c   = @porcentaje_c
                     WHERE id_estadistica = @id_estadistica";
        return await _dapper.ExecuteAsync(sql, entity);
    }

    public async Task<int> DeleteAsync(int id)
    {
        var sql = $"DELETE FROM {Table} WHERE id_estadistica = @Id";
        return await _dapper.ExecuteAsync(sql, new { Id = id });
    }

    public async Task<EstadisticaHabito?> FindByHabitoAsync(int id_habito)
    {
        var sql = $"SELECT * FROM {Table} WHERE id_habito = @id_habito";
        return await _dapper.QueryFirstOrDefaultAsync<EstadisticaHabito>(sql, new { id_habito });
    }

    public async Task<bool> ExistsAsync(int id_habito)
    {
        var sql = $"SELECT COUNT(1) FROM {Table} WHERE id_habito = @id_habito";
        var count = await _dapper.QueryFirstOrDefaultAsync<int>(sql, new { id_habito });
        return count > 0;
    }
}