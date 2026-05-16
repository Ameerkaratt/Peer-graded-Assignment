using Microsoft.AspNetCore.Mvc;
using UserManagementApi.Models;
using UserManagementApi.Repositories;

namespace UserManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _repo;

    public UsersController(IUserRepository repo)
    {
        _repo = repo;
    }

    // GET: /api/users
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_repo.GetAll());
    }

    // GET: /api/users/{id}
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var user = _repo.GetById(id);
        return user is null ? NotFound(new { message = "User not found" }) : Ok(user);
    }

    // POST: /api/users
    [HttpPost]
    public IActionResult Create([FromBody] User user)
    {
        // Model validation happens automatically because of [ApiController]
        var created = _repo.Create(user);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: /api/users/{id}
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] User user)
    {
        var ok = _repo.Update(id, user);
        return ok ? Ok(_repo.GetById(id)) : NotFound(new { message = "User not found" });
    }

    // DELETE: /api/users/{id}
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var ok = _repo.Delete(id);
        return ok ? NoContent() : NotFound(new { message = "User not found" });
    }
}
