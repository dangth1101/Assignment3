using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(UserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    // GET /api/users
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAll()
    {
        var users = _userService.GetAll();
        _logger.LogInformation("Retrieved {Count} users.", users.Count);
        return Ok(users);
    }

    // GET /api/users/{id}
    [HttpGet("{id:int}")]
    public ActionResult<User> GetById(int id)
    {
        var user = _userService.GetById(id);
        if (user is null)
        {
            _logger.LogWarning("User with ID {Id} not found.", id);
            return NotFound(new ErrorResponse
            {
                Error = $"User with ID {id} was not found.",
                StatusCode = 404
            });
        }
        return Ok(user);
    }

    // POST /api/users
    [HttpPost]
    public ActionResult<User> Create([FromBody] User user)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (_userService.EmailExists(user.Email))
            return Conflict(new ErrorResponse
            {
                Error = $"A user with email '{user.Email}' already exists.",
                StatusCode = 409
            });

        var created = _userService.Create(user);
        _logger.LogInformation("Created user ID {Id}: {Name}.", created.Id, created.Name);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT /api/users/{id}
    [HttpPut("{id:int}")]
    public ActionResult<User> Update(int id, [FromBody] User user)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (_userService.EmailExists(user.Email, excludeId: id))
            return Conflict(new ErrorResponse
            {
                Error = $"Another user with email '{user.Email}' already exists.",
                StatusCode = 409
            });

        var updated = _userService.Update(id, user);
        if (updated is null)
        {
            _logger.LogWarning("Update failed — user ID {Id} not found.", id);
            return NotFound(new ErrorResponse
            {
                Error = $"User with ID {id} was not found.",
                StatusCode = 404
            });
        }

        _logger.LogInformation("Updated user ID {Id}.", id);
        return Ok(updated);
    }

    // DELETE /api/users/{id}
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!_userService.Delete(id))
        {
            _logger.LogWarning("Delete failed — user ID {Id} not found.", id);
            return NotFound(new ErrorResponse
            {
                Error = $"User with ID {id} was not found.",
                StatusCode = 404
            });
        }

        _logger.LogInformation("Deleted user ID {Id}.", id);
        return NoContent();
    }
}
