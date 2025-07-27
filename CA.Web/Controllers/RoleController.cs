using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CA.Application.IServices;
using CA.Application.DTOs;



namespace CA.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {

        private readonly IRoleService _roleServices;

        public RoleController(IRoleService roleServices)
        {
            _roleServices = roleServices;
        }


        [HttpGet]
        public IActionResult GetRoles()
        {
            var get = _roleServices.GetallRoles();
            return Ok(get);
        }

        [HttpGet("{id}")]
        public IActionResult GetRoleByID(int id) {
        var get = _roleServices.GetRole(id);
            return Ok(get);
        }


        [HttpPost]
        public IActionResult AddRole([FromBody] RoleDTO role)
        {
            var ro = _roleServices.AddRole(role);
            return Ok(ro);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteRole(int id)
        {
            var delete = _roleServices.DeleteRole(id);  
            return Ok(delete);
        }
    }
}
