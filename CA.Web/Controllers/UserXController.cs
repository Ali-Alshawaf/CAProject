using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CA.Application.IServices;
using CA.Application.DTOs;




namespace CA.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserXController : ControllerBase
    {
    //    private readonly DBcontext _context;

    //    public UserXController(DBcontext context)
    //    {
    //        _context = context;
    //    }


    //    [HttpGet]
    //    public async Task<IActionResult> GetUsers()
    //    {
    //        var user = await _context.Users.Include(r => r.role).Where(u=>u.IsDeleted != true).Select(u => new 
    //        UserDTO { Name = u.Name, Email = u.Email,NumberPhone = u.NumberPhone,
            
    //        }).ToListAsync();
    //        return Ok(user);
    //    }

    //    [HttpGet("{id}")]
    //    public async Task<IActionResult> GetUser(Guid id)
    //    {
    //        var user = await _context.Users.Include(r => r.role).FirstOrDefaultAsync(u => u.Id == id);

    //        if (user == null)
    //        {
    //            return BadRequest();
    //        }
    //        return Ok(user);
    //    }

    //    [HttpPost]
    //    public async Task<IActionResult> AddUser(UserDTO userDTO)
    //    {
    //        if(userDTO == null)
    //        {
    //            return BadRequest();
    //        }
    //        var user = new User
    //        {
    //            Name = userDTO.Name,
    //            NumberPhone = userDTO.NumberPhone,
    //            Email = userDTO.Email,
    //            CreateTime = DateTime.Now,
    //            IsDeleted = false,
    //            roleId = 1
                
    //        };
    //        _context.Users.Add(user);   
    //        await _context.SaveChangesAsync();
    //        return Ok(user);
            
    //    }

    //    [HttpDelete("{id}")]
    //    public async Task<IActionResult> DeleteUser(Guid id)
    //    {
    //        var user = await _context.Users.Include(r => r.role).FirstOrDefaultAsync(u => u.Id == id);

    //        if (user == null)
    //        {
    //            return BadRequest();
    //        }
    //        user.IsDeleted = true;

                
    //        await _context.SaveChangesAsync();

    //        return Ok(user);
    //    }


    }
}
