using Employee.Models;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;
using Employee.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace Employee.DAL
{
    public class EmployeeDAL
    {
        private readonly string _connectionString;

        public EmployeeDAL(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public int RegisterEmployee(EmployeeRequestDTO emp)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_RegisterEmployee", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Name", emp.Name);
                cmd.Parameters.AddWithValue("@Email", emp.Email);
                cmd.Parameters.AddWithValue("@Department", emp.Department);
                cmd.Parameters.AddWithValue("@Salary", emp.Salary);
                cmd.Parameters.AddWithValue("@RoleId", emp.RoleId);
                cmd.Parameters.AddWithValue("@Password", emp.Password);

                SqlParameter outputId = new SqlParameter("@EmployeeId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outputId);

                conn.Open();
                cmd.ExecuteNonQuery();

                return Convert.ToInt32(outputId.Value);
            }
        }

        // New: fetch employee by email (includes stored hashed password)
        // Note: expects a stored procedure named "sp_GetEmployeeByEmail" that returns the fields:
        // EmployeeId, Name, Email, Department, Salary, RoleId, Password
        public EmployeeRequestDTO? GetEmployeeByEmail(string email)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetEmployeeByEmail", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Email", email);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    var dto = new EmployeeRequestDTO
                    {
                        EmployeeId = reader["EmployeeId"] != DBNull.Value ? Convert.ToInt32(reader["EmployeeId"]) : 0,
                        Name = reader["Name"] != DBNull.Value ? reader["Name"].ToString()! : string.Empty,
                        Email = reader["Email"] != DBNull.Value ? reader["Email"].ToString()! : string.Empty,
                        Department = reader["Department"] != DBNull.Value ? reader["Department"].ToString()! : string.Empty,
                        Salary = reader["Salary"] != DBNull.Value ? Convert.ToDecimal(reader["Salary"]) : 0m,
                        RoleId = reader["RoleId"] != DBNull.Value ? reader["RoleId"].ToString()! : string.Empty,
                        Password = reader["Password"] != DBNull.Value ? reader["Password"].ToString()! : string.Empty
                    };

                    return dto;
                }
            }
        }
    }
}