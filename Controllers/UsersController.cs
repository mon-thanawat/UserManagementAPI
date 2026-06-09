using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private static readonly List<User> Users = new()
    {
        new User { Id = 1, Name = "John Doe", Email = "john.doe@example.com", Department = "IT", IsActive = true },
        new User { Id = 2, Name = "Jane Smith", Email = "jane.smith@example.com", Department = "HR", IsActive = true }
    };

    // GET: api/users
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetUsers()
    {
        return Ok(Users);
    }

    // GET: api/users/1
    [HttpGet("{id:int}")]
    public ActionResult<User> GetUserById(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);

        if (user is null)
        {
            return NotFound(new { message = $"User with ID {id} was not found." });
        }

        return Ok(user);
    }

    // POST: api/users
    [HttpPost]
    public ActionResult<User> CreateUser(User newUser)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            newUser.Id = Users.Count == 0 ? 1 : Users.Max(u => u.Id) + 1;
            Users.Add(newUser);

            return CreatedAtAction(nameof(GetUserById), new { id = newUser.Id }, newUser);
        }
        catch
        {
            return StatusCode(500, new { error = "An error occurred while creating the user." });
        }
    }

    // PUT: api/users/1
    [HttpPut("{id:int}")]
    public IActionResult UpdateUser(int id, User updatedUser)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (updatedUser.Id != 0 && id != updatedUser.Id)
        {
            return BadRequest(new { message = "User ID in URL does not match user ID in request body." });
        }

        var existingUser = Users.FirstOrDefault(u => u.Id == id);

        if (existingUser is null)
        {
            return NotFound(new { message = $"User with ID {id} was not found." });
        }

        existingUser.Name = updatedUser.Name;
        existingUser.Email = updatedUser.Email;
        existingUser.Department = updatedUser.Department;
        existingUser.IsActive = updatedUser.IsActive;

        return NoContent();
    }

    // DELETE: api/users/1
    [HttpDelete("{id:int}")]
    public IActionResult DeleteUser(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);

        if (user is null)
        {
            return NotFound(new { message = $"User with ID {id} was not found." });
        }

        Users.Remove(user);
        return NoContent();
    }

    // GET: api/users/test-error
    // This endpoint is included only for testing ErrorHandlingMiddleware.
    [HttpGet("test-error")]
    public IActionResult TestError()
    {
        throw new Exception("Test exception for middleware.");
    }
}
