using System.Collections.Generic;
using System.Threading.Tasks;
using Repository.Interfaces;
using Repository.Modelos;

namespace Repository.Repositories;

/// <summary>
/// Repository for the Usuario entity.
/// Table: 'usuarios' | PK: 'id_usuario'
/// </summary>
public class UsuarioRepository : IUsuarioRepository
{
    private readonly IDapperHelper _dapper;
    private const string Table = "usuarios";

    public UsuarioRepository(IDapperHelper dapper)
    {
        _dapper = dapper;
    }

    public async Task<IEnumerable<Usuario>> GetAllAsync()
    {
        var sql = $"SELECT * FROM {Table}";
        return await _dapper.QueryAsync<Usuario>(sql);
    }

    public async Task<Usuario?> GetByIdAsync(int id)
    {
        var sql = $"SELECT * FROM {Table} WHERE id_usuario = @Id";
        return await _dapper.QueryFirstOrDefaultAsync<Usuario>(sql, new { Id = id });
    }

    public async Task<int> AddAsync(Usuario entity)
    {
        var sql = $@"INSERT INTO {Table} (nombre, email, password, fecha_registro)
                     VALUES (@nombre, @email, @password, @fecha_registro)";
        return await _dapper.ExecuteAsync(sql, entity);
    }

    public async Task<int> UpdateAsync(Usuario entity)
    {
        var sql = $@"UPDATE {Table} SET
                        nombre   = @nombre,
                        email    = @email,
                        password = @password
                     WHERE id_usuario = @id_usuario";
        return await _dapper.ExecuteAsync(sql, entity);
    }

    public async Task<int> DeleteAsync(int id)
    {
        var sql = $"DELETE FROM {Table} WHERE id_usuario = @Id";
        return await _dapper.ExecuteAsync(sql, new { Id = id });
    }

    public async Task<Usuario?> FindByEmailAsync(string email)
    {
        var sql = $"SELECT * FROM {Table} WHERE email = @Email";
        return await _dapper.QueryFirstOrDefaultAsync<Usuario>(sql, new { Email = email });
    }

    public async Task<bool> ExistsAsync(string email)
    {
        var sql = $"SELECT COUNT(1) FROM {Table} WHERE email = @Email";
        var count = await _dapper.QueryFirstOrDefaultAsync<int>(sql, new { Email = email });
        return count > 0;
    }
}