using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Employee.DAL;
using Employee.Models;

namespace Employee.BAL
{
    public class EmployeeBAL
    {
        private readonly EmployeeDAL _employeeDAL;
        public EmployeeBAL(EmployeeDAL employeeDAL)
        {
            _employeeDAL = employeeDAL;
        }
        public int RegisterEmployee(EmployeeRequestDTO emp)
        {
            if (string.IsNullOrEmpty(emp.Name))
                throw new ArgumentException("Employee name is required.");

            if (string.IsNullOrEmpty(emp.Email))
                throw new ArgumentException("Email is required.");
            if (string.IsNullOrEmpty(emp.RoleId))
                throw new ArgumentException("Role is required");
            if (string.IsNullOrEmpty(emp.Password))
                throw new ArgumentException("password is required");
            return _employeeDAL.RegisterEmployee(emp);
        }
    }
}
