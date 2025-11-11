using Dapper;
using System.Data;
using System.Data.Common;

namespace TaskEmployyes.Data
{
    public class DapperActions
    {
        public async Task<IEnumerable<T>> QueryAsync<T>(IDbConnection connection, string sql, object? parameters = null)
        {
            using IDbConnection _conn = connection;
            return await _conn.QueryAsync<T>(sql, parameters);
        }
    }
}