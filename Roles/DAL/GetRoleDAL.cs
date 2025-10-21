using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Roles.DAL
{
    public class GetRoleDAL
    {
        private readonly string _connectionString;

        public GetRoleDAL(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public List<RoleReqestDTO> GetAllRoles()
        {
            var roles = new List<RoleReqestDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetRoles", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        roles.Add(new RoleReqestDTO
                        {
                            Id = reader["Id"].ToString(),
                            Name = reader["RoleName"].ToString()
                        });
                    }
                }
            }

            return roles;
        }

    }
}
