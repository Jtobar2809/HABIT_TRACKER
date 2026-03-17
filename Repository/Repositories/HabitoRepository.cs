using System.Collections.Generic;
using System.Threading.Tasks;
using Repository.Interfaces;
using Repository.Modelos;

namespace Repository.Repositories;

/// <summary>
/// Repository for the Habito entity.
/// Table: 'habitos' | PK: 'id_habito'
/// </summary>
public class HabitoRepository : IHabitoRepository
{
    private readonly IDapperHelper _dapper;
    private const string Table = "habitos";

    public HabitoRepository(IDapperHelper dapper)
    {
        _dapper = dapper;
    }

    public async Task<IEnumerable<Habito>> GetAllAsync()
    {
        var sql = $"SELECT * FROM {Table}";
        return await _dapper.QueryAsync<Habito>(sql);
    }

    public async Task<Habito?> GetByIdAsync(int id)
    {
        var sql = $"SELECT * FROM {Table} WHERE id_habito = @Id";
        return await _dapper.QueryFirstOrDefaultAsync<Habito>(sql, new { Id = id });
    }

    public async Task<int> AddAsync(Habito entity)
    {
        var sql = $@"INSERT INTO {Table} (id_usuario, nombre, descripcion, fecha_creacion, activo)
                     VALUES (@id_usuario, @nombre, @descripcion, @fecha_creacion, @activo)";
        return await _dapper.ExecuteAsync(sql, entity);
    }

    public async Task<int> UpdateAsync(Habito entity)
    {
        var sql = $@"UPDATE {Table} SET
                        nombre       = @nombre,
                        descripcion  = @descripcion,
                        activo       = @activo
                     WHERE id_habito = @id_habito";
        return await _dapper.ExecuteAsync(sql, entity);
    }

    public async Task<int> DeleteAsync(int id)
    {
        var sql = $"DELETE FROM {Table} WHERE id_habito = @Id";
        return await _dapper.ExecuteAsync(sql, new { Id = id });
    }

    public async Task<IEnumerable<Habito>> FindByUsuarioAsync(int id_usuario)
    {
        var sql = $"SELECT * FROM {Table} WHERE id_usuario = @id_usuario";
        return await _dapper.QueryAsync<Habito>(sql, new { id_usuario });
    }

    public async Task<IEnumerable<Habito>> FindByActivoAsync(int id_usuario, int activo)
    {
        var sql = $"SELECT * FROM {Table} WHERE id_usuario = @id_usuario AND activo = @activo";
        return await _dapper.QueryAsync<Habito>(sql, new { id_usuario, activo });
    }
}