using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")] //[controller] becomes DatingAppUsers. So the base route becomes /api/DatingAppUsers. 
public class DatingAppUsersController : ControllerBase
{
    private readonly DatingAppDBContext _dbContext;

    public DatingAppUsersController(DatingAppDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AppUser>>> GetUsers()
    {
        var users = await _dbContext.AppUsers.ToListAsync();
        return users;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AppUser>> GetUserById(int id)
    {
        return await _dbContext.AppUsers.FindAsync(id);
    }
}