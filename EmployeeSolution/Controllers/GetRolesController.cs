using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Roles.DAL;

namespace EmployeeSolution.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GetRolesController : ControllerBase
    {
        private readonly GetRoleDAL _GetRoleDAL;

        public GetRolesController(GetRoleDAL GetRoleDAL)
        {
            _GetRoleDAL = GetRoleDAL;
        }

        [HttpGet]
        public IActionResult GetAllRoles()
        {
            var roles = _GetRoleDAL.GetAllRoles();
            return Ok(roles);
        }
    }
}
