using Microsoft.Data.SqlClient;
using System.Data;

namespace EmployeeHierarchy.Data
{
    public class Connections(IConfiguration config)
    {
        private readonly IConfiguration _config = config;

        public IDbConnection DBConnection
        {
            get
            {
                return new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            }
        }
    }
}