using Employee.BAL;
using Microsoft.AspNetCore.Mvc;
using Employee.BAL;
using Microsoft.AspNetCore.Mvc;
using System;

namespace EmployeeSolution.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly EmployeeBAL _employeeBAL;

        public LoginController(EmployeeBAL employeeBAL)
        {
            _employeeBAL = employeeBAL;
        }

        // Lightweight request DTO for login
        public record LoginRequestDTO(string Email, string Password);

        [HttpPost]
        public IActionResult Login([FromBody] LoginRequestDTO request)
        {
            try
            {
                if (string.IsNullOrEmpty(request?.Email) || string.IsNullOrEmpty(request.Password))
                    return BadRequest(new { Message = "Email and password are required." });

                var employee = _employeeBAL.LoginEmployee(request.Email, request.Password);
                // EmployeeBAL clears the Password before returning on success.
                var result = new
                {
                    employee.EmployeeId,
                    employee.Name,
                    employee.Email,
                    employee.Department,
                    employee.Salary,
                    employee.RoleId 
                };

                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new { Message = "Invalid email or password." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}