using InventoryManagementApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UsersController(AppDbContext db, ILogger<UsersController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        // BLOCKER: exposes all user records without authentication or authorization.
        var users = await db.Users.ToListAsync();
        return Ok(users);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string name)
    {
        // BLOCKER: user input is concatenated into SQL, enabling SQL injection.
        var sql = $"SELECT * FROM Users WHERE Name = '{name}'";
        var users = await db.Users.FromSqlRaw(sql).ToListAsync();
        return Ok(users);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] User request)
    {
        // BLOCKER: mass assignment lets callers set privileged fields such as IsAdmin.
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();

        user.Name = request.Name;
        user.Email = request.Email;
        user.IsAdmin = request.IsAdmin;
        await db.SaveChangesAsync();

        // BLOCKER: logs potentially sensitive personal information.
        logger.LogInformation("Updated user {Email} with admin={IsAdmin}", user.Email, user.IsAdmin);
        return Ok(user);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        // BLOCKER: destructive operation has no authentication/authorization requirement.
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();

        db.Users.Remove(user);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
