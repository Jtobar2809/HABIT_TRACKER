using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Repository.Infrastructure
{
    /// <summary>
    /// Dapper-based database helper for SQLite.
    /// The connection string is read from IConfiguration ("ConnectionStrings:DefaultConnection"),
    /// which is bound to appsettings.json in the API layer.
    /// </summary>
    public class DapperHelper : IDapperHelper
    {
        private readonly string _connectionString;

        public DapperHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("ConnectionString 'DefaultConnection' not found in configuration.");
        }

        public IDbConnection GetConnection() => new SqliteConnection(_connectionString);

        public async Task<IEnumerable<T>> QueryAsync<T>(string sql, object? parameters = null)
        {
            using var connection = GetConnection();
            return await connection.QueryAsync<T>(sql, parameters);
        }

        public async Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? parameters = null)
        {
            using var connection = GetConnection();
            return await connection.QueryFirstOrDefaultAsync<T?>(sql, parameters);
        }

        public async Task<int> ExecuteAsync(string sql, object? parameters = null)
        {
            using var connection = GetConnection();
            return await connection.ExecuteAsync(sql, parameters);
        }
    }
}