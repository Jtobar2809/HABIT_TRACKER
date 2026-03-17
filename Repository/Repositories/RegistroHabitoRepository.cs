using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Repository.Interfaces;
using Repository.Modelos;

namespace Repository.Repositories;

/// <summary>
/// Repository for the RegistroHabito entity.
/// Table: 'registros_habito' | PK: 'id_registro'
/// </summary>
public class RegistroHabitoRepository : IRegistroHabitoRepository
{
    private readonly IDapperHelper _dapper;
    private const string Table = "registros_habito";

    public RegistroHabitoRepository(IDapperHelper dapper)
    {
        _dapper = dapper;
    }

    public async Task<IEnumerable<RegistroHabito>> GetAllAsync()
    {
        var sql = $"SELECT * FROM {Table}";
        return await _dapper.QueryAsync<RegistroHabito>(sql);
    }

    public async Task<RegistroHabito?> GetByIdAsync(int id)
    {
        var sql = $"SELECT * FROM {Table} WHERE id_registro = @Id";
        return await _dapper.QueryFirstOrDefaultAsync<RegistroHabito>(sql, new { Id = id });
    }

    public async Task<int> AddAsync(RegistroHabito entity)
    {
        var sql = $@"INSERT INTO {Table} (id_habito, fecha, cumplido)
                     VALUES (@id_habito, @fecha, @cumplido)";
        return await _dapper.ExecuteAsync(sql, entity);
    }

    public async Task<int> UpdateAsync(RegistroHabito entity)
    {
        var sql = $@"UPDATE {Table} SET
                        cumplido = @cumplido
                     WHERE id_registro = @id_registro";
        return await _dapper.ExecuteAsync(sql, entity);
    }

    public async Task<int> DeleteAsync(int id)
    {
        var sql = $"DELETE FROM {Table} WHERE id_registro = @Id";
        return await _dapper.ExecuteAsync(sql, new { Id = id });
    }

    public async Task<IEnumerable<RegistroHabito>> FindByHabitoAsync(int id_habito)
    {
        var sql = $"SELECT * FROM {Table} WHERE id_habito = @id_habito";
        return await _dapper.QueryAsync<RegistroHabito>(sql, new { id_habito });
    }

    public async Task<IEnumerable<RegistroHabito>> FindByFechaRangoAsync(int id_habito, DateOnly desde, DateOnly hasta)
    {
        var sql = $@"SELECT * FROM {Table}
                     WHERE id_habito = @id_habito
                       AND fecha BETWEEN @desde AND @hasta";
        return await _dapper.QueryAsync<RegistroHabito>(sql, new { id_habito, desde, hasta });
    }

    public async Task<bool> ExistsAsync(int id_habito, DateOnly fecha)
    {
        var sql = $"SELECT COUNT(1) FROM {Table} WHERE id_habito = @id_habito AND fecha = @fecha";
        var count = await _dapper.QueryFirstOrDefaultAsync<int>(sql, new { id_habito, fecha });
        return count > 0;
    }
}