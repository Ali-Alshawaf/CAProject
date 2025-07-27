using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;
using CA.Application.IServices;

using CA.Application.DTOs;
using CA.Infrastructure.Data;

namespace CA.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly DBcontext _context;
        private readonly IJWTHelper _jwtHelper;
        private readonly IAccountService _accountService;

        public AccountController(DBcontext context, IJWTHelper jwtHelper, IAccountService accountService)
        {
            _context = context;
            _jwtHelper = jwtHelper;
            _accountService = accountService;
        }


        [HttpPost("CreateAccount")]

        public IActionResult CreateAccount(CreateUserDTO userDTO)
        {
            try
            {
                var account = _accountService.CreateAccount(userDTO);
                return Ok(account);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDTO login)
        {
            var user = _context.Users.Include(u => u.role)
                .FirstOrDefault(u => u.Email == login.Email && u.Password == login.Password);

            if (user == null)
                return Unauthorized("Invalid email or password");

            var token = _jwtHelper.GenerateToken(user.Id.ToString(), user.role.Name, user.Email);
            return Ok(new { Token = token });
        }


    }
}
