using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CA.Application.IServices;
using CA.Application.DTOs;



namespace CA.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : Controller
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;

        }
        [HttpGet]
        public IActionResult Index()
        {
            var users = _userService.GetAllUsers();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public IActionResult Details(Guid id)
        {
            var user = _userService.GetUserById(id);
            return Ok(user);
        }

        [HttpPost]
        public IActionResult Create([FromBody] UserDTO user) { 
        var add = _userService.AddUser(user);
            return Ok(add);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(Guid id)
        {
            var delete = _userService.DeleteUser(id);
            return Ok(delete);
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public IActionResult EditUSer(Guid id ,[FromBody] UserDTO userDTO)
        {
            var edit = _userService.EditUser(id , userDTO);
            return Ok(edit);
        }
    }

}
