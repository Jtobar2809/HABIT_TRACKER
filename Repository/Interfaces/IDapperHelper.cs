using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    /// <summary>
    /// Abstraction over Dapper/SQLite for testability and DI.
    /// </summary>
    public interface IDapperHelper
    {
        /// <summary>Returns a raw database connection.</summary>
        IDbConnection GetConnection();

        /// <summary>Executes a SELECT and returns multiple rows.</summary>
        Task<IEnumerable<T>> QueryAsync<T>(string sql, object? parameters = null);

        /// <summary>Executes a SELECT and returns the first row or default.</summary>
        Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? parameters = null);

        /// <summary>Executes INSERT, UPDATE or DELETE and returns affected rows.</summary>
        Task<int> ExecuteAsync(string sql, object? parameters = null);
    }
}