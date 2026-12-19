using Microsoft.AspNetCore.Mvc;
using Shop4Devs.Application.Users;

namespace Shop4Devs.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class UserController(UserService users) : ControllerBase
{
    /// <summary>Mostra um usuário pelo id</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserResponse>> GetById(Guid id, CancellationToken cancellationToken) =>
        await users.GetByIdAsync(id, cancellationToken) is { } user ? user : NotFound();

    /// <summary>Mostra um usuário pelo nome</summary>
    [HttpGet("{username}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserResponse>> GetByName(string username, CancellationToken cancellationToken) =>
        await users.GetByNameAsync(username, cancellationToken) is { } user ? user : NotFound();

    /// <summary>Cria um usuário</summary>
    [HttpPost]
    [ProducesResponseType<UserResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(UserRequest request, CancellationToken cancellationToken)
    {
        var user = await users.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }
}
