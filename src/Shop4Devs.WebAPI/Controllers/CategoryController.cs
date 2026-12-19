using Microsoft.AspNetCore.Mvc;
using Shop4Devs.Application.Categories;
using Shop4Devs.Domain;

namespace Shop4Devs.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class CategoryController(CategoryService categories) : ControllerBase
{
    /// <summary>Lista as categorias</summary>
    [HttpGet]
    public Task<IReadOnlyList<Category>> GetAll(CancellationToken cancellationToken) =>
        categories.GetAllAsync(cancellationToken);

    /// <summary>Mostra uma categoria</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Category>> GetById(int id, CancellationToken cancellationToken) =>
        await categories.GetByIdAsync(id, cancellationToken) is { } category ? category : NotFound();

    /// <summary>Cria uma categoria</summary>
    [HttpPost]
    [ProducesResponseType<Category>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(CategoryRequest request, CancellationToken cancellationToken)
    {
        var category = await categories.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
    }

    /// <summary>Muda o nome de uma categoria</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, CategoryRequest request, CancellationToken cancellationToken) =>
        await categories.UpdateAsync(id, request, cancellationToken) ? NoContent() : NotFound();

    /// <summary>Apaga uma categoria sem produtos</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Remove(int id, CancellationToken cancellationToken) =>
        await categories.RemoveAsync(id, cancellationToken) ? NoContent() : NotFound();
}
