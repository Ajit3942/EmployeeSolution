using Employee.BAL;
using Employee.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeSolution.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class RegisterEmployeeController : ControllerBase
    {
        private readonly EmployeeBAL _employeeBAL;

        public RegisterEmployeeController(EmployeeBAL employeeBAL)
        {
            _employeeBAL = employeeBAL;
        }
        [HttpPost]
        public IActionResult RegisterEmployee(EmployeeRequestDTO objAPIRequestDTO)
        {
            try
            {
                int id = _employeeBAL.RegisterEmployee(objAPIRequestDTO);
                return Ok(new { Message = "Employee Registere successfully", EmployeeId = id });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}
