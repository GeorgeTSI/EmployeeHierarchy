using EmployeeHierarchy.Models;
using EmployeeHierarchy.Data;
using EmployeeHierarchy.DTOs;

namespace EmployeeHierarchy.Repositories
{
    public class EmployeeRepository(DapperActions dapper, Connections connections)
    {
        private readonly DapperActions _dapper = dapper;
        private readonly Connections _conn = connections;

        public async Task<EmployeeDto?> GetEmployeeHierarchyAsync(int id)
        {
            const string sql = @"
                                    WITH Recursive AS (
                                      SELECT Id, ManagerId, Name FROM Employees WHERE Id = @Id
                                      UNION ALL
                                      SELECT e.Id, e.ManagerId, e.Name
                                      FROM Employees e
                                      INNER JOIN Recursive r ON e.ManagerId = r.Id
                                    )
                                    SELECT Id, ManagerId, Name FROM Recursive
                                    OPTION (MAXRECURSION 0);";

            var rows = (await _dapper.QueryAsync<Employees>(_conn.DBConnection, sql, new { Id = id })).ToList();

            if (rows.Count == 0)
                return null;

            var dict = new Dictionary<int, EmployeeDto>();
            foreach (var r in rows)
            {
                dict[r.Id] = new EmployeeDto
                {
                    Id = r.Id,
                    ManagerId = r.ManagerId,
                    Name = r.Name
                };
            }

            EmployeeDto? root = null;
            foreach (var r in rows)
            {
                var dto = dict[r.Id];
                if (r.Id == id)
                    root = dto;

                if (r.ManagerId != null && dict.TryGetValue(r.ManagerId.Value, out var parent))
                {
                    parent.Children.Add(dto);
                }
            }

            return root;
        }
    }
}